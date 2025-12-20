using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap carousel item using custom carousel-item tag.
/// </summary>
[HtmlTargetElement("carousel-item")]
public class CarouselItemTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether this is the active item.
    /// </summary>
    [HtmlAttributeName("active")]
    public bool Active { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        
        var classes = new List<string> { "carousel-item" };
        
        if (Active)
        {
            classes.Add("active");
        }
        
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }
        
        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
