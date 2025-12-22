using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap form controls. Activates on presence of 'bs-form-control' attribute.
/// </summary>
[HtmlTargetElement("input", Attributes = "bs-form-control")]
[HtmlTargetElement("textarea", Attributes = "bs-form-control")]
public class FormControlTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the form control size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets whether the control is plain text.
    /// </summary>
    [HtmlAttributeName("bs-plaintext")]
    public bool PlainText { get; set; }

    /// <summary>
    /// Gets or sets whether the control is readonly.
    /// </summary>
    [HtmlAttributeName("bs-readonly")]
    public bool ReadOnly { get; set; }

    /// <summary>
    /// Gets or sets whether the control is disabled.
    /// </summary>
    [HtmlAttributeName("bs-disabled")]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets validation state (valid/invalid).
    /// </summary>
    [HtmlAttributeName("bs-valid")]
    public bool? Valid { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-form-control");

        // Add base form control class
        var classes = new List<string> { PlainText ? "form-control-plaintext" : "form-control" };

        // Add size class
        if (!PlainText)
        {
            var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
            if (!string.IsNullOrEmpty(sizeClass))
            {
                classes.Add($"form-control-{sizeClass}");
            }
        }

        // Add validation class
        if (Valid.HasValue)
        {
            classes.Add(Valid.Value ? "is-valid" : "is-invalid");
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

        // Handle readonly state
        if (ReadOnly)
        {
            output.Attributes.SetAttribute("readonly", "readonly");
        }

        // Handle disabled state
        if (Disabled)
        {
            output.Attributes.SetAttribute("disabled", "disabled");
        }
    }
}
