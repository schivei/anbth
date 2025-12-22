using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap carousel. Activates on presence of 'bs-carousel' attribute on div elements.
/// </summary>
[HtmlTargetElement("div", Attributes = "bs-carousel")]
public class CarouselTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to fade between slides.
    /// </summary>
    [HtmlAttributeName("bs-fade")]
    public bool Fade { get; set; }

    /// <summary>
    /// Gets or sets whether to enable touch swiping.
    /// </summary>
    [HtmlAttributeName("bs-touch")]
    public bool Touch { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to auto-play.
    /// </summary>
    [HtmlAttributeName("bs-ride")]
    public string Ride { get; set; } = "carousel";

    /// <summary>
    /// Gets or sets the interval between slides in milliseconds.
    /// </summary>
    [HtmlAttributeName("bs-interval")]
    public int Interval { get; set; } = 5000;

    /// <summary>
    /// Gets or sets whether to use dark variant controls.
    /// </summary>
    [HtmlAttributeName("bs-dark")]
    public bool Dark { get; set; }

    /// <summary>
    /// Processes the tag helper.
    /// </summary>
    /// <param name="context">Contains information associated with the current HTML tag.</param>
    /// <param name="output">A stateful HTML element used to generate an HTML tag.</param>
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("bs-carousel");

        // Add base carousel class
        var classes = new List<string> { "carousel", "slide" };

        if (Fade)
        {
            classes.Add("carousel-fade");
        }

        if (Dark)
        {
            classes.Add("carousel-dark");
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

        // Add data attributes
        if (!string.IsNullOrEmpty(Ride))
        {
            output.Attributes.SetAttribute("data-bs-ride", Ride);
        }

        if (Interval != 5000)
        {
            output.Attributes.SetAttribute("data-bs-interval", Interval.ToString());
        }

        if (!Touch)
        {
            output.Attributes.SetAttribute("data-bs-touch", "false");
        }

        // Ensure id exists
        if (!output.Attributes.ContainsName("id"))
        {
            output.Attributes.SetAttribute("id", Helpers.BootstrapHelper.GenerateId());
        }
    }
}
