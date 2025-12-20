using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap navbar. Activates on presence of 'bs-navbar' attribute on nav elements.
/// </summary>
[HtmlTargetElement("nav", Attributes = "bs-navbar")]
public class NavbarTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the navbar variant.
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets the navbar expand breakpoint.
    /// </summary>
    [HtmlAttributeName("bs-expand")]
    public string Expand { get; set; } = "lg";

    /// <summary>
    /// Gets or sets whether the navbar is fixed to the top.
    /// </summary>
    [HtmlAttributeName("bs-fixed")]
    public string? Fixed { get; set; }

    /// <summary>
    /// Gets or sets whether the navbar is sticky.
    /// </summary>
    [HtmlAttributeName("bs-sticky")]
    public string? Sticky { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-navbar");

        // Add base navbar class
        var classes = new List<string> { "navbar" };

        // Add expand class
        if (!string.IsNullOrEmpty(Expand))
        {
            classes.Add($"navbar-expand-{Expand}");
        }

        // Add variant
        if (Variant != Enums.BootstrapVariant.None)
        {
            if (Variant == Enums.BootstrapVariant.Dark)
            {
                classes.Add("navbar-dark");
            }
            else if (Variant == Enums.BootstrapVariant.Light)
            {
                classes.Add("navbar-light");
            }

            var bgClass = Helpers.BootstrapHelper.VariantToClass(Variant, "bg");
            if (!string.IsNullOrEmpty(bgClass))
            {
                classes.Add(bgClass);
            }
        }

        // Add fixed positioning
        if (!string.IsNullOrEmpty(Fixed))
        {
            classes.Add($"fixed-{Fixed}");
        }

        // Add sticky positioning
        if (!string.IsNullOrEmpty(Sticky))
        {
            classes.Add($"sticky-{Sticky}");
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
