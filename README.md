# SimpleMCP.Server

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![MCP](https://img.shields.io/badge/Model_Context_Protocol-0.4.0--preview-blue)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)

A demonstration **Model Context Protocol (MCP) server** built in C# / .NET 8, showing how to integrate [Nutrient Document Converter Services](https://www.nutrient.io/sdk/document-converter-services/) into an AI-powered workflow in just a few lines of code.

> This project was created as an internal demo to show how customers of Nutrient Document Converter Services can expose document-conversion capabilities as MCP tools — consumable by AI assistants such as **VS Code GitHub Copilot** and **Claude Desktop** without any additional integration layer.

---

## Demo Highlights

- Create an MCP server with the official `ModelContextProtocol` NuGet package (the same package Microsoft used to build Azure MCP)
- Expose Nutrient Document Converter Services as an MCP tool callable from any MCP-compatible AI client
- Integrate with **VS Code GitHub Copilot** using a single `mcp.json` config file
- Integrate with **Claude Desktop** using a single `mcp.json` config file
- Use the included **.NET console test client** to exercise all tools programmatically

---

## Features

| Tool | Description |
|------|-------------|
| `Addition` | Adds two integers |
| `Subtraction` | Subtracts the second and third integers from the first |
| `Reverse` | Reverses a string character by character |
| `ConvertToPDFA` | Converts a local document to **PDF/A-2B** format via Nutrient Document Converter Services |

---

## Architecture

```
┌─────────────────────────┐        stdio (JSON-RPC)       ┌──────────────────────────┐
│  MCP Client             │ ◄────────────────────────────► │  SimpleMCP.Server        │
│  (VS Code Copilot /     │                                │  (C# / .NET 8)           │
│   Claude Desktop /      │                                │                          │
│   MCP.Client.Test)      │                                │  CalculatorTool          │
└─────────────────────────┘                                │  ├─ Addition             │
                                                           │  ├─ Subtraction          │
                                                           │  ├─ Reverse              │
                                                           │  └─ ConvertToPDFA ───────┼──► Nutrient Document
                                                           └──────────────────────────┘    Converter Service
                                                                                           (Remote Cloud VM)
                                                                                           SOAP / HTTP
```

---

## Prerequisites

| Requirement | Details |
|-------------|---------|
| **.NET 8.0 SDK** | [Download](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) |
| **Nutrient Document Converter Services** | Required for the `ConvertToPDFA` tool. [Download & Docs](https://www.nutrient.io/sdk/document-converter-services/) |
| **VS Code + GitHub Copilot** | Optional — for VS Code MCP integration |
| **Claude Desktop** | Optional — for Claude MCP integration |

> The Nutrient Document Converter Service must be deployed and network-accessible. Update the service URL in `SimpleMCP.Server/Program.cs` to match your deployment (see [Configuration](#configuration)).

---

## Getting Started

### 1. Restore & Build

```bash
# Build the MCP server
cd SimpleMCP.Server
dotnet restore
dotnet build

# Build the test client (optional)
cd ../MCP.Client.Test
dotnet restore
dotnet build
```

Or use the provided scripts from the solution root:

```bash
# Build & run both projects (Windows)
test-mcp.bat

# PowerShell equivalent
.\test-mcp.ps1
```

### 2. Run the MCP Server

The server communicates via **stdio** (standard input/output). When integrated with an MCP client it is launched automatically. To run it manually:

```bash
cd SimpleMCP.Server
dotnet run
```

The server will listen on stdin/stdout for JSON-RPC MCP messages. Logs are written to **stderr**.

### 3. Run the .NET Test Client

```bash
cd MCP.Client.Test
dotnet run
```

The test client:
1. Launches `SimpleMCP.Server` as a child process automatically
2. Lists all available tools
3. Prompts you interactively for inputs (file path, string to reverse, numbers)
4. Calls each tool and prints the result

Or use the convenience script from the solution root:

```bash
# Starts server in background, then runs the client
run-test.bat
```

---

## Integration with VS Code GitHub Copilot

Add the following to your VS Code MCP configuration file (`.vscode/mcp.json` or user-level `settings.json`):

```json
{
  "mcpServers": {
    "simpleMcp": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "D:\\AI\\MCP\\MCP.Server\\SimpleMCP.Server\\SimpleMCP.Server.csproj"
      ]
    }
  }
}
```

Once configured, open GitHub Copilot Chat in VS Code and ask it to use the MCP tools, for example:

> *"Convert C:\Documents\report.docx to PDF/A"*

Copilot will automatically invoke the `ConvertToPDFA` tool on the SimpleMCP server.

---

## Integration with Claude Desktop

Add the following to your Claude Desktop MCP configuration (typically `%APPDATA%\Claude\claude_desktop_config.json`):

```json
{
  "mcpServers": {
    "simpleMcp": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "D:\\AI\\MCP\\MCP.Server\\SimpleMCP.Server\\SimpleMCP.Server.csproj"
      ]
    }
  }
}
```

Restart Claude Desktop. The SimpleMCP tools will appear in the tool list. You can then prompt Claude:

> *"Convert C:\Documents\report.docx to PDF/A"*

---

## Tools Reference

### `ConvertToPDFA`

Converts a local document to PDF/A-2B format using Nutrient Document Converter Services.

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `filePath` | `string` | Yes | Absolute path to the source document (e.g., `.docx`, `.xlsx`, `.msg`) |
| `outputPath` | `string` | No | Directory to save the converted file. Defaults to the same directory as the source. |

**Output:** String message — either the path of the converted file on success, or an error description.

**Output file naming:** `{originalName}_PDFA.pdf` — e.g., `report_PDFA.pdf`

**PDF/A Profile:** PDF/A-2B with embedded fonts and post-processing enabled.

---

### `Addition`

Adds two integers.

| Parameter | Type | Description |
|-----------|------|-------------|
| `firstNumber` | `int` | First operand |
| `secondNumber` | `int` | Second operand |

**Output:** `int`

---

### `Subtraction`

Subtracts the second and third numbers from the first.

| Parameter | Type | Description |
|-----------|------|-------------|
| `firstNumber` | `int` | First operand |
| `secondNumber` | `int` | Value to subtract |
| `thirdNumber` | `int` | Value to subtract |

**Output:** `int` — result of `firstNumber - secondNumber - thirdNumber`

---

### `Reverse`

Reverses a string character by character.

| Parameter | Type | Description |
|-----------|------|-------------|
| `sentence` | `string` | Input string to reverse |

**Output:** `string` — reversed input

---

## Configuration

### Nutrient Service URL

The Nutrient Document Converter Service endpoint is configured in `SimpleMCP.Server/Program.cs`:

```csharp
string serviceUrl = "http://172.190.52.11:41734/Muhimbi.DocumentConverter.WebService/";
```

Update this to the IP address or hostname of your Nutrient Document Converter Service deployment.

### SOAP Binding Settings

| Setting | Value |
|---------|-------|
| Security | `TransportCredentialOnly` (Windows credentials) |
| Send timeout | 120 minutes |
| Receive timeout | 120 minutes |
| Max message size | 50 MB |
| Max array / string length | 50 MB |

### Logging

All server logs are written to **stderr** at `Trace` level and above, so they do not interfere with the stdio MCP transport on stdout.

---

## Project Structure

```
MCP.Server/
├── MCP.Server.sln                         # Solution file
│
├── SimpleMCP.Server/                      # MCP server project
│   ├── Program.cs                         # Entry point + all tool definitions
│   ├── SimpleMCP.Server.csproj            # Project config & NuGet references
│   └── Connected Services/
│       └── ServiceReference1/
│           ├── Reference.cs               # Auto-generated SOAP proxy (Nutrient WSDL)
│           └── ConnectedService.json      # Service reference metadata
│
├── MCP.Client.Test/                       # Interactive .NET test client
│   ├── Program.cs                         # Client entry point
│   ├── MCP.Client.Test.csproj
│   └── README.md                          # Client-specific documentation
│
├── test-mcp.bat                           # Build & run both projects (cmd)
├── test-mcp.ps1                           # Build & run both projects (PowerShell)
├── test-server-build.bat                  # Server-only clean/restore/build
└── run-test.bat                           # Start server in background, run client
```

---

## External Dependencies

### Nutrient Document Converter Services (formerly Muhimbi)

- **Product page:** https://www.nutrient.io/sdk/document-converter-services/
- **Protocol:** SOAP over HTTP
- **WSDL:** The proxy class in `Connected Services/ServiceReference1/Reference.cs` was generated from the service WSDL
- **Supported input formats:** Word, Excel, PowerPoint, Outlook messages, images, HTML, and many more
- **Output:** PDF, PDF/A, and other formats
- **Watermark note:** The trial/evaluation version of the service adds a "Muhimbi Document Converter Services" watermark to converted documents

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `ModelContextProtocol` | 0.4.0-preview.2 | MCP server & client framework |
| `Microsoft.Extensions.Hosting` | 9.0.9 | Application builder, DI, hosting |
| `System.ServiceModel.Http` | 8.x | WCF/SOAP HTTP client |
| `System.ServiceModel.NetTcp` | 8.x | WCF transport support |
| `System.ServiceModel.Primitives` | 8.x | WCF core primitives |

> The `ModelContextProtocol` package is the official Microsoft MCP package — the same one used to build Azure MCP.

---

## Testing

### Using the .NET Test Client

```bash
cd MCP.Client.Test
dotnet run
```

The client will:
1. Auto-start the MCP server
2. Print available tools
3. Prompt for a file path to convert to PDF/A
4. Prompt for a string to reverse
5. Prompt for two numbers to add
6. Prompt for three numbers to subtract
7. Print results for each

### Using Build & Test Scripts

| Script | Purpose |
|--------|---------|
| `test-mcp.bat` | Clean, restore, build both projects, run test client |
| `test-mcp.ps1` | PowerShell equivalent of `test-mcp.bat` |
| `test-server-build.bat` | Verify server builds cleanly (no client run) |
| `run-test.bat` | Start server in background, run client in foreground |

---

## Known Issues & Notes

- **Addition offset:** The `Addition` tool currently returns `firstNumber + secondNumber + 300`. This is a demo artifact and does not affect the PDF/A conversion functionality.
- **Service URL:** Update `serviceUrl` in `SimpleMCP.Server/Program.cs` to match your Nutrient service deployment before running.
- **File size:** The SOAP binding supports documents up to 50 MB. Larger files will fail.
- **Windows credentials:** The service binding uses Windows authentication (`HttpClientCredentialType.Windows`). Ensure the machine running the server has network access to the Nutrient service host.
- **Stdio conflict:** When running the server manually alongside an MCP client already connected to it (e.g., VS Code Copilot), a port/process conflict may occur. Stop one client before starting another.

---

## Contributing

This project is provided as a demonstration. Feel free to fork and extend it — for example, exposing additional Nutrient Document Converter operations (watermarking, merging, splitting) as additional MCP tools.

---

## License

This project is provided as-is for demonstration purposes.
