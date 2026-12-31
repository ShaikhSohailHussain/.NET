using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;

namespace OllamaChat;

public class ChatTurn
{
    public string Role { get; set; } = "user";   // "user" or "assistant"
    public string Text { get; set; } = "";
}

/// <summary>One chat tab. The model remembers nothing: this history IS its memory.</summary>
public class ChatSession
{
    public const int ContextSize = 8192;          // tokens Ollama keeps for one request
    public const int HistoryBudget = 6000;        // the rest is left for the answer

    public string Title { get; set; } = "New chat";
    public string Model { get; set; } = "";
    public string SystemPrompt { get; set; } = "You are a helpful assistant.";
    public List<ChatTurn> Turns { get; set; } = new();

    // Rough estimate: about 4 characters per token for English text and code.
    private static int Tokens(string text) => text.Length / 4 + 4;

    /// <summary>System prompt + the newest turns that fit in the budget, oldest first.</summary>
    public List<ChatMessage> BuildContext()
    {
        var picked = new List<ChatMessage>();
        int used = Tokens(SystemPrompt);

        for (int i = Turns.Count - 1; i >= 0; i--)
        {
            var turn = Turns[i];
            used += Tokens(turn.Text);
            // The newest message is always sent, even if it is very long.
            if (used > HistoryBudget && picked.Count > 0) break;
            var role = turn.Role == "assistant" ? ChatRole.Assistant : ChatRole.User;
            picked.Insert(0, new ChatMessage(role, turn.Text));
        }

        // Do not start the history with an answer whose question was cut off.
        while (picked.Count > 1 && picked[0].Role == ChatRole.Assistant) picked.RemoveAt(0);

        picked.Insert(0, new ChatMessage(ChatRole.System, SystemPrompt));
        return picked;
    }

    public static ChatOptions Options() =>
        new ChatOptions().AddOllamaOption(OllamaOption.NumCtx, ContextSize);
}

/// <summary>Saves all tabs to a JSON file so the context survives a restart.</summary>
public static class ChatStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OllamaChat", "chats.json");

    public static List<ChatSession> Load()
    {
        if (!File.Exists(FilePath)) return new();
        try
        {
            return JsonSerializer.Deserialize<List<ChatSession>>(File.ReadAllText(FilePath)) ?? new();
        }
        catch (JsonException)
        {
            File.Copy(FilePath, FilePath + ".bad", true);   // keep the damaged file
            return new();
        }
    }

    public static void Save(IEnumerable<ChatSession> sessions)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(sessions));
    }
}
