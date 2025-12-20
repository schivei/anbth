using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap columns using &lt;col&gt; tag.
/// Renders as a div with column classes.
/// </summary>
[HtmlTargetElement("col")]
public class ColCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the column size (1-12 or auto).
    /// </summary>
    [HtmlAttributeName("size")]
    public string? Size { get; set; }

    /// <summary>
    /// Gets or sets the column size for small screens (sm).
    /// </summary>
    [HtmlAttributeName("sm")]
    public string? Sm { get; set; }

    /// <summary>
    /// Gets or sets the column size for medium screens (md).
    /// </summary>
    [HtmlAttributeName("md")]
    public string? Md { get; set; }

    /// <summary>
    /// Gets or sets the column size for large screens (lg).
    /// </summary>
    [HtmlAttributeName("lg")]
    public string? Lg { get; set; }

    /// <summary>
    /// Gets or sets the column size for extra large screens (xl).
    /// </summary>
    [HtmlAttributeName("xl")]
    public string? Xl { get; set; }

    /// <summary>
    /// Gets or sets the column size for XXL screens (xxl).
    /// </summary>
    [HtmlAttributeName("xxl")]
    public string? Xxl { get; set; }

    /// <summary>
    /// Gets or sets the offset for the column.
    /// </summary>
    [HtmlAttributeName("offset")]
    public string? Offset { get; set; }

    /// <summary>
    /// Gets or sets the order for the column (use col-order).
    /// </summary>
    [HtmlAttributeName("order")]
    public new string? Order { get; set; }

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

        // Add column classes
        var classes = new List<string>();

        if (!string.IsNullOrEmpty(Size))
        {
            classes.Add(Size == "auto" ? "col-auto" : $"col-{Size}");
        }
        else
        {
            classes.Add("col");
        }

        if (!string.IsNullOrEmpty(Sm))
        {
            classes.Add($"col-sm-{Sm}");
        }

        if (!string.IsNullOrEmpty(Md))
        {
            classes.Add($"col-md-{Md}");
        }

        if (!string.IsNullOrEmpty(Lg))
        {
            classes.Add($"col-lg-{Lg}");
        }

        if (!string.IsNullOrEmpty(Xl))
        {
            classes.Add($"col-xl-{Xl}");
        }

        if (!string.IsNullOrEmpty(Xxl))
        {
            classes.Add($"col-xxl-{Xxl}");
        }

        if (!string.IsNullOrEmpty(Offset))
        {
            classes.Add($"offset-{Offset}");
        }

        if (!string.IsNullOrEmpty(Order))
        {
            classes.Add($"order-{Order}");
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
