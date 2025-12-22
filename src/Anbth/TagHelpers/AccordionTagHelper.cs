using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap accordion. Activates on presence of 'bs-accordion' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-accordion")]
public class AccordionTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to flush the accordion (remove borders/rounded corners).
    /// </summary>
    [HtmlAttributeName("bs-flush")]
    public bool Flush { get; set; }

    /// <summary>
    /// Gets or sets whether to always keep one item open.
    /// </summary>
    [HtmlAttributeName("bs-always-open")]
    public bool AlwaysOpen { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-accordion");

        // Add base accordion class
        var classes = new List<string> { "accordion" };

        if (Flush)
        {
            classes.Add("accordion-flush");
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

        // Ensure id exists
        if (!output.Attributes.ContainsName("id"))
        {
            output.Attributes.SetAttribute("id", Helpers.BootstrapHelper.GenerateId());
        }
    }
}
