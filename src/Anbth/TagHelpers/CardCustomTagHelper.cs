using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap cards using the &lt;card&gt; tag.
/// </summary>
[HtmlTargetElement("card")]
public class CardCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the card variant for background/border.
    /// </summary>
    [HtmlAttributeName("variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets the text color variant.
    /// </summary>
    [HtmlAttributeName("text-variant")]
    public Enums.BootstrapVariant TextVariant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets text alignment.
    /// </summary>
    [HtmlAttributeName("text-align")]
    public Enums.TextAlignment TextAlign { get; set; } = Enums.TextAlignment.None;

    /// <summary>
    /// Gets or sets the element ID.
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
        output.TagMode = TagMode.StartTagAndEndTag;

        // Add base card class
        var classes = new List<string> { "card" };

        // Add variant class
        if (Variant != Enums.BootstrapVariant.None)
        {
            var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "text-bg");
            if (!string.IsNullOrEmpty(variantClass))
            {
                classes.Add(variantClass);
            }
        }

        // Add text variant
        if (TextVariant != Enums.BootstrapVariant.None)
        {
            var textClass = Helpers.BootstrapHelper.VariantToClass(TextVariant, "text");
            if (!string.IsNullOrEmpty(textClass))
            {
                classes.Add(textClass);
            }
        }

        // Add text alignment
        if (TextAlign != Enums.TextAlignment.None)
        {
            var alignClass = TextAlign switch
            {
                Enums.TextAlignment.Start => "text-start",
                Enums.TextAlignment.Center => "text-center",
                Enums.TextAlignment.End => "text-end",
                _ => null,
            };
            if (!string.IsNullOrEmpty(alignClass))
            {
                classes.Add(alignClass);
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

        // Set ID if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }
    }
}
