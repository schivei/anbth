using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap accordion using custom accordion tag.
/// </summary>
[HtmlTargetElement("accordion")]
public class AccordionCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to flush the accordion (remove borders/rounded corners).
    /// </summary>
    [HtmlAttributeName("flush")]
    public bool Flush { get; set; }

    /// <summary>
    /// Gets or sets whether to always keep one item open.
    /// </summary>
    [HtmlAttributeName("always-open")]
    public bool AlwaysOpen { get; set; }

    /// <summary>
    /// Gets or sets the accordion ID.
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

        // Add base accordion class
        var classes = new List<string> { "accordion" };

        if (Flush)
        {
            classes.Add("accordion-flush");
        }

        output.Attributes.SetAttribute("class", string.Join(" ", classes));

        // Ensure id exists
        if (string.IsNullOrEmpty(Id))
        {
            Id = Helpers.BootstrapHelper.GenerateId();
        }
        output.Attributes.SetAttribute("id", Id);
    }
}
