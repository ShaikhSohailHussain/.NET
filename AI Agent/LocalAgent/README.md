# Local AI Chat (OllamaChat)

## 1. Introduction
Local AI Chat is a Windows desktop chat application written in C# (Windows Forms).
It talks to AI models running on your own computer through Ollama.

- No API key or per-message fee
- After a model is downloaded, chats with local models work offline
- Prompts go to the Ollama server on your PC (default: http://localhost:11434/)

**Note:** this is a chat assistant, not an autonomous agent. It answers questions,
but it cannot open files, run commands, browse the web or change any system.

**Status:** compile-checked with stand-ins for the libraries. 

## 2. Features
- Several chats in separate tabs, each with its own history, model and instructions
- Replies appear as they are generated
- Stop button (a partial answer is kept)
- Message bubbles: you on the right, AI on the left
- Right-click a message to copy it
- New chat, Rename, Instructions, Delete chat
- Model dropdown showing installed models
- Download model menu with progress
- Chats are saved and restored after restart

## 3. What you can use it for
- Ask C#, X++ or SQL questions and get draft code
- Explain an error message or a piece of code you paste in
- Draft emails, documentation and test cases
- Summarise short text you paste in
- Compare how different models answer the same question

Always check the answers. Local models can be confidently wrong,
especially with less common languages such as X++.

## 4. Prerequisites
| Requirement | Details | Link |
|---|---|---|
| Windows | Windows 10 22H2 or later, or Windows 11 | |
| .NET 10 SDK | Needed to build and run | https://dotnet.microsoft.com/download |
| Ollama | Runs the models locally | https://ollama.com/download |
| At least one model | See the table below | https://ollama.com/library |
| IDE (optional) | Visual Studio with ".NET desktop development", or VS Code | https://visualstudio.microsoft.com/downloads/ |
| OllamaSharp | NuGet package, restored automatically on first build | https://www.nuget.org/packages/OllamaSharp |
| Internet | For installation, packages and model downloads | |

### Hardware (estimates)
| Model size | RAM | Examples |
|---|---|---|
| 1-3 GB | 8 GB | gemma3:1b, llama3.2:3b, phi4-mini |
| 4-8 GB | 16 GB | mistral:7b, qwen2.5-coder:7b, gemma4:12b |
| 14 GB or more | 32 GB, or a GPU with 16 GB or more | gpt-oss:20b |

A GPU is optional but makes replies much faster.
Check each model's license before using it at work.

## 5. Setup and run
1. Install the .NET SDK and check it: `dotnet --version`
2. Install Ollama and check it: `ollama --version`
3. Download a model: `ollama pull llama3.2:3b` or `ollama pull phi3:mini`
4. Confirm it is installed: `ollama list`
5. Unzip the project and open the folder: `cd OllamaChat`
6. Build: `dotnet build`
7. Run: `dotnet run`

If the app cannot reach Ollama, start it with `ollama serve`.

## 6. How to use
1. Choose a model in the **Model** dropdown.
2. Type a message and press **Enter** (Shift+Enter for a new line).
3. Press **Stop** to end a long answer.
4. Press **New chat** for a separate topic.
5. Press **Instructions** to set behaviour for that chat,
   for example: "You are a D365 F&O developer. Answer briefly with X++ examples."

## 7. Project structure
| File | Class | Role |
|---|---|---|
| Program.cs | `Program` | Entry point. Opens `ChatForm`. |
| ChatForm.cs | `ChatForm` | Main window: tabs, toolbar, model list, downloads, rename, delete, saving. |
| ChatView.cs | `ChatView` | Content of one tab: bubbles, input, Send, Stop, streaming the reply. |
| ChatSession.cs | `ChatTurn` | One message: role and text. |
| ChatSession.cs | `ChatSession` | One chat: title, model, instructions, messages. Builds the context. |
| ChatSession.cs | `ChatStore` | Loads and saves all chats as JSON. |
| OllamaChat.csproj | | Target framework and package reference. |

### Flow of one message
1. You press Enter in `ChatView`.
2. Your message is added to the `ChatSession`.
3. `BuildContext()` collects the instructions and recent messages.
4. `OllamaApiClient` sends them to Ollama.
5. The reply streams into the bubble.
6. The answer is added to the history.
7. `ChatStore` saves all chats.

## 8. How context (memory) works
The model remembers nothing between requests. Each request sends:
- the chat's instructions
- the newest messages that fit the history budget
- your new question

| Setting (ChatSession.cs) | Default | Meaning |
|---|---|---|
| `ContextSize` | 8192 | Tokens requested from Ollama (`num_ctx`) |
| `HistoryBudget` | 6000 | Approximate tokens for instructions and history |

Tokens are estimated as 4 characters each. Older messages remain visible
but are no longer sent to the model.

## 9. Using it inside your own application
Your application must be a Windows Forms app on modern .NET (not .NET Framework).

1. Copy `ChatForm.cs`, `ChatView.cs` and `ChatSession.cs`.
2. Add the package: `dotnet add package OllamaSharp`
3. Open the window:

```csharp
new OllamaChat.ChatForm("http://localhost:11434/", "llama3.2:3b").Show();
```

## 10. Data and security
- Chats are stored unencrypted in `%AppData%\OllamaChat\chats.json`.
- Do not paste passwords, keys or customer data.
- If the file is damaged, a copy is kept as `chats.json.bad`.
- Model names containing "cloud" send your prompts to Ollama's servers.

## 11. Limitations
- No file or image upload
- No tools or actions (not an agent)
- Plain text only: no formatted Markdown or code highlighting
- You can copy a whole message, but not select part of it
- Very long messages may display slowly or be cut off
- A very large new message is sent even if it exceeds the budget
- A download cannot be cancelled from the app, except by closing it
- The installed model list is read only when the app starts
- Windows only

## 12. Possible improvements
**High priority**
- Test on Windows and add unit tests for context trimming
- Pin the OllamaSharp version (it is currently `*`, meaning latest)
- Handle errors when saving chats
- Warn when a message is too large
- Add error logging

**Features**
- Upload text, PDF, Word and Excel files
- Markdown display with code blocks and a copy-code button
- Summarise old messages so long chats keep important facts
- Search across chats, and export a chat
- Cancel downloads and refresh the model list
- Settings screen for server address and context size

**Advanced**
- Search your own documents (RAG)
- Tool calling, so the model can use approved C# functions
- MCP support
- Secured API connection to D365 F&O, read-only at first
- Encrypt saved chats

## 13. Troubleshooting
| Problem | What to try |
|---|---|
| "Cannot reach Ollama" | Run `ollama serve`, then restart the app |
| Model dropdown is empty | Run `ollama pull llama3.2:3b`, then restart |
| First reply is slow | The model is loading |
| Every reply is slow | Use a smaller model; check `ollama ps` |
| Build cannot restore packages | Check internet, proxy and NuGet sources |
