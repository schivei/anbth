using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap button groups using the &lt;button-group&gt; tag.
/// </summary>
[HtmlTargetElement("button-group")]
public class ButtonGroupCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the button group size.
    /// </summary>
    [HtmlAttributeName("size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

    /// <summary>
    /// Gets or sets whether the button group is vertical.
    /// </summary>
    [HtmlAttributeName("vertical")]
    public bool Vertical { get; set; }

    /// <summary>
    /// Gets or sets whether this is a toolbar.
    /// </summary>
    [HtmlAttributeName("toolbar")]
    public bool Toolbar { get; set; }

    /// <summary>
    /// Gets or sets the element ID.
    /// </summary>
    [HtmlAttributeName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;

        // Add base button group class
        var classes = new List<string>();

        if (Toolbar)
        {
            classes.Add("btn-toolbar");
        }
        else if (Vertical)
        {
            classes.Add("btn-group-vertical");
        }
        else
        {
            classes.Add("btn-group");
        }

        // Add size class
        if (!Toolbar)
        {
            var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
            if (!string.IsNullOrEmpty(sizeClass))
            {
                classes.Add($"btn-group-{sizeClass}");
            }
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

        // Add role
        output.Attributes.SetAttribute("role", "group");

        // Add aria-label if not present
        if (!output.Attributes.ContainsName("aria-label"))
        {
            output.Attributes.SetAttribute("aria-label", "Button group");
        }

        // Set ID if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }
    }
}
