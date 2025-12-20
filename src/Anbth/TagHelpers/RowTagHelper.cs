using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap rows. Activates on presence of 'bs-row' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-row")]
public class RowTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the gutter size.
    /// </summary>
    [HtmlAttributeName("bs-gutter")]
    public int? Gutter { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-row");

        // Add row class
        var classes = new List<string> { "row" };

        // Add gutter class
        if (Gutter.HasValue)
        {
            classes.Add($"g-{Gutter.Value}");
        }

        // Merge with existing classes
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }

        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
