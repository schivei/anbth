using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap range inputs. Activates on presence of 'bs-range' attribute.
/// </summary>
[HtmlTargetElement("input", Attributes = "bs-range", TagStructure = TagStructure.WithoutEndTag)]
public class RangeTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the control is disabled.
    /// </summary>
    [HtmlAttributeName("bs-disabled")]
    public bool Disabled { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-range");

        // Add form-range class
        var classes = new List<string> { "form-range" };

        // Merge with existing classes
        var existingClass = output
            .Attributes.FirstOrDefault(a => a.Name == "class")
            ?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }

        output.Attributes.SetAttribute("class", string.Join(" ", classes));

        // Set type to range
        output.Attributes.SetAttribute("type", "range");

        // Add disabled
        if (Disabled)
        {
            output.Attributes.SetAttribute("disabled", "disabled");
        }
    }
}
