using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap breadcrumbs. Activates on presence of 'bs-breadcrumb' attribute on nav/ol elements.
/// </summary>
[HtmlTargetElement("nav", Attributes = "bs-breadcrumb")]
[HtmlTargetElement("ol", Attributes = "bs-breadcrumb")]
public class BreadcrumbTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the divider character.
    /// </summary>
    [HtmlAttributeName("bs-divider")]
    public string? Divider { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-breadcrumb");

        var classes = new List<string>();

        if (output.TagName == "nav")
        {
            // For nav element, set aria-label
            if (!output.Attributes.ContainsName("aria-label"))
            {
                output.Attributes.SetAttribute("aria-label", "breadcrumb");
            }
        }
        else if (output.TagName == "ol")
        {
            // For ol element, add breadcrumb class
            classes.Add("breadcrumb");

            // Merge with existing classes
            var existingClass = output
                .Attributes.FirstOrDefault(a => a.Name == "class")
                ?.Value?.ToString();
            if (!string.IsNullOrEmpty(existingClass))
            {
                classes.Insert(0, existingClass);
            }

            output.Attributes.SetAttribute("class", string.Join(" ", classes));

            // Add custom divider if specified
            if (!string.IsNullOrEmpty(Divider))
            {
                output.Attributes.SetAttribute("style", $"--bs-breadcrumb-divider: '{Divider}';");
            }
        }
    }
}
