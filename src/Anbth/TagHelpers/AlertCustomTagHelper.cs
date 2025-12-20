using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap alerts using &lt;alert&gt; tag.
/// </summary>
[HtmlTargetElement("alert")]
public class AlertCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the alert variant (color scheme).
    /// </summary>
    [HtmlAttributeName("variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.Primary;

    /// <summary>
    /// Gets or sets whether the alert is dismissible.
    /// </summary>
    [HtmlAttributeName("dismissible")]
    public bool Dismissible { get; set; }

    /// <summary>
    /// Gets or sets the fade animation flag.
    /// </summary>
    [HtmlAttributeName("fade")]
    public bool Fade { get; set; } = true;

    /// <summary>
    /// Gets or sets the alert ID.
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

        // Add base alert class
        var classes = new List<string> { "alert" };

        // Add variant class
        var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "alert");
        if (!string.IsNullOrEmpty(variantClass))
        {
            classes.Add(variantClass);
        }

        // Add dismissible classes
        if (Dismissible)
        {
            classes.Add("alert-dismissible");
            if (Fade)
            {
                classes.Add("fade");
                classes.Add("show");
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

        // Add role for accessibility
        if (!output.Attributes.ContainsName("role"))
        {
            output.Attributes.SetAttribute("role", "alert");
        }

        // Set ID if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }

        // Add dismiss button if dismissible
        if (Dismissible)
        {
            output.PostContent.AppendHtml(
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Close\"></button>"
            );
        }
    }
}
