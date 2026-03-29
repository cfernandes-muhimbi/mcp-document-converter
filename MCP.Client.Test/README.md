# MCP Client Test Application

This console application tests the MCP server and its document conversion functionality.

## Features

- Connects to the MCP server via stdio transport
- Lists available tools from the server
- Tests calculator tools (Addition, Subtraction)
- Tests document conversion (ConvertToPdf)
- Creates a test document and converts it to PDF
- Provides detailed logging of all operations

## Prerequisites

- .NET 8.0 SDK
- Muhimbi Document Converter Service running on localhost:41734
- MCP server project (SimpleMCP.Server) built and ready

## Usage

1. Navigate to the MCP.Client.Test directory
2. Run the client:
   ```bash
   dotnet run
   ```

## What it tests

1. **Connection**: Establishes stdio connection with the MCP server
2. **Tool Discovery**: Lists all available tools from the server
3. **Calculator Tools**: Tests basic arithmetic operations
4. **Document Conversion**: 
   - Creates a test text file
   - Calls ConvertToPdf tool to convert it
   - Verifies the PDF output was created
   - Cleans up temporary files

## Expected Output

The application will log:
- Connection status
- Available tools list
- Calculator test results
- Document conversion progress
- File creation confirmation
- Any errors encountered

## Notes

- The client automatically starts the MCP server as a child process
- Test files are created in the current directory
- The client handles cleanup of temporary files
- All operations are logged with timestamps