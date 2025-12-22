using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap rows using &lt;row&gt; tag.
/// Renders as a div with row classes.
/// </summary>
[HtmlTargetElement("row")]
public class RowCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the gutter size (0-5).
    /// </summary>
    [HtmlAttributeName("gutter")]
    public int? Gutter { get; set; }

    /// <summary>
    /// Gets or sets the horizontal gutter size (gx-0 to gx-5).
    /// </summary>
    [HtmlAttributeName("gutter-x")]
    public int? GutterX { get; set; }

    /// <summary>
    /// Gets or sets the vertical gutter size (gy-0 to gy-5).
    /// </summary>
    [HtmlAttributeName("gutter-y")]
    public int? GutterY { get; set; }

    /// <summary>
    /// Gets or sets the id attribute.
    /// </summary>
    [HtmlAttributeName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";

        // Add row class
        var classes = new List<string> { "row" };

        // Add gutter classes
        if (Gutter.HasValue)
        {
            classes.Add($"g-{Gutter.Value}");
        }

        if (GutterX.HasValue)
        {
            classes.Add($"gx-{GutterX.Value}");
        }

        if (GutterY.HasValue)
        {
            classes.Add($"gy-{GutterY.Value}");
        }

        // Set id if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }

        // Merge with existing classes
        var existingClass = output
            .Attributes.FirstOrDefault(a => a.Name == "class")
            ?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }

        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
