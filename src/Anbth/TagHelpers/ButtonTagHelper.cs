using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for rendering Bootstrap 5 buttons.
/// </summary>
[HtmlTargetElement("bs-button")]
public class ButtonTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the Bootstrap color variant (e.g., primary, secondary, success, danger, warning, info, light, dark, link).
    /// </summary>
    [HtmlAttributeName("variant")]
    public string? Variant { get; set; }

    /// <summary>
    /// Gets or sets whether to use the outline button style.
    /// </summary>
    [HtmlAttributeName("outline")]
    public bool Outline { get; set; }

    /// <summary>
    /// Gets or sets the button size (sm, lg).
    /// </summary>
    [HtmlAttributeName("size")]
    public string? Size { get; set; }

    /// <summary>
    /// Gets or sets the button type attribute (button, submit, reset).
    /// </summary>
    [HtmlAttributeName("type")]
    public string Type { get; set; } = "button";

    /// <summary>
    /// Gets or sets whether the button should be a block-level button (full width).
    /// </summary>
    [HtmlAttributeName("block")]
    public bool Block { get; set; }

    /// <summary>
    /// Gets or sets the Bootstrap Icon class name to display in the button.
    /// </summary>
    [HtmlAttributeName("icon")]
    public string? Icon { get; set; }

    /// <summary>
    /// Gets or sets the href attribute. If set, renders an anchor tag instead of a button.
    /// </summary>
    [HtmlAttributeName("href")]
    public string? Href { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Determine if we should render a button or an anchor
        if (!string.IsNullOrEmpty(Href))
        {
            output.TagName = "a";
            output.Attributes.SetAttribute("href", Href);
            output.Attributes.SetAttribute("role", "button");
        }
        else
        {
            output.TagName = "button";
            output.Attributes.SetAttribute("type", Type);
        }

        // Build CSS classes
        var classes = new List<string> { "btn" };

        // Add variant class
        var variant = Variant ?? "primary";
        if (Outline)
        {
            classes.Add($"btn-outline-{variant}");
        }
        else
        {
            classes.Add($"btn-{variant}");
        }

        // Add size class
        if (!string.IsNullOrEmpty(Size))
        {
            classes.Add($"btn-{Size}");
        }

        // Add block class (Bootstrap 5 uses d-grid wrapper or w-100 class)
        if (Block)
        {
            classes.Add("w-100");
        }

        // Set the class attribute
        var existingClasses = output.Attributes["class"]?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClasses))
        {
            classes.Insert(0, existingClasses);
        }
        output.Attributes.SetAttribute("class", string.Join(" ", classes));

        // Add icon if specified
        if (!string.IsNullOrEmpty(Icon))
        {
            output.PreContent.SetHtmlContent($"<i class=\"{Icon}\"></i> ");
        }
    }
}
