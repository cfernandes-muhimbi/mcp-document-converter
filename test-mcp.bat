@echo off
echo Testing MCP Server and Client

echo.
echo === Building MCP Server ===
cd SimpleMCP.Server
dotnet build
if %errorlevel% neq 0 (
    echo Server build failed!
    pause
    exit /b 1
)

echo Server build successful!

echo.
echo === Building MCP Client ===
cd ..\MCP.Client.Test
dotnet build
if %errorlevel% neq 0 (
    echo Client build failed!
    pause
    exit /b 1
)

echo Client build successful!

echo.
echo === Running MCP Client Test ===
dotnet run

echo.
echo === Test Complete ===
pause