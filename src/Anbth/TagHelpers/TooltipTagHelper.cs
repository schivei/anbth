using System.Threading.Tasks;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap tooltips. Activates on presence of 'bs-tooltip' attribute.
/// Automatically initializes tooltips with JavaScript unless 'bs-tooltip-no-init' is present.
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
    /// Gets or sets whether to skip automatic initialization. Default is false (auto-init enabled).
    /// </summary>
    [HtmlAttributeName("bs-tooltip-no-init")]
    public bool NoInit { get; set; }

    /// <summary>
    /// Processes the tag helper asynchronously.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-tooltip");
        output.Attributes.RemoveAll("bs-tooltip-no-init");

        if (!string.IsNullOrEmpty(TooltipContent))
        {
            // Ensure element has an ID for initialization
            var elementId = output.Attributes["id"]?.Value?.ToString();
            if (string.IsNullOrEmpty(elementId))
            {
                elementId = $"anbth-{Guid.NewGuid():N}";
                output.Attributes.SetAttribute("id", elementId);
            }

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

            // Inject initialization script after the element unless no-init is specified
            if (!NoInit)
            {
                output.PostElement.AppendHtml(
                    $"<script>new bootstrap.Tooltip(document.getElementById('{elementId}'));</script>"
                );
            }
        }

        await Task.CompletedTask;
    }
}
