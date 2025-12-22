using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap utility classes. Activates on presence of utility attributes.
/// </summary>
[HtmlTargetElement("*", Attributes = "bs-m,bs-m-*")]
[HtmlTargetElement("*", Attributes = "bs-p,bs-p-*")]
[HtmlTargetElement("*", Attributes = "bs-display")]
[HtmlTargetElement("*", Attributes = "bs-flex")]
[HtmlTargetElement("*", Attributes = "bs-text")]
[HtmlTargetElement("*", Attributes = "bs-bg")]
[HtmlTargetElement("*", Attributes = "bs-border")]
[HtmlTargetElement("*", Attributes = "bs-rounded")]
[HtmlTargetElement("*", Attributes = "bs-shadow")]
public class UtilityTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the margin on all sides (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-m")]
    public string? Margin { get; set; }

    /// <summary>
    /// Gets or sets the top margin (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-mt")]
    public string? MarginTop { get; set; }

    /// <summary>
    /// Gets or sets the bottom margin (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-mb")]
    public string? MarginBottom { get; set; }

    /// <summary>
    /// Gets or sets the start (left in LTR) margin (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-ms")]
    public string? MarginStart { get; set; }

    /// <summary>
    /// Gets or sets the end (right in LTR) margin (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-me")]
    public string? MarginEnd { get; set; }

    /// <summary>
    /// Gets or sets the horizontal (left and right) margins (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-mx")]
    public string? MarginX { get; set; }

    /// <summary>
    /// Gets or sets the vertical (top and bottom) margins (0-5, auto).
    /// </summary>
    [HtmlAttributeName("bs-my")]
    public string? MarginY { get; set; }

    /// <summary>
    /// Gets or sets the padding on all sides (0-5).
    /// </summary>
    [HtmlAttributeName("bs-p")]
    public string? Padding { get; set; }

    /// <summary>
    /// Gets or sets the top padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-pt")]
    public string? PaddingTop { get; set; }

    /// <summary>
    /// Gets or sets the bottom padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-pb")]
    public string? PaddingBottom { get; set; }

    /// <summary>
    /// Gets or sets the start (left in LTR) padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-ps")]
    public string? PaddingStart { get; set; }

    /// <summary>
    /// Gets or sets the end (right in LTR) padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-pe")]
    public string? PaddingEnd { get; set; }

    /// <summary>
    /// Gets or sets the horizontal (left and right) padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-px")]
    public string? PaddingX { get; set; }

    /// <summary>
    /// Gets or sets the vertical (top and bottom) padding (0-5).
    /// </summary>
    [HtmlAttributeName("bs-py")]
    public string? PaddingY { get; set; }

    /// <summary>
    /// Gets or sets the display utility class value.
    /// </summary>
    [HtmlAttributeName("bs-display")]
    public string? Display { get; set; }

    /// <summary>
    /// Gets or sets the flexbox utility classes (space-separated values).
    /// </summary>
    [HtmlAttributeName("bs-flex")]
    public string? Flex { get; set; }

    /// <summary>
    /// Gets or sets the text utility classes (space-separated values).
    /// </summary>
    [HtmlAttributeName("bs-text")]
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the background utility class value.
    /// </summary>
    [HtmlAttributeName("bs-bg")]
    public string? Background { get; set; }

    /// <summary>
    /// Gets or sets the border utility class value.
    /// </summary>
    [HtmlAttributeName("bs-border")]
    public string? Border { get; set; }

    /// <summary>
    /// Gets or sets the rounded corners utility class value.
    /// </summary>
    [HtmlAttributeName("bs-rounded")]
    public string? Rounded { get; set; }

    /// <summary>
    /// Gets or sets the shadow utility class value.
    /// </summary>
    [HtmlAttributeName("bs-shadow")]
    public string? Shadow { get; set; }

    /// <summary>
    /// Processes the tag helper by applying Bootstrap utility classes.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var classes = new List<string>();

        // Add spacing classes
        AddSpacingClass(classes, "m", Margin);
        AddSpacingClass(classes, "mt", MarginTop);
        AddSpacingClass(classes, "mb", MarginBottom);
        AddSpacingClass(classes, "ms", MarginStart);
        AddSpacingClass(classes, "me", MarginEnd);
        AddSpacingClass(classes, "mx", MarginX);
        AddSpacingClass(classes, "my", MarginY);
        AddSpacingClass(classes, "p", Padding);
        AddSpacingClass(classes, "pt", PaddingTop);
        AddSpacingClass(classes, "pb", PaddingBottom);
        AddSpacingClass(classes, "ps", PaddingStart);
        AddSpacingClass(classes, "pe", PaddingEnd);
        AddSpacingClass(classes, "px", PaddingX);
        AddSpacingClass(classes, "py", PaddingY);

        // Add display classes
        if (!string.IsNullOrEmpty(Display))
        {
            classes.Add($"d-{Display}");
        }

        // Add flex classes
        if (!string.IsNullOrEmpty(Flex))
        {
            foreach (var flex in Flex.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                classes.Add($"flex-{flex}");
            }
        }

        // Add text classes
        if (!string.IsNullOrEmpty(Text))
        {
            foreach (var text in Text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                classes.Add($"text-{text}");
            }
        }

        // Add background classes
        if (!string.IsNullOrEmpty(Background))
        {
            classes.Add($"bg-{Background}");
        }

        // Add border classes
        if (!string.IsNullOrEmpty(Border))
        {
            if (Border == "true" || Border == "0")
            {
                classes.Add(Border == "true" ? "border" : "border-0");
            }
            else
            {
                classes.Add($"border-{Border}");
            }
        }

        // Add rounded classes
        if (!string.IsNullOrEmpty(Rounded))
        {
            if (Rounded == "true")
            {
                classes.Add("rounded");
            }
            else
            {
                classes.Add($"rounded-{Rounded}");
            }
        }

        // Add shadow classes
        if (!string.IsNullOrEmpty(Shadow))
        {
            if (Shadow == "true")
            {
                classes.Add("shadow");
            }
            else
            {
                classes.Add($"shadow-{Shadow}");
            }
        }

        // Remove bs-* attributes
        RemoveAttribute(output, "bs-m");
        RemoveAttribute(output, "bs-mt");
        RemoveAttribute(output, "bs-mb");
        RemoveAttribute(output, "bs-ms");
        RemoveAttribute(output, "bs-me");
        RemoveAttribute(output, "bs-mx");
        RemoveAttribute(output, "bs-my");
        RemoveAttribute(output, "bs-p");
        RemoveAttribute(output, "bs-pt");
        RemoveAttribute(output, "bs-pb");
        RemoveAttribute(output, "bs-ps");
        RemoveAttribute(output, "bs-pe");
        RemoveAttribute(output, "bs-px");
        RemoveAttribute(output, "bs-py");
        RemoveAttribute(output, "bs-display");
        RemoveAttribute(output, "bs-flex");
        RemoveAttribute(output, "bs-text");
        RemoveAttribute(output, "bs-bg");
        RemoveAttribute(output, "bs-border");
        RemoveAttribute(output, "bs-rounded");
        RemoveAttribute(output, "bs-shadow");

        // Merge with existing classes
        if (classes.Any())
        {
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

    private static void AddSpacingClass(List<string> classes, string prefix, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            classes.Add($"{prefix}-{value}");
        }
    }

    private static void RemoveAttribute(TagHelperOutput output, string name)
    {
        if (output.Attributes.ContainsName(name))
        {
            output.Attributes.RemoveAll(name);
        }
    }
}
