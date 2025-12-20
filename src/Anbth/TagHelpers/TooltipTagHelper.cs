using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap tooltips. Activates on presence of 'bs-tooltip' attribute.
/// </summary>
[HtmlTargetElement("*", Attributes = "bs-tooltip")]
public class TooltipTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the tooltip content/title.
    /// </summary>
    [HtmlAttributeName("bs-tooltip")]
    public string? TooltipContent { get; set; }

    /// <summary>
    /// Gets or sets the tooltip placement.
    /// </summary>
    [HtmlAttributeName("bs-tooltip-placement")]
    public Enums.Placement Placement { get; set; } = Enums.Placement.Top;

    /// <summary>
    /// Gets or sets the trigger event.
    /// </summary>
    [HtmlAttributeName("bs-tooltip-trigger")]
    public string Trigger { get; set; } = "hover focus";

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-tooltip");

        if (!string.IsNullOrEmpty(TooltipContent))
        {
            output.Attributes.SetAttribute("data-bs-toggle", "tooltip");
            output.Attributes.SetAttribute(
                "data-bs-placement",
                Helpers.BootstrapHelper.PlacementToValue(Placement)
            );
            output.Attributes.SetAttribute("data-bs-title", TooltipContent);

            if (Trigger != "hover focus")
            {
                output.Attributes.SetAttribute("data-bs-trigger", Trigger);
            }
        }
    }
}
