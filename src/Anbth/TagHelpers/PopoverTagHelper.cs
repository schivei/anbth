using System.Threading.Tasks;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap popovers. Activates on presence of 'bs-popover' attribute.
/// Automatically initializes popovers with JavaScript unless 'bs-popover-no-init' is present.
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
    /// Gets or sets whether to skip automatic initialization. Default is false (auto-init enabled).
    /// </summary>
    [HtmlAttributeName("bs-popover-no-init")]
    public bool NoInit { get; set; }

    /// <summary>
    /// Processes the tag helper asynchronously.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-popover");
        output.Attributes.RemoveAll("bs-popover-no-init");

        if (!string.IsNullOrEmpty(PopoverContent))
        {
            // Ensure element has an ID for initialization
            var elementId = output.Attributes["id"]?.Value?.ToString();
            if (string.IsNullOrEmpty(elementId))
            {
                elementId = $"anbth-{Guid.NewGuid():N}";
                output.Attributes.SetAttribute("id", elementId);
            }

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

            // Inject initialization script after the element unless no-init is specified
            if (!NoInit)
            {
                output.PostElement.AppendHtml(
                    $"<script>new bootstrap.Popover(document.getElementById('{elementId}'));</script>"
                );
            }
        }

        await Task.CompletedTask;
    }
}
