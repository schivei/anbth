#!/usr/bin/env pwsh
# Pre-commit hook to format C# files with CSharpier (PowerShell version - cross-platform)

Write-Host "Running CSharpier..." -ForegroundColor Cyan

# Check if dotnet tool is available
$dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnetCmd) {
    Write-Host "dotnet CLI not found. Skipping CSharpier." -ForegroundColor Yellow
    exit 0
}

# Run CSharpier on all staged C# files
dotnet tool restore *>$null
$checkResult = dotnet csharpier check . *>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host "Formatting files with CSharpier..." -ForegroundColor Yellow
    dotnet csharpier format .
    
    # Add formatted files back to staging
    git add -u
    
    Write-Host "Files formatted and re-staged." -ForegroundColor Green
}

exit 0
