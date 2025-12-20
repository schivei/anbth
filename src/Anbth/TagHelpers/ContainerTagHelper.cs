using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap containers. Activates on presence of 'bs-container' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-container")]
public class ContainerTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the container is fluid (full width).
    /// </summary>
    [HtmlAttributeName("bs-fluid")]
    public bool Fluid { get; set; }

    /// <summary>
    /// Gets or sets the responsive breakpoint for fluid container.
    /// </summary>
    [HtmlAttributeName("bs-breakpoint")]
    public string? Breakpoint { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-container");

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
