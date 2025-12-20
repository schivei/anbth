using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap list groups. Activates on presence of 'bs-list-group' attribute.
/// </summary>
[HtmlTargetElement("ul", Attributes = "bs-list-group")]
[HtmlTargetElement("ol", Attributes = "bs-list-group")]
[HtmlTargetElement("div", Attributes = "bs-list-group")]
[HtmlTargetElement("li", Attributes = "bs-list-group-item")]
[HtmlTargetElement("button", Attributes = "bs-list-group-item")]
[HtmlTargetElement("a", Attributes = "bs-list-group-item")]
public class ListGroupTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether the list group is flush (no borders).
    /// </summary>
    [HtmlAttributeName("bs-flush")]
    public bool Flush { get; set; }

    /// <summary>
    /// Gets or sets whether the list group is horizontal.
    /// </summary>
    [HtmlAttributeName("bs-horizontal")]
    public string? Horizontal { get; set; }

    /// <summary>
    /// Gets or sets whether the list group is numbered.
    /// </summary>
    [HtmlAttributeName("bs-numbered")]
    public bool Numbered { get; set; }

    /// <summary>
    /// Gets or sets the item variant.
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets whether the item is active.
    /// </summary>
    [HtmlAttributeName("bs-active")]
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets whether the item is disabled.
    /// </summary>
    [HtmlAttributeName("bs-disabled")]
    public bool Disabled { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var isItem = output.Attributes.ContainsName("bs-list-group-item");
        output.Attributes.RemoveAll("bs-list-group");
        output.Attributes.RemoveAll("bs-list-group-item");

        var classes = new List<string>();

        if (isItem)
        {
            // List group item
            classes.Add("list-group-item");

            // Add variant
            if (Variant != Enums.BootstrapVariant.None)
            {
                var variantClass = Helpers.BootstrapHelper.VariantToClass(
                    Variant,
                    "list-group-item"
                );
                if (!string.IsNullOrEmpty(variantClass))
                {
                    classes.Add(variantClass);
                }
            }

            // Add active/disabled
            if (Active)
            {
                classes.Add("active");
            }

            if (Disabled)
            {
                classes.Add("disabled");
            }

            // For action items (button/a)
            if (output.TagName == "button" || output.TagName == "a")
            {
                classes.Add("list-group-item-action");
            }
        }
        else
        {
            // List group container
            classes.Add("list-group");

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
    }
}
