using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap buttons. Activates on presence of 'bs-button' attribute on button/a elements.
/// </summary>
[HtmlTargetElement("button", Attributes = "bs-button")]
[HtmlTargetElement("a", Attributes = "bs-button")]
[HtmlTargetElement("input", Attributes = "bs-button", TagStructure = TagStructure.WithoutEndTag)]
public class ButtonTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the button variant (color scheme).
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.Primary;

    /// <summary>
    /// Gets or sets the button size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets whether the button has outline styling.
    /// </summary>
    [HtmlAttributeName("bs-outline")]
    public bool Outline { get; set; }

    /// <summary>
    /// Gets or sets whether the button is disabled.
    /// </summary>
    [HtmlAttributeName("bs-disabled")]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets whether the button is active.
    /// </summary>
    [HtmlAttributeName("bs-active")]
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets whether the button is a block button (full width).
    /// </summary>
    [HtmlAttributeName("bs-block")]
    public bool Block { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-button");

        // Add base button class
        var classes = new List<string> { "btn" };

        // Add variant class
        var prefix = Outline ? "btn-outline" : "btn";
        var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, prefix);
        if (!string.IsNullOrEmpty(variantClass))
        {
            classes.Add(variantClass);
        }

        // Add size class
        var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
        if (!string.IsNullOrEmpty(sizeClass))
        {
            classes.Add($"btn-{sizeClass}");
        }

        // Add active class
        if (Active)
        {
            classes.Add("active");
        }

        // Add block styling
        if (Block)
        {
            classes.Add("w-100");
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

        // Handle disabled state
        if (Disabled)
        {
            if (output.TagName == "button" || output.TagName == "input")
            {
                output.Attributes.SetAttribute("disabled", "disabled");
            }
            else if (output.TagName == "a")
            {
                classes.Add("disabled");
                output.Attributes.SetAttribute("class", string.Join(" ", classes));
                output.Attributes.SetAttribute("aria-disabled", "true");
                output.Attributes.SetAttribute("tabindex", "-1");
            }
        }

        // For anchor tags, ensure role is set if not present
        if (output.TagName == "a" && !output.Attributes.ContainsName("role"))
        {
            output.Attributes.SetAttribute("role", "button");
        }
    }
}
