# Anbth - ASP.NET Bootstrap Tag Helpers

A lightweight ASP.NET Core Razor Class Library that provides Tag Helpers for Bootstrap 5, making it easier to create Bootstrap components in your Razor Pages and MVC applications.

## Features

- **Bootstrap 5 Support**: Works with the latest Bootstrap 5 framework
- **Easy Integration**: Simple tag helpers that generate proper Bootstrap markup
- **Type-Safe**: Strongly-typed properties for all Bootstrap options
- **Themeable**: Support for Bootstrap's data-bs-theme with custom CSS variables
- **Icon Support**: Built-in support for Bootstrap Icons

## Installation

Install the package via NuGet:

```bash
dotnet add package Anbth
```

Or add it to your `.csproj` file:

```xml
<PackageReference Include="Anbth" Version="0.1.0" />
```

## Tag Helper Registration

Add the following to your `_ViewImports.cshtml` file:

```cshtml
@addTagHelper *, Anbth
```

## Theme Configuration (Optional)

You can configure custom CSS variables for your Bootstrap theme in your `Program.cs` or `Startup.cs`:

```csharp
builder.Services.Configure<BootstrapThemeOptions>(options =>
{
    options.CssVariables["--bs-primary"] = "#0066cc";
    options.CssVariables["--bs-secondary"] = "#6c757d";
    options.CssVariables["--bs-border-radius"] = "0.5rem";
});
```

## Usage Examples

### Button Tag Helper

Create Bootstrap buttons with various styles and options:

```cshtml
<!-- Primary button -->
<bs-button variant="primary">Click Me</bs-button>

<!-- Outline button -->
<bs-button variant="success" outline="true">Success</bs-button>

<!-- Button with size -->
<bs-button variant="danger" size="lg">Large Button</bs-button>

<!-- Button with icon (requires Bootstrap Icons) -->
<bs-button variant="info" icon="bi bi-heart-fill">Like</bs-button>

<!-- Block-level button -->
<bs-button variant="warning" block="true">Full Width Button</bs-button>

<!-- Link button -->
<bs-button variant="primary" href="/home">Go Home</bs-button>

<!-- Submit button -->
<bs-button variant="primary" type="submit">Submit Form</bs-button>
```

**Properties:**
- `variant`: Bootstrap color variant (primary, secondary, success, danger, warning, info, light, dark, link)
- `outline`: Use outline style (true/false)
- `size`: Button size (sm, lg)
- `type`: Button type (button, submit, reset) - default is "button"
- `block`: Full-width button (true/false)
- `icon`: Bootstrap Icon class name
- `href`: If set, renders as an anchor tag instead of a button

### Alert Tag Helper

Create Bootstrap alerts:

```cshtml
<!-- Basic alert -->
<bs-alert variant="info">This is an info alert!</bs-alert>

<!-- Dismissible alert -->
<bs-alert variant="warning" dismissible="true">
    This alert can be closed by the user.
</bs-alert>

<!-- Different variants -->
<bs-alert variant="success">Operation completed successfully!</bs-alert>
<bs-alert variant="danger">An error occurred!</bs-alert>
```

**Properties:**
- `variant`: Bootstrap color variant (primary, secondary, success, danger, warning, info, light, dark) - default is "info"
- `dismissible`: Show close button (true/false)

### Theme Tag Helper

Apply Bootstrap theme with optional CSS variable customization:

```cshtml
<!-- Light theme -->
<bs-theme name="light">
    <h1>Light Theme Content</h1>
    <bs-button variant="primary">Button</bs-button>
</bs-theme>

<!-- Dark theme -->
<bs-theme name="dark">
    <h1>Dark Theme Content</h1>
    <bs-button variant="primary">Button</bs-button>
</bs-theme>
```

**Properties:**
- `name`: Theme name (light, dark) - default is "light"

The theme tag helper will automatically apply any CSS variables configured through `BootstrapThemeOptions`.

## Include Bootstrap CSS and JavaScript

This library generates Bootstrap markup but does not include Bootstrap itself. You need to include Bootstrap 5 CSS and JavaScript in your application.

### Using CDN (Recommended for Quick Start)

Add to your `_Layout.cshtml`:

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>@ViewData["Title"]</title>
    
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" 
          rel="stylesheet" 
          integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" 
          crossorigin="anonymous">
    
    <!-- Bootstrap Icons (Optional) -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" 
          rel="stylesheet">
</head>
<body>
    @RenderBody()
    
    <!-- Bootstrap JavaScript -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js" 
            integrity="sha384-YvpcrYf0tY3lHB60NNkmXc5s9fDVZLESaAA55NDzOxhy9GkcIdslK1eN7N6jIeHz" 
            crossorigin="anonymous"></script>
</body>
</html>
```

## Building the Library

To build the library:

```bash
dotnet build
```

## Creating a NuGet Package

To create a NuGet package:

```bash
dotnet pack -c Release
```

The package will be created in `src/Anbth/bin/Release/`.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Repository

https://github.com/schivei/anbth
