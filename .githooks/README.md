# Git Hooks Setup

This directory contains Git hooks for the repository.

## Pre-Commit Hook

The pre-commit hook automatically runs CSharpier to format C# files before committing.

### Setup Instructions

#### For Linux/macOS:

```bash
# Configure Git to use this hooks directory
git config core.hooksPath .githooks

# Make the hook executable
chmod +x .githooks/pre-commit
```

#### For Windows (Command Prompt):

```cmd
REM Configure Git to use this hooks directory
git config core.hooksPath .githooks

REM Copy the Windows batch file as pre-commit
copy .githooks\pre-commit.bat .githooks\pre-commit
```

#### For Windows (PowerShell):

```powershell
# Configure Git to use this hooks directory
git config core.hooksPath .githooks

# Copy the PowerShell script as pre-commit
Copy-Item .githooks/pre-commit.ps1 .githooks/pre-commit -Force
```

#### For Windows with Git Bash:

```bash
# Configure Git to use this hooks directory
git config core.hooksPath .githooks

# The shell script should work in Git Bash
chmod +x .githooks/pre-commit
```

### Available Hook Files

- **pre-commit** - Shell script for Unix/Linux/macOS/Git Bash
- **pre-commit.bat** - Batch file for Windows Command Prompt
- **pre-commit.ps1** - PowerShell script for Windows PowerShell/PowerShell Core

### What the Pre-Commit Hook Does

1. Checks if CSharpier is available
2. Runs `dotnet csharpier check .` to see if any files need formatting
3. If files need formatting:
   - Runs `dotnet csharpier format .` to format all C# files
   - Re-stages the formatted files with `git add -u`
   - Continues with the commit

### Manual Formatting

You can also format files manually at any time:

```bash
dotnet tool restore
dotnet csharpier format .
```

To check formatting without making changes:

```bash
dotnet csharpier check .
```

### Skipping the Hook

If you need to bypass the hook for a specific commit:

```bash
git commit --no-verify -m "Your commit message"
```

### CI/CD Integration

The build process also includes CSharpier formatting as a build target, ensuring consistent formatting across all environments. The CI pipeline also validates formatting:

```yaml
- name: Format check (CSharpier)
  run: dotnet csharpier check .
```
