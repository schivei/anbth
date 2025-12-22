using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Anbth.TagHelpers;

/// <summary>
/// Tag helper for Bootstrap carousel using custom carousel tag.
/// </summary>
[HtmlTargetElement("carousel")]
public class CarouselCustomTagHelper : TagHelper
{
    /// <summary>
    /// Gets or sets whether to fade between slides.
    /// </summary>
    [HtmlAttributeName("fade")]
    public bool Fade { get; set; }

    /// <summary>
    /// Gets or sets whether to enable touch swiping.
    /// </summary>
    [HtmlAttributeName("touch")]
    public bool Touch { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to auto-play.
    /// </summary>
    [HtmlAttributeName("ride")]
    public string Ride { get; set; } = "carousel";

    /// <summary>
    /// Gets or sets the interval between slides in milliseconds.
    /// </summary>
    [HtmlAttributeName("interval")]
    public int Interval { get; set; } = 5000;

    /// <summary>
    /// Gets or sets whether to use dark variant controls.
    /// </summary>
    [HtmlAttributeName("dark")]
    public bool Dark { get; set; }

    /// <summary>
    /// Gets or sets the carousel ID.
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
        if (string.IsNullOrEmpty(Id))
        {
            Id = Helpers.BootstrapHelper.GenerateId();
        }
        output.Attributes.SetAttribute("id", Id);
    }
}
