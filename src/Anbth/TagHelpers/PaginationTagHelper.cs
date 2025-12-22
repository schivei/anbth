using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap pagination. Activates on presence of 'bs-pagination' attribute on nav/ul elements.
/// </summary>
[HtmlTargetElement("nav", Attributes = "bs-pagination")]
[HtmlTargetElement("ul", Attributes = "bs-pagination")]
public class PaginationTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the pagination size.
    /// </summary>
    [HtmlAttributeName("bs-size")]
    public Enums.BootstrapSize Size { get; set; } = Enums.BootstrapSize.Default;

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
        output.Attributes.RemoveAll("bs-pagination");

        if (output.TagName == "nav")
        {
            // For nav element, set aria-label
            if (!output.Attributes.ContainsName("aria-label"))
            {
                output.Attributes.SetAttribute("aria-label", "Page navigation");
            }
        }
        else if (output.TagName == "ul")
        {
            // For ul element, add pagination class
            var classes = new List<string> { "pagination" };

            // Add size class
            var sizeClass = Helpers.BootstrapHelper.SizeToClass(Size);
            if (!string.IsNullOrEmpty(sizeClass))
            {
                classes.Add($"pagination-{sizeClass}");
            }

            // Add alignment
            if (Alignment != Enums.TextAlignment.None)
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
}
