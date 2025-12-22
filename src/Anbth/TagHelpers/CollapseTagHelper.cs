using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap collapse. Activates on presence of 'bs-collapse' attribute.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-collapse")]
public class CollapseTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to show by default.
    /// </summary>
    [HtmlAttributeName("bs-show")]
    public bool Show { get; set; }

    /// <summary>
    /// Gets or sets the parent accordion ID for accordion behavior.
    /// </summary>
    [HtmlAttributeName("bs-parent")]
    public string? Parent { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-collapse");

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
        if (!output.Attributes.ContainsName("id"))
        {
            output.Attributes.SetAttribute("id", Helpers.BootstrapHelper.GenerateId());
        }
    }
}
