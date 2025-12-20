using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap containers.
/// Supports: &lt;container&gt;, &lt;container-fluid&gt;, &lt;container-sm&gt;, &lt;container-md&gt;,
/// &lt;container-lg&gt;, &lt;container-xl&gt;, &lt;container-xxl&gt;.
/// </summary>
[HtmlTargetElement("container")]
[HtmlTargetElement("container-fluid")]
[HtmlTargetElement("container-sm")]
[HtmlTargetElement("container-md")]
[HtmlTargetElement("container-lg")]
[HtmlTargetElement("container-xl")]
[HtmlTargetElement("container-xxl")]
public class ContainerCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the id attribute.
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
        var tagName = output.TagName;
        output.TagName = "div";

        // Add container class based on tag name
        var classes = new List<string>();

        if (tagName == "container")
        {
            classes.Add("container");
        }
        else if (tagName == "container-fluid")
        {
            classes.Add("container-fluid");
        }
        else if (
            tagName == "container-sm"
            || tagName == "container-md"
            || tagName == "container-lg"
            || tagName == "container-xl"
            || tagName == "container-xxl"
        )
        {
            classes.Add(tagName);
        }

        // Set id if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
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
