@echo off
echo Testing SimpleMCP Server Build

echo.
echo === Building MCP Server ===
cd SimpleMCP.Server
dotnet clean
dotnet restore
dotnet build --verbosity detailed

echo.
echo === Build Complete ===
pause