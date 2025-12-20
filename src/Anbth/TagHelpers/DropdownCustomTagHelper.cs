using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap dropdowns using the &lt;dropdown&gt; tag.
/// </summary>
[HtmlTargetElement("dropdown")]
public class DropdownCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the dropdown direction.
    /// </summary>
    [HtmlAttributeName("direction")]
    public Enums.DropdownDirection Direction { get; set; } = Enums.DropdownDirection.Down;

    /// <summary>
    /// Gets or sets whether to auto close on click.
    /// </summary>
    [HtmlAttributeName("auto-close")]
    public string AutoClose { get; set; } = "true";

    /// <summary>
    /// Gets or sets the element ID.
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
        output.TagMode = TagMode.StartTagAndEndTag;

        // Add dropdown classes
        var classes = new List<string>();

        switch (Direction)
        {
            case Enums.DropdownDirection.Up:
                classes.Add("dropup");
                break;
            case Enums.DropdownDirection.End:
                classes.Add("dropend");
                break;
            case Enums.DropdownDirection.Start:
                classes.Add("dropstart");
                break;
            case Enums.DropdownDirection.Down:
            default:
                classes.Add("dropdown");
                break;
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

        // Add data attribute for auto close
        if (AutoClose != "true")
        {
            output.Attributes.SetAttribute("data-bs-auto-close", AutoClose);
        }

        // Set ID if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }
    }
}
