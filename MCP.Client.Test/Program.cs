using ModelContextProtocol.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var serverProjectPath = @"D:\AI\MCP\MCP.Server\SimpleMCP.Server\SimpleMCP.Server.csproj";

        var transport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "SimpleMCP Server",
            Command = "dotnet",
            Arguments = ["run", "--project", serverProjectPath, "--no-build"],
            WorkingDirectory = Path.GetDirectoryName(serverProjectPath)
        });

        await using var client = await McpClient.CreateAsync(transport);

        // List tools
        var tools = await client.ListToolsAsync();
        Console.WriteLine("Tools:");
        foreach (var t in tools) Console.WriteLine($"- {t.Name}: {t.Description}");
        Console.WriteLine();


        // ... existing usings and Program class from your client

        // After your existing Addition/Subtraction calls, add:

        Console.WriteLine();
        Console.Write("Enter a local file path to convert to PDF/A: ");
        var path = Console.ReadLine() ?? string.Empty;

        Console.Write("Optional: enter an output directory (leave blank to save next to the input): ");
        var outDir = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(outDir)) outDir = null;

        // IMPORTANT: param names must match the server method exactly: filePath, outputPath
        var pdfaArgs = new ReadOnlyDictionary<string, object?>(
            new Dictionary<string, object?>
            {
                ["filePath"] = path,
                ["outputPath"] = outDir
            }
        );

        try
        {
            var pdfaResp = await client.CallToolAsync("ConvertToPDFA", pdfaArgs);
            Console.WriteLine("PDF/A -> " + ReadContent(pdfaResp));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in ConvertToPDFA: {ex.Message}\n{ex}");
        }





        Console.Write("Enter the string to be reversed: ");
        var sentence = Console.ReadLine() ?? string.Empty;

        var revArgs = new ReadOnlyDictionary<string, object?>(
            new Dictionary<string, object?>
            {
                ["sentence"] = sentence // must match server param name exactly
            }
        );

        try
        {
            var reverseResp = await client.CallToolAsync("Reverse", revArgs);
            Console.WriteLine("Reversed: " + ReadContent(reverseResp));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}\n{ex}");
        }




        // --- Ask user for numbers for Addition ---
        Console.Write("Enter first number: ");
        var first = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter second number: ");
        var second = int.Parse(Console.ReadLine() ?? "0");

        var addArgs = new Dictionary<string, object?>
        {
            ["firstNumber"] = first,
            ["secondNumber"] = second
        };

        var addResp = await client.CallToolAsync("Addition", addArgs);
        Console.WriteLine("Addition -> " + ReadContent(addResp));

        // --- Ask user for numbers for Subtraction ---
        Console.Write("Enter first number: ");
        var s1 = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter second number: ");
        var s2 = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter third number: ");
        var s3 = int.Parse(Console.ReadLine() ?? "0");

        var subArgs = new Dictionary<string, object?>
        {
            ["firstNumber"] = s1,
            ["secondNumber"] = s2,
            ["thirdNumber"] = s3
        };

        var subResp = await client.CallToolAsync("Subtraction", subArgs);
        Console.WriteLine("Subtraction -> " + ReadContent(subResp));
    }

    // Helper to extract readable text
    static string ReadContent(object resp)
    {
        var json = JsonSerializer.Serialize(resp);
        using var doc = JsonDocument.Parse(json);

        if (doc.RootElement.TryGetProperty("content", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in arr.EnumerateArray())
            {
                if (item.TryGetProperty("text", out var text))
                    return text.GetString() ?? "";
                if (item.TryGetProperty("json", out var j))
                    return j.ToString();
            }
        }

        return doc.RootElement.ToString();
    }
}
