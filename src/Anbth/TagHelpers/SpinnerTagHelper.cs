using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap spinners. Activates on presence of 'bs-spinner' attribute.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-spinner")]
[HtmlTargetElement("span", Attributes = "bs-spinner")]
public class SpinnerTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the spinner type (border or grow).
    /// </summary>
    [HtmlAttributeName("bs-type")]
    public string Type { get; set; } = "border";

    /// <summary>
    /// Gets or sets the spinner size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets the spinner color variant.
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-spinner");

        // Add base spinner class
        var classes = new List<string>();

        if (Type.ToLower() == "grow")
        {
            classes.Add("spinner-grow");
        }
        else
        {
            classes.Add("spinner-border");
        }

        // Add size class
        if (Size == Enums.BootstrapSize.Small)
        {
            classes.Add(Type.ToLower() == "grow" ? "spinner-grow-sm" : "spinner-border-sm");
        }

        // Add variant
        if (Variant != Enums.BootstrapVariant.None)
        {
            var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "text");
            if (!string.IsNullOrEmpty(variantClass))
            {
                classes.Add(variantClass);
            }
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

        // Add accessibility attributes
        output.Attributes.SetAttribute("role", "status");

        // Add visually hidden span if no content
        output.PostContent.AppendHtml("<span class=\"visually-hidden\">Loading...</span>");
    }
}
