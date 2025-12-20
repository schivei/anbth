# Git Hooks Setup

This directory contains Git hooks for the repository.

## Pre-Commit Hook

The pre-commit hook automatically runs CSharpier to format C# files before committing.

### Setup

To enable the hooks, run the following command from the repository root:

```bash
git config core.hooksPath .githooks
```

This will configure Git to use the hooks in this directory instead of `.git/hooks`.

### What the Pre-Commit Hook Does

1. Checks if CSharpier is available
2. Runs `dotnet csharpier . --check` to see if any files need formatting
3. If files need formatting:
   - Runs `dotnet csharpier .` to format all C# files
   - Re-stages the formatted files with `git add -u`
   - Continues with the commit

### Manual Formatting

You can also format files manually at any time:

```bash
dotnet tool restore
dotnet csharpier .
```

### CI/CD Integration

The build process also includes CSharpier formatting as a build target, ensuring consistent formatting across all environments.
