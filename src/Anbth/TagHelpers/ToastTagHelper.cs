using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap toasts. Activates on presence of 'bs-toast' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-toast")]
public class ToastTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the toast auto-hides.
    /// </summary>
    [HtmlAttributeName("bs-autohide")]
    public bool AutoHide { get; set; } = true;

    /// <summary>
    /// Gets or sets the delay in milliseconds before auto-hiding.
    /// </summary>
    [HtmlAttributeName("bs-delay")]
    public int Delay { get; set; } = 5000;

    /// <summary>
    /// Gets or sets the animation flag.
    /// </summary>
    [HtmlAttributeName("bs-animation")]
    public bool Animation { get; set; } = true;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-toast");

        // Add base toast class
        var classes = new List<string> { "toast" };

        // Merge with existing classes
        var existingClass = output
            .Attributes.FirstOrDefault(a => a.Name == "class")
            ?.Value?.ToString();
        if (!string.IsNullOrEmpty(existingClass))
        {
            classes.Insert(0, existingClass);
        }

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
