using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap navs and tabs. Activates on presence of 'bs-nav' attribute on ul/nav elements.
/// </summary>
[HtmlTargetElement("ul", Attributes = "bs-nav")]
[HtmlTargetElement("nav", Attributes = "bs-nav")]
public class NavTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the nav style (tabs, pills, underline).
    /// </summary>
    [HtmlAttributeName("bs-style")]
    public string Style { get; set; } = "default";

    /// <summary>
    /// Gets or sets whether the nav is vertical.
    /// </summary>
    [HtmlAttributeName("bs-vertical")]
    public bool Vertical { get; set; }

    /// <summary>
    /// Gets or sets whether to fill available space.
    /// </summary>
    [HtmlAttributeName("bs-fill")]
    public bool Fill { get; set; }

    /// <summary>
    /// Gets or sets whether to justify items.
    /// </summary>
    [HtmlAttributeName("bs-justified")]
    public bool Justified { get; set; }

    /// <summary>
    /// Gets or sets the alignment.
    /// </summary>
    [HtmlAttributeName("bs-align")]
    public Enums.TextAlignment Alignment { get; set; } = Enums.TextAlignment.None;

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-nav");

        // Add base nav class
        var classes = new List<string> { "nav" };

        // Add style classes
        switch (Style.ToLower())
        {
            case "tabs":
                classes.Add("nav-tabs");
                break;
            case "pills":
                classes.Add("nav-pills");
                break;
            case "underline":
                classes.Add("nav-underline");
                break;
        }

        // Add vertical class
        if (Vertical)
        {
            classes.Add("flex-column");
        }

        // Add fill/justify
        if (Fill)
        {
            classes.Add("nav-fill");
        }

        if (Justified)
        {
            classes.Add("nav-justified");
        }

        // Add alignment
        if (Alignment != Enums.TextAlignment.None && !Vertical)
        {
            var alignClass = Alignment switch
            {
                Enums.TextAlignment.Center => "justify-content-center",
                Enums.TextAlignment.End => "justify-content-end",
                _ => null,
            };
            if (!string.IsNullOrEmpty(alignClass))
            {
                classes.Add(alignClass);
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
