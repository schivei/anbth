using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap modals. Activates on presence of 'bs-modal' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-modal")]
public class ModalTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the modal size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets whether the modal is centered vertically.
    /// </summary>
    [HtmlAttributeName("bs-centered")]
    public bool Centered { get; set; }

    /// <summary>
    /// Gets or sets whether the modal is scrollable.
    /// </summary>
    [HtmlAttributeName("bs-scrollable")]
    public bool Scrollable { get; set; }

    /// <summary>
    /// Gets or sets whether the modal is fullscreen.
    /// </summary>
    [HtmlAttributeName("bs-fullscreen")]
    public bool Fullscreen { get; set; }

    /// <summary>
    /// Gets or sets whether to include backdrop.
    /// </summary>
    [HtmlAttributeName("bs-backdrop")]
    public bool Backdrop { get; set; } = true;

    /// <summary>
    /// Gets or sets whether backdrop is static (no close on click).
    /// </summary>
    [HtmlAttributeName("bs-backdrop-static")]
    public bool BackdropStatic { get; set; }

    /// <summary>
    /// Gets or sets whether keyboard (ESC) closes modal.
    /// </summary>
    [HtmlAttributeName("bs-keyboard")]
    public bool Keyboard { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to fade the modal.
    /// </summary>
    [HtmlAttributeName("bs-fade")]
    public bool Fade { get; set; } = true;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-modal");

        // Add base modal class
        var classes = new List<string> { "modal" };

        if (Fade)
        {
            classes.Add("fade");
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

        // Add aria-hidden
        if (!output.Attributes.ContainsName("aria-hidden"))
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }

        // Add data attributes for options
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

        // Build modal dialog classes
        var dialogClasses = new List<string> { "modal-dialog" };

        // Add size class
        var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
        if (!string.IsNullOrEmpty(sizeClass))
        {
            dialogClasses.Add($"modal-{sizeClass}");
        }

        if (Centered)
        {
            dialogClasses.Add("modal-dialog-centered");
        }

        if (Scrollable)
        {
            dialogClasses.Add("modal-dialog-scrollable");
        }

        if (Fullscreen)
        {
            dialogClasses.Add("modal-fullscreen");
        }

        // Wrap content with modal-dialog and modal-content
        output.PreContent.SetHtmlContent(
            $"<div class=\"{string.Join(" ", dialogClasses)}\"><div class=\"modal-content\">"
        );
        output.PostContent.SetHtmlContent("</div></div>");
    }
}
