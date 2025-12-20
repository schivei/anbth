@echo off
REM Pre-commit hook to format C# files with CSharpier (Windows version)

echo Running CSharpier...

REM Check if dotnet tool is available
where dotnet >nul 2>nul
if %errorlevel% neq 0 (
    echo dotnet CLI not found. Skipping CSharpier.
    exit /b 0
)

REM Run CSharpier on all staged C# files
dotnet tool restore >nul 2>&1
dotnet csharpier check . >nul 2>&1

if %errorlevel% neq 0 (
    echo Formatting files with CSharpier...
    dotnet csharpier format .
    
    REM Add formatted files back to staging
    git add -u
    
    echo Files formatted and re-staged.
)

exit /b 0
