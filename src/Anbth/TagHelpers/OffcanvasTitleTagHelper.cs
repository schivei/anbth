using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap offcanvas title using custom offcanvas-title tag.
/// </summary>
[HtmlTargetElement("offcanvas-title")]
public class OffcanvasTitleTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "h5";
        
        var classes = new List<string> { "offcanvas-title" };
        
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }
        
        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
