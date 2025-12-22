using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap badges. Activates on presence of 'bs-badge' attribute on span or a elements.
/// </summary>
[HtmlTargetElement("span", Attributes = "bs-badge")]
[HtmlTargetElement("a", Attributes = "bs-badge")]
public class BadgeTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the badge variant (color scheme).
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.Primary;

    /// <summary>
    /// Gets or sets whether the badge has rounded pill styling.
    /// </summary>
    [HtmlAttributeName("bs-pill")]
    public bool Pill { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-badge");

        // Add base badge class
        var classes = new List<string> { "badge" };

        // Add variant class
        var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "text-bg");
        if (!string.IsNullOrEmpty(variantClass))
        {
            classes.Add(variantClass);
        }

        // Add pill class if specified
        if (Pill)
        {
            classes.Add("rounded-pill");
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
