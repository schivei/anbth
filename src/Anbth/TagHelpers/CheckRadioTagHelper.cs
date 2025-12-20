using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap checkboxes and radios. Activates on presence of 'bs-check' attribute.
/// </summary>
[HtmlTargetElement("input", Attributes = "bs-check", TagStructure = TagStructure.WithoutEndTag)]
[HtmlTargetElement("div", Attributes = "bs-check")]
public class CheckRadioTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether this is a switch variant.
    /// </summary>
    [HtmlAttributeName("bs-switch")]
    public bool Switch { get; set; }

    /// <summary>
    /// Gets or sets whether it's inline.
    /// </summary>
    [HtmlAttributeName("bs-inline")]
    public bool Inline { get; set; }

    /// <summary>
    /// Gets or sets whether it's disabled.
    /// </summary>
    [HtmlAttributeName("bs-disabled")]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets validation state.
    /// </summary>
    [HtmlAttributeName("bs-valid")]
    public bool? Valid { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-check");

        var classes = new List<string>();

        if (output.TagName == "input")
        {
            // Input element
            classes.Add("form-check-input");

            // Add validation
            if (Valid.HasValue)
            {
                classes.Add(Valid.Value ? "is-valid" : "is-invalid");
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

            // Add disabled
            if (Disabled)
            {
                output.Attributes.SetAttribute("disabled", "disabled");
            }
        }
        else if (output.TagName == "div")
        {
            // Container element
            classes.Add("form-check");

            if (Switch)
            {
                classes.Add("form-switch");
            }

            if (Inline)
            {
                classes.Add("form-check-inline");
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
}
