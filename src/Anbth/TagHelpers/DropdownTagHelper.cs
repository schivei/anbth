using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap dropdowns. Activates on presence of 'bs-dropdown' attribute.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-dropdown")]
[HtmlTargetElement("button", Attributes = "bs-dropdown-toggle")]
[HtmlTargetElement("a", Attributes = "bs-dropdown-toggle")]
public class DropdownTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the dropdown direction.
    /// </summary>
    [HtmlAttributeName("bs-direction")]
    public Enums.DropdownDirection Direction { get; set; } = Enums.DropdownDirection.Down;

    /// <summary>
    /// Gets or sets whether to auto close on click.
    /// </summary>
    [HtmlAttributeName("bs-auto-close")]
    public string AutoClose { get; set; } = "true";

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (output.Attributes.ContainsName("bs-dropdown"))
        {
            output.Attributes.RemoveAll("bs-dropdown");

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
        }
        else if (output.Attributes.ContainsName("bs-dropdown-toggle"))
        {
            output.Attributes.RemoveAll("bs-dropdown-toggle");

            // Add dropdown toggle classes
            var classes = new List<string> { "dropdown-toggle" };

            // Merge with existing classes
            var existingClass = output
                .Attributes.FirstOrDefault(a => a.Name == "class")
                ?.Value?.ToString();
            if (!string.IsNullOrEmpty(existingClass))
            {
                classes.Insert(0, existingClass);
            }

            output.Attributes.SetAttribute("class", string.Join(" ", classes));
            output.Attributes.SetAttribute("data-bs-toggle", "dropdown");
            output.Attributes.SetAttribute("aria-expanded", "false");

            // Ensure id exists for aria-labelledby
            if (!output.Attributes.ContainsName("id"))
            {
                output.Attributes.SetAttribute("id", Helpers.BootstrapHelper.GenerateId());
            }
        }
    }
}
