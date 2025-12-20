using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap modal header using custom modal-header tag.
/// </summary>
[HtmlTargetElement("modal-header")]
public class ModalHeaderTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        
        var classes = new List<string> { "modal-header" };
        
        // Merge with existing classes
        var existingClass = output.Attributes.FirstOrDefault(a => a.Name == "class")?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }
        
        output.Attributes.SetAttribute("class", string.Join(" ", classes));
    }
}
