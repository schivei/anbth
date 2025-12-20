using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap offcanvas header using custom offcanvas-header tag.
/// </summary>
[HtmlTargetElement("offcanvas-header")]
public class OffcanvasHeaderTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        
        var classes = new List<string> { "offcanvas-header" };
        
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }
        
        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
