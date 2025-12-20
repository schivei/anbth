using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap popovers. Activates on presence of 'bs-popover' attribute.
/// </summary>
[HtmlTargetElement("*", Attributes = "bs-popover")]
public class PopoverTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the popover title.
    /// </summary>
    [HtmlAttributeName("bs-popover-title")]
    public string? PopoverTitle { get; set; }

    /// <summary>
    /// Gets or sets the popover content.
    /// </summary>
    [HtmlAttributeName("bs-popover")]
    public string? PopoverContent { get; set; }

    /// <summary>
    /// Gets or sets the popover placement.
    /// </summary>
    [HtmlAttributeName("bs-popover-placement")]
    public Enums.Placement Placement { get; set; } = Enums.Placement.Right;

    /// <summary>
    /// Gets or sets the trigger event.
    /// </summary>
    [HtmlAttributeName("bs-popover-trigger")]
    public string Trigger { get; set; } = "click";

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-popover");

        if (!string.IsNullOrEmpty(PopoverContent))
        {
            output.Attributes.SetAttribute("data-bs-toggle", "popover");
            output.Attributes.SetAttribute(
                "data-bs-placement",
                Helpers.BootstrapHelper.PlacementToValue(Placement)
            );
            output.Attributes.SetAttribute("data-bs-content", PopoverContent);

            if (!string.IsNullOrEmpty(PopoverTitle))
            {
                output.Attributes.SetAttribute("data-bs-title", PopoverTitle);
            }

            if (Trigger != "click")
            {
                output.Attributes.SetAttribute("data-bs-trigger", Trigger);
            }
        }
    }
}
