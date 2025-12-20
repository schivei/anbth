using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap offcanvas. Activates on presence of 'bs-offcanvas' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-offcanvas")]
public class OffcanvasTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the offcanvas placement.
    /// </summary>
    [HtmlAttributeName("bs-placement")]
    public string Placement { get; set; } = "start";

    /// <summary>
    /// Gets or sets whether to allow body scroll.
    /// </summary>
    [HtmlAttributeName("bs-scroll")]
    public bool AllowScroll { get; set; }

    /// <summary>
    /// Gets or sets whether to show backdrop.
    /// </summary>
    [HtmlAttributeName("bs-backdrop")]
    public bool Backdrop { get; set; } = true;

    /// <summary>
    /// Gets or sets whether backdrop is static.
    /// </summary>
    [HtmlAttributeName("bs-backdrop-static")]
    public bool BackdropStatic { get; set; }

    /// <summary>
    /// Gets or sets whether keyboard (ESC) closes offcanvas.
    /// </summary>
    [HtmlAttributeName("bs-keyboard")]
    public bool Keyboard { get; set; } = true;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-offcanvas");

        // Add base offcanvas class
        var classes = new List<string> { "offcanvas" };

        // Add placement class
        classes.Add($"offcanvas-{Placement.ToLower()}");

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
        output.Attributes.SetAttribute("tabindex", "-1");

        // Add aria-labelledby if not present
        if (!output.Attributes.ContainsName("aria-labelledby"))
        {
            var id = output.Attributes.FirstOrDefault(a => a.Name == "id")?.Value?.ToString();
            if (string.IsNullOrEmpty(id))
            {
                id = Helpers.BootstrapHelper.GenerateId();
                output.Attributes.SetAttribute("id", id);
            }
            output.Attributes.SetAttribute("aria-labelledby", $"{id}Label");
        }

        // Add data attributes for options
        if (AllowScroll)
        {
            output.Attributes.SetAttribute("data-bs-scroll", "true");
        }

        if (BackdropStatic)
        {
            output.Attributes.SetAttribute("data-bs-backdrop", "static");
        }
        else if (!Backdrop)
        {
            output.Attributes.SetAttribute("data-bs-backdrop", "false");
        }

        if (!Keyboard)
        {
            output.Attributes.SetAttribute("data-bs-keyboard", "false");
        }
    }
}
