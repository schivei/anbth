namespace Anbth.TagHelpers;

/// <summary>
/// Configuration options for Bootstrap theme customization.
/// </summary>
public class BootstrapThemeOptions
{
    /// <summary>
    /// Gets or sets the CSS variables to apply to the theme.
    /// Key-value pairs where the key is the CSS variable name (e.g., "--bs-primary") 
    /// and the value is the CSS value.
    /// </summary>
    public Dictionary<string, string> CssVariables { get; set; } = new();
}
