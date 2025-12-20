using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap toast body using custom toast-body tag.
/// </summary>
[HtmlTargetElement("toast-body")]
public class ToastBodyTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        
        var classes = new List<string> { "toast-body" };
        
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }
        
        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
