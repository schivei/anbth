using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap containers using &lt;container&gt; tag.
/// Renders as a div with container classes.
/// </summary>
[HtmlTargetElement("container")]
public class ContainerCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the container is fluid (full width).
    /// </summary>
    [HtmlAttributeName("fluid")]
    public bool Fluid { get; set; }

    /// <summary>
    /// Gets or sets the responsive breakpoint for fluid container (sm, md, lg, xl, xxl).
    /// </summary>
    [HtmlAttributeName("breakpoint")]
    public string? Breakpoint { get; set; }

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
        output.TagName = "div";

        // Add container class
        var classes = new List<string>();

        if (Fluid)
        {
            if (!string.IsNullOrEmpty(Breakpoint))
            {
                classes.Add($"container-{Breakpoint}");
            }
            else
            {
                classes.Add("container-fluid");
            }
        }
        else
        {
            classes.Add("container");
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
