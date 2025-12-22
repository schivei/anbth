using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap input groups. Activates on presence of 'bs-input-group' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-input-group")]
public class InputGroupTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the input group size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-input-group");

        // Add base input-group class
        var classes = new List<string> { "input-group" };

        // Add size class
        var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
        if (!string.IsNullOrEmpty(sizeClass))
        {
            classes.Add($"input-group-{sizeClass}");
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
