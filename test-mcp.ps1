# PowerShell script to test MCP server and client

Write-Host "Testing MCP Server and Client" -ForegroundColor Green

# Test server build
Write-Host "`n=== Building MCP Server ===" -ForegroundColor Yellow
Set-Location "SimpleMCP.Server"
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "Server build failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Server build successful!" -ForegroundColor Green

# Test client build
Write-Host "`n=== Building MCP Client ===" -ForegroundColor Yellow
Set-Location "..\MCP.Client.Test"
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "Client build failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Client build successful!" -ForegroundColor Green

# Run the client test
Write-Host "`n=== Running MCP Client Test ===" -ForegroundColor Yellow
dotnet run

Write-Host "`n=== Test Complete ===" -ForegroundColor Green