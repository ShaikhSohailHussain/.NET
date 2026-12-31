using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace OllamaChat;

/// <summary>Chat window with one tab per chat. Open it with new ChatForm().Show().</summary>
public class ChatForm : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly ToolStripComboBox _models = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Dictionary<string, IChatClient> _clients = new();
    // Add or remove names here: tag, approximate download size.
    private static readonly (string Name, string Size)[] Downloadable =
    {
        ("gemma3:1b", "0.8 GB"), ("llama3.2:1b", "1.3 GB"), ("llama3.2:3b", "2 GB"),("phi3:mini","2GB"),
        ("phi4-mini", "2.5 GB"), ("qwen2.5-coder:7b", "4.7 GB"), ("mistral:7b", "4.4 GB"),
        ("llama3.1:8b", "4.9 GB"), ("gpt-oss:20b", "14 GB")
    };
    private readonly Uri _server;
    private readonly string _defaultModel;

    public ChatForm(string serverUrl = "http://localhost:11434/", string defaultModel = "phi3:mini")
    {
        _server = new Uri(serverUrl);
        _defaultModel = defaultModel;
        Text = "Local AI Chat";
        Size = new Size(900, 650);
        StartPosition = FormStartPosition.CenterScreen;

        var bar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        bar.Items.Add("New chat", null, (_, _) => NewChat());
        bar.Items.Add("Rename", null, (_, _) => Rename());
        bar.Items.Add("Instructions", null, (_, _) => EditInstructions());
        bar.Items.Add("Delete chat", null, (_, _) => DeleteChat());
        bar.Items.Add(new ToolStripSeparator());
        bar.Items.Add(new ToolStripLabel("Model:"));
        bar.Items.Add(_models);
        var download = new ToolStripDropDownButton("Download model");
        foreach (var (name, size) in Downloadable)
            download.DropDownItems.Add($"{name}  ({size})", null, async (_, _) => await DownloadAsync(name, download));
        bar.Items.Add(download);
        Controls.Add(_tabs);
        Controls.Add(bar);

        foreach (var session in ChatStore.Load()) AddTab(session);
        if (_tabs.TabCount == 0) NewChat();

        _tabs.SelectedIndexChanged += (_, _) => ShowModel();
        _models.SelectedIndexChanged += (_, _) =>
        {
            if (Current != null && _models.SelectedItem is string name) Current.Session.Model = name;
        };
        Load += async (_, _) =>
        {
            try
            {
                using var ollama = new OllamaApiClient(_server);
                foreach (var model in await ollama.ListLocalModelsAsync()) _models.Items.Add(model.Name);
                ShowModel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot reach Ollama at {_server}. Is it running?\n\n{ex.Message}");
            }
        };
        FormClosing += (_, _) =>
        {
            foreach (var view in Views) view.Cancel();
            Save();
        };
    }

    private IEnumerable<ChatView> Views => _tabs.TabPages.Cast<TabPage>().Select(p => (ChatView)p.Controls[0]);
    private ChatView? Current => _tabs.SelectedTab?.Controls[0] as ChatView;

    private IChatClient ClientFor(string model)
    {
        if (!_clients.TryGetValue(model, out var client))
            _clients[model] = client = new OllamaApiClient(_server, model);
        return client;
    }

    private void AddTab(ChatSession session)
    {
        var view = new ChatView(session, ClientFor);
        view.Changed += Save;
        var page = new TabPage(session.Title);
        page.Controls.Add(view);
        _tabs.TabPages.Add(page);
    }

    private void NewChat()
    {
        AddTab(new ChatSession { Title = $"Chat {_tabs.TabCount + 1}", Model = Current?.Session.Model ?? _defaultModel });
        _tabs.SelectedIndex = _tabs.TabCount - 1;
        ShowModel();
    }

    private void ShowModel()
    {
        if (Current == null || _models.Items.Count == 0) return;
        // If the saved model was removed, fall back to an installed one.
        if (!_models.Items.Contains(Current.Session.Model)) Current.Session.Model = (string)_models.Items[0]!;
        _models.SelectedItem = Current.Session.Model;
    }

    private async Task DownloadAsync(string name, ToolStripDropDownButton button)
    {
        if (MessageBox.Show($"Download {name}?", "Download model", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        button.Enabled = false;   // one download at a time
        try
        {
            using var ollama = new OllamaApiClient(_server);
            var last = "";
            await foreach (var progress in ollama.PullModelAsync(name))
            {
                if (IsDisposed) return;
                if (progress == null) continue;
                last = progress.Status;
                button.Text = progress.Total > 0 ? $"{name}: {progress.Percent:0}%" : $"{name}: {progress.Status}";
            }
            if (last != "success") throw new Exception($"Download did not finish. Last status: {last}");
            if (!_models.Items.Contains(name)) _models.Items.Add(name);
            _models.SelectedItem = name;
        }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(ex.Message, "Download failed");
        }
        finally
        {
            button.Text = "Download model";
            button.Enabled = true;
        }
    }

    private void Rename()
    {
        if (Current == null) return;
        var name = Ask("Chat name", Current.Session.Title, false);
        if (string.IsNullOrWhiteSpace(name)) return;
        Current.Session.Title = _tabs.SelectedTab!.Text = name.Trim();
        Save();
    }

    private void EditInstructions()
    {
        if (Current == null) return;
        var text = Ask("Instructions sent with every message in this chat", Current.Session.SystemPrompt, true);
        if (text == null) return;
        Current.Session.SystemPrompt = text;
        Save();
    }

    private void DeleteChat()
    {
        var page = _tabs.SelectedTab;
        if (page == null || MessageBox.Show($"Delete '{page.Text}' and its history?", "Delete chat",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Current!.Cancel();
        _tabs.TabPages.Remove(page);
        page.Dispose();
        if (_tabs.TabCount == 0) NewChat();
        Save();
    }

    private void Save() => ChatStore.Save(Views.Select(v => v.Session));

    private string? Ask(string title, string value, bool multiline)
    {
        using var dialog = new Form
        {
            Text = title, ClientSize = new Size(460, multiline ? 220 : 80),
            StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false
        };
        var box = new TextBox { Text = value, Dock = DockStyle.Fill, Multiline = multiline };
        var ok = new Button { Text = "OK", Dock = DockStyle.Bottom, Height = 32, DialogResult = DialogResult.OK };
        dialog.Controls.Add(box);
        dialog.Controls.Add(ok);
        if (!multiline) dialog.AcceptButton = ok;
        return dialog.ShowDialog(this) == DialogResult.OK ? box.Text : null;
    }
}
