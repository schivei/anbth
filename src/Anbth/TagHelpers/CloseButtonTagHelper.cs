using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap close button. Activates on presence of 'bs-close' attribute on button elements.
/// </summary>
[HtmlTargetElement("button", Attributes = "bs-close")]
public class CloseButtonTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to use white variant.
    /// </summary>
    [HtmlAttributeName("bs-white")]
    public bool White { get; set; }

    /// <summary>
    /// Gets or sets the data-bs-dismiss target.
    /// </summary>
    [HtmlAttributeName("bs-dismiss")]
    public string? Dismiss { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-close");

        // Add base close button class
        var classes = new List<string> { "btn-close" };

        if (White)
        {
            classes.Add("btn-close-white");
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

        // Set type to button if not set
        if (!output.Attributes.ContainsName("type"))
        {
            output.Attributes.SetAttribute("type", "button");
        }

        // Add aria-label if not present
        if (!output.Attributes.ContainsName("aria-label"))
        {
            output.Attributes.SetAttribute("aria-label", "Close");
        }

        // Add dismiss target if specified
        if (!string.IsNullOrEmpty(Dismiss))
        {
            output.Attributes.SetAttribute("data-bs-dismiss", Dismiss);
        }
    }
}
