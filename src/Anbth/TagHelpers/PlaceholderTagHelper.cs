using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap placeholders. Activates on presence of 'bs-placeholder' attribute.
/// </summary>
[HtmlTargetElement("span", Attributes = "bs-placeholder")]
[HtmlTargetElement("div", Attributes = "bs-placeholder")]
public class PlaceholderTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the placeholder size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets the placeholder color variant.
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets whether to use glow animation.
    /// </summary>
    [HtmlAttributeName("bs-glow")]
    public bool Glow { get; set; }

    /// <summary>
    /// Gets or sets whether to use wave animation.
    /// </summary>
    [HtmlAttributeName("bs-wave")]
    public bool Wave { get; set; }

    /// <summary>
    /// Gets or sets the column width (1-12).
    /// </summary>
    [HtmlAttributeName("bs-col")]
    public int? Col { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-placeholder");

        // Add base placeholder class
        var classes = new List<string> { "placeholder" };

        // Add size class
        var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
        if (!string.IsNullOrEmpty(sizeClass))
        {
            classes.Add($"placeholder-{sizeClass}");
        }

        // Add variant
        if (Variant != Enums.BootstrapVariant.None)
        {
            var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "bg");
            if (!string.IsNullOrEmpty(variantClass))
            {
                classes.Add(variantClass);
            }
        }

        // Add animation
        if (Glow)
        {
            classes.Add("placeholder-glow");
        }

        if (Wave)
        {
            classes.Add("placeholder-wave");
        }

        // Add column width
        if (Col.HasValue && Col.Value >= 1 && Col.Value <= 12)
        {
            classes.Add($"col-{Col.Value}");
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
