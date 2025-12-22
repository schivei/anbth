using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap progress bars. Activates on presence of 'bs-progress' attribute.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-progress")]
[HtmlTargetElement("div", Attributes = "bs-progress-bar")]
public class ProgressTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets the progress value (0-100).
    /// </summary>
    [HtmlAttributeName("bs-value")]
    public int Value { get; set; }

    /// <summary>
    /// Gets or sets the minimum value.
    /// </summary>
    [HtmlAttributeName("bs-min")]
    public int Min { get; set; } = 0;

    /// <summary>
    /// Gets or sets the maximum value.
    /// </summary>
    [HtmlAttributeName("bs-max")]
    public int Max { get; set; } = 100;

    /// <summary>
    /// Gets or sets the progress bar variant.
    /// </summary>
    [HtmlAttributeName("bs-variant")]
    public Enums.BootstrapVariant Variant { get; set; } = Enums.BootstrapVariant.None;

    /// <summary>
    /// Gets or sets whether the progress bar is striped.
    /// </summary>
    [HtmlAttributeName("bs-striped")]
    public bool Striped { get; set; }

    /// <summary>
    /// Gets or sets whether the progress bar is animated.
    /// </summary>
    [HtmlAttributeName("bs-animated")]
    public bool Animated { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var isProgressBar = output.Attributes.ContainsName("bs-progress-bar");
        output.Attributes.RemoveAll("bs-progress");
        output.Attributes.RemoveAll("bs-progress-bar");

        var classes = new List<string>();

        if (isProgressBar)
        {
            // Progress bar element
            classes.Add("progress-bar");

            // Add variant
            if (Variant != Enums.BootstrapVariant.None)
            {
                var variantClass = Helpers.BootstrapHelper.VariantToClass(Variant, "bg");
                if (!string.IsNullOrEmpty(variantClass))
                {
                    classes.Add(variantClass);
                }
            }

            // Add striped/animated
            if (Striped)
            {
                classes.Add("progress-bar-striped");
            }

            if (Animated)
            {
                classes.Add("progress-bar-striped");
                classes.Add("progress-bar-animated");
            }

            // Set aria and style attributes
            output.Attributes.SetAttribute("role", "progressbar");
            output.Attributes.SetAttribute("aria-valuenow", Value.ToString());
            output.Attributes.SetAttribute("aria-valuemin", Min.ToString());
            output.Attributes.SetAttribute("aria-valuemax", Max.ToString());
            output.Attributes.SetAttribute("style", $"width: {Value}%");
        }
        else
        {
            // Progress container element
            classes.Add("progress");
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
