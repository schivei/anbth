using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Options;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for applying Bootstrap 5 theme with optional CSS variable customization.
/// </summary>
[HtmlTargetElement("bs-theme")]
public class ThemeTagHelper : TagHelper
{
    private readonly BootstrapThemeOptions _options;

    /// <summary>
    /// Gets or sets the theme name (light or dark).
    /// </summary>
    [HtmlAttributeName("name")]
    public string Name { get; set; } = "light";

    /// <summary>
    /// Initializes a new instance of the <see cref="ThemeTagHelper"/> class.
    /// </summary>
    /// <param name="options">The Bootstrap theme options.</param>
    public ThemeTagHelper(IOptions<BootstrapThemeOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value ?? new BootstrapThemeOptions();
    }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";

        // Set the data-bs-theme attribute
        output.Attributes.SetAttribute("data-bs-theme", Name);

        // Apply CSS variables if configured
        if (_options?.CssVariables?.Count > 0)
        {
            var styleValue = string.Join("; ", _options.CssVariables.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
            
            var existingStyle = output.Attributes["style"]?.Value?.ToString();
            if (!string.IsNullOrEmpty(existingStyle))
            {
                styleValue = existingStyle.TrimEnd(';') + "; " + styleValue;
            }
            
            output.Attributes.SetAttribute("style", styleValue);
        }
    }
}
