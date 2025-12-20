using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap containers.
/// Supports: bs-container, bs-container-fluid, bs-container-sm, bs-container-md,
/// bs-container-lg, bs-container-xl, bs-container-xxl on any element.
/// </summary>
[HtmlTargetElement("*", Attributes = "bs-container")]
[HtmlTargetElement("*", Attributes = "bs-container-fluid")]
[HtmlTargetElement("*", Attributes = "bs-container-sm")]
[HtmlTargetElement("*", Attributes = "bs-container-md")]
[HtmlTargetElement("*", Attributes = "bs-container-lg")]
[HtmlTargetElement("*", Attributes = "bs-container-xl")]
[HtmlTargetElement("*", Attributes = "bs-container-xxl")]
public class ContainerTagHelper : TagHelper
{
    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Determine which attribute is present and add appropriate class
        var classes = new List<string>();

        if (output.Attributes.ContainsName("bs-container"))
        {
            output.Attributes.RemoveAll("bs-container");
            classes.Add("container");
        }
        else if (output.Attributes.ContainsName("bs-container-fluid"))
        {
            output.Attributes.RemoveAll("bs-container-fluid");
            classes.Add("container-fluid");
        }
        else if (output.Attributes.ContainsName("bs-container-sm"))
        {
            output.Attributes.RemoveAll("bs-container-sm");
            classes.Add("container-sm");
        }
        else if (output.Attributes.ContainsName("bs-container-md"))
        {
            output.Attributes.RemoveAll("bs-container-md");
            classes.Add("container-md");
        }
        else if (output.Attributes.ContainsName("bs-container-lg"))
        {
            output.Attributes.RemoveAll("bs-container-lg");
            classes.Add("container-lg");
        }
        else if (output.Attributes.ContainsName("bs-container-xl"))
        {
            output.Attributes.RemoveAll("bs-container-xl");
            classes.Add("container-xl");
        }
        else if (output.Attributes.ContainsName("bs-container-xxl"))
        {
            output.Attributes.RemoveAll("bs-container-xxl");
            classes.Add("container-xxl");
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
