using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.AI;

namespace OllamaChat;

/// <summary>The content of one tab: message bubbles, input box, Send and Stop.</summary>
public class ChatView : UserControl
{
    private readonly FlowLayoutPanel _messages = new()
    {
        Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false,
        FlowDirection = FlowDirection.TopDown, BackColor = Color.White, Padding = new Padding(8)
    };
    private readonly TextBox _input = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical,
        PlaceholderText = "Type a message. Enter sends, Shift+Enter adds a line."
    };
    private readonly Button _send = new() { Text = "Send", Dock = DockStyle.Right, Width = 90 };
    private readonly Button _stop = new() { Text = "Stop", Dock = DockStyle.Right, Width = 90, Enabled = false };
    private readonly Func<string, IChatClient> _clientFor;
    private CancellationTokenSource? _cancel;

    public ChatSession Session { get; }
    public bool IsBusy => _cancel != null;
    public event Action? Changed;

    public ChatView(ChatSession session, Func<string, IChatClient> clientFor)
    {
        Session = session;
        _clientFor = clientFor;
        Dock = DockStyle.Fill;

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(8) };
        bottom.Controls.Add(_input);
        bottom.Controls.Add(_stop);
        bottom.Controls.Add(_send);
        Controls.Add(_messages);
        Controls.Add(bottom);

        _send.Click += async (_, _) => await SendAsync();
        _stop.Click += (_, _) => _cancel?.Cancel();
        _input.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || e.Shift) return;
            e.SuppressKeyPress = true;
            await SendAsync();
        };
        _messages.SizeChanged += (_, _) => ResizeBubbles();

        foreach (var turn in session.Turns) AddBubble(turn.Text, turn.Role == "user");
    }

    public void Cancel() => _cancel?.Cancel();

    private async Task SendAsync()
    {
        var prompt = _input.Text.Trim();
        if (prompt.Length == 0 || IsBusy) return;
        if (Session.Model.Length == 0)
        {
            MessageBox.Show("Choose a model first.");
            return;
        }

        var question = new ChatTurn { Role = "user", Text = prompt };
        Session.Turns.Add(question);
        var userBubble = AddBubble(prompt, true);
        var reply = AddBubble("Thinking...", false);
        _input.Clear();

        var cancel = _cancel = new CancellationTokenSource();
        _send.Enabled = false;
        _stop.Enabled = true;
        var answer = "";
        try
        {
            // The whole context goes with every request.
            await foreach (var part in _clientFor(Session.Model).GetStreamingResponseAsync(
                Session.BuildContext(), ChatSession.Options(), cancel.Token))
            {
                if (IsDisposed) return;
                if (string.IsNullOrEmpty(part.Text)) continue;
                answer += part.Text;
                reply.Text = answer;
                _messages.ScrollControlIntoView(reply.Parent);
            }
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested) { }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(ex.Message, "Request failed");
        }
        finally
        {
            _cancel = null;
            cancel.Dispose();
        }
        if (IsDisposed) return;

        if (answer.Length > 0)
        {
            Session.Turns.Add(new ChatTurn { Role = "assistant", Text = answer });
        }
        else
        {
            // Nothing came back: undo, so the history stays clean and you can retry.
            Session.Turns.Remove(question);
            userBubble.Parent!.Dispose();
            reply.Parent!.Dispose();
            _input.Text = prompt;
        }
        _send.Enabled = true;
        _stop.Enabled = false;
        _input.Focus();
        Changed?.Invoke();
    }

    private Label AddBubble(string text, bool isUser)
    {
        var label = new Label
        {
            Text = text, AutoSize = true, UseMnemonic = false, Padding = new Padding(10),
            BackColor = isUser ? Color.FromArgb(204, 228, 255) : Color.FromArgb(238, 238, 238)
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add("Copy", null, (_, _) => { if (label.Text.Length > 0) Clipboard.SetText(label.Text); });
        label.ContextMenuStrip = menu;

        // The row spans the chat; the bubble sits right (you) or left (AI) inside it.
        var row = new Panel { Margin = new Padding(0, 4, 0, 4), Tag = isUser };
        row.Controls.Add(label);
        label.SizeChanged += (_, _) => PlaceBubble(row);
        _messages.Controls.Add(row);
        SizeRow(row);
        _messages.ScrollControlIntoView(row);
        return label;
    }

    private void SizeRow(Panel row)
    {
        row.Width = Math.Max(200, _messages.ClientSize.Width - 30);
        row.Controls[0].MaximumSize = new Size((int)(row.Width * 0.75), 0);
        PlaceBubble(row);
    }

    private static void PlaceBubble(Panel row)
    {
        var label = row.Controls[0];
        label.Left = (bool)row.Tag! ? row.Width - label.Width : 0;
        row.Height = label.Height;
    }

    private void ResizeBubbles()
    {
        foreach (var row in _messages.Controls.OfType<Panel>()) SizeRow(row);
    }
}
