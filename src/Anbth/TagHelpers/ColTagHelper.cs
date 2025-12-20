using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap columns. Activates on presence of 'bs-col' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-col")]
public class ColTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the column size (1-12 or auto).
    /// </summary>
    [HtmlAttributeName("bs-col")]
    public string? ColSize { get; set; }

    /// <summary>
    /// Gets or sets the column size for small screens.
    /// </summary>
    [HtmlAttributeName("bs-col-sm")]
    public string? ColSm { get; set; }

    /// <summary>
    /// Gets or sets the column size for medium screens.
    /// </summary>
    [HtmlAttributeName("bs-col-md")]
    public string? ColMd { get; set; }

    /// <summary>
    /// Gets or sets the column size for large screens.
    /// </summary>
    [HtmlAttributeName("bs-col-lg")]
    public string? ColLg { get; set; }

    /// <summary>
    /// Gets or sets the column size for extra large screens.
    /// </summary>
    [HtmlAttributeName("bs-col-xl")]
    public string? ColXl { get; set; }

    /// <summary>
    /// Gets or sets the column size for XXL screens.
    /// </summary>
    [HtmlAttributeName("bs-col-xxl")]
    public string? ColXxl { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Add column classes
        var classes = new List<string>();

        if (!string.IsNullOrEmpty(ColSize))
        {
            classes.Add(ColSize == "auto" ? "col-auto" : $"col-{ColSize}");
        }
        else
        {
            classes.Add("col");
        }

        if (!string.IsNullOrEmpty(ColSm))
        {
            classes.Add($"col-sm-{ColSm}");
        }

        if (!string.IsNullOrEmpty(ColMd))
        {
            classes.Add($"col-md-{ColMd}");
        }

        if (!string.IsNullOrEmpty(ColLg))
        {
            classes.Add($"col-lg-{ColLg}");
        }

        if (!string.IsNullOrEmpty(ColXl))
        {
            classes.Add($"col-xl-{ColXl}");
        }

        if (!string.IsNullOrEmpty(ColXxl))
        {
            classes.Add($"col-xxl-{ColXxl}");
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
