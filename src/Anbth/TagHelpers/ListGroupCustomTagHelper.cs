using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Custom tag helper for Bootstrap list groups using the &lt;list-group&gt; tag.
/// </summary>
[HtmlTargetElement("list-group")]
public class ListGroupCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the list group is flush (no borders).
    /// </summary>
    [HtmlAttributeName("flush")]
    public bool Flush { get; set; }

    /// <summary>
    /// Gets or sets whether the list group is horizontal.
    /// </summary>
    [HtmlAttributeName("horizontal")]
    public string? Horizontal { get; set; }

    /// <summary>
    /// Gets or sets whether the list group is numbered.
    /// </summary>
    [HtmlAttributeName("numbered")]
    public bool Numbered { get; set; }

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
        // Determine tag name based on numbered
        output.TagName = Numbered ? "ol" : "ul";
        output.TagMode = TagMode.StartTagAndEndTag;

        // List group container
        var classes = new List<string> { "list-group" };

        if (Flush)
        {
            classes.Add("list-group-flush");
        }

        if (!string.IsNullOrEmpty(Horizontal))
        {
            if (Horizontal == "true")
            {
                classes.Add("list-group-horizontal");
            }
            else
            {
                classes.Add($"list-group-horizontal-{Horizontal}");
            }
        }

        if (Numbered)
        {
            classes.Add("list-group-numbered");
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

        // Set ID if provided
        if (!string.IsNullOrEmpty(Id))
        {
            output.Attributes.SetAttribute("id", Id);
        }
    }
}
