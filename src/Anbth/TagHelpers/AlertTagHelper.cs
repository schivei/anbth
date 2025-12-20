using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for rendering Bootstrap 5 alerts.
/// </summary>
[HtmlTargetElement("bs-alert")]
public class AlertTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the Bootstrap color variant (e.g., primary, secondary, success, danger, warning, info, light, dark).
    /// </summary>
    [HtmlAttributeName("variant")]
    public string Variant { get; set; } = "info";

    /// <summary>
    /// Gets or sets whether the alert is dismissible (shows a close button).
    /// </summary>
    [HtmlAttributeName("dismissible")]
    public bool Dismissible { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";

        // Build CSS classes
        var classes = new List<string>
        {
            "alert",
            $"alert-{Variant}"
        };

        if (Dismissible)
        {
            classes.Add("alert-dismissible");
            classes.Add("fade");
            classes.Add("show");
        }

        // Set role attribute
        output.Attributes.SetAttribute("role", "alert");

        // Set the class attribute
        var existingClasses = output.Attributes["class"]?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClasses))
        {
            classes.Insert(0, existingClasses);
        }
        output.Attributes.SetAttribute("class", string.Join(" ", classes));

        // Add close button if dismissible
        if (Dismissible)
        {
            output.PostContent.SetHtmlContent(
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Close\"></button>"
            );
        }
    }
}
