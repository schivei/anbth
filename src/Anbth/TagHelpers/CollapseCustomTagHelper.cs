using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap collapse using the &lt;collapse&gt; tag.
/// </summary>
[HtmlTargetElement("collapse")]
public class CollapseCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to show by default.
    /// </summary>
    [HtmlAttributeName("show")]
    public bool Show { get; set; }

    /// <summary>
    /// Gets or sets the parent accordion ID for accordion behavior.
    /// </summary>
    [HtmlAttributeName("parent")]
    public string? Parent { get; set; }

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

        // Add collapse classes
        var classes = new List<string> { "collapse" };

        if (Show)
        {
            classes.Add("show");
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

        // Add parent for accordion
        if (!string.IsNullOrEmpty(Parent))
        {
            output.Attributes.SetAttribute("data-bs-parent", Parent);
        }

        // Ensure id exists
        var id = Id ?? Helpers.BootstrapHelper.GenerateId();
        output.Attributes.SetAttribute("id", id);
    }
}
