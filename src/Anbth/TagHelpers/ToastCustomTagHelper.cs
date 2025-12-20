using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap toast using custom toast tag.
/// </summary>
[HtmlTargetElement("toast")]
public class ToastCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the toast auto-hides.
    /// </summary>
    [HtmlAttributeName("autohide")]
    public bool AutoHide { get; set; } = true;

    /// <summary>
    /// Gets or sets the delay in milliseconds before auto-hiding.
    /// </summary>
    [HtmlAttributeName("delay")]
    public int Delay { get; set; } = 5000;

    /// <summary>
    /// Gets or sets the animation flag.
    /// </summary>
    [HtmlAttributeName("animation")]
    public bool Animation { get; set; } = true;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";

        // Add base toast class
        var classes = new List<string> { "toast" };

        output.Attributes.SetAttribute("class", string.Join(" ", classes));

        // Add required attributes
        output.Attributes.SetAttribute("role", "alert");
        output.Attributes.SetAttribute("aria-live", "assertive");
        output.Attributes.SetAttribute("aria-atomic", "true");

        // Add data attributes
        if (!AutoHide)
        {
            output.Attributes.SetAttribute("data-bs-autohide", "false");
        }

        if (Delay != 5000)
        {
            output.Attributes.SetAttribute("data-bs-delay", Delay.ToString());
        }

        if (!Animation)
        {
            output.Attributes.SetAttribute("data-bs-animation", "false");
        }
    }
}
