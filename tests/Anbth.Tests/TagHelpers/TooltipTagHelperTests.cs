using Anbth.Enums;
using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class TooltipTagHelperTests : Helpers.TagHelperTestBase
{
    [Fact]
    public async Task TooltipTagHelper_ShouldAddDataAttributes()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("tooltip", output.Attributes["data-bs-toggle"]?.Value);
        Assert.Equal("top", output.Attributes["data-bs-placement"]?.Value);
        Assert.Equal("Test tooltip", output.Attributes["data-bs-title"]?.Value);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldAddCustomPlacement()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper
        {
            TooltipContent = "Test tooltip",
            Placement = Placement.Bottom,
        };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("bottom", output.Attributes["data-bs-placement"]?.Value);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldAddCustomTrigger()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip", Trigger = "click" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("click", output.Attributes["data-bs-trigger"]?.Value);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldInjectInitializationScript()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        var postElement = output.PostElement.GetContent();
        Assert.Contains("<script>new bootstrap.Tooltip(document.getElementById('", postElement);
        Assert.Contains("'));</script>", postElement);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldAutoGenerateId()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        var id = output.Attributes["id"]?.Value?.ToString();
        Assert.NotNull(id);
        Assert.StartsWith("anbth-", id);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldPreserveExistingId()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");
        output.Attributes.SetAttribute("id", "my-tooltip");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("my-tooltip", output.Attributes["id"]?.Value);
        var postElement = output.PostElement.GetContent();
        Assert.Contains("document.getElementById('my-tooltip')", postElement);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldNotInjectScriptWhenNoInit()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip", NoInit = true };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        var postElement = output.PostElement.GetContent();
        Assert.Empty(postElement);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldRemoveTooltipAttributes()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "Test tooltip" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");
        output.Attributes.SetAttribute("bs-tooltip", "Test tooltip");
        output.Attributes.SetAttribute("bs-tooltip-no-init", "true");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Null(output.Attributes["bs-tooltip"]);
        Assert.Null(output.Attributes["bs-tooltip-no-init"]);
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldNotProcessEmptyContent()
    {
        // Arrange
        var tagHelper = new TooltipTagHelper { TooltipContent = "" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Null(output.Attributes["data-bs-toggle"]);
        Assert.Empty(output.PostElement.GetContent());
    }

    [Fact]
    public async Task TooltipTagHelper_ShouldWorkWithAllPlacements()
    {
        // Arrange & Act & Assert
        var placements = new[]
        {
            (Placement.Top, "top"),
            (Placement.Bottom, "bottom"),
            (Placement.Left, "left"),
            (Placement.Right, "right"),
            (Placement.Auto, "auto"),
        };

        foreach (var (placement, expected) in placements)
        {
            var tagHelper = new TooltipTagHelper { TooltipContent = "Test", Placement = placement };
            var context = CreateTagHelperContext();
            var output = CreateTagHelperOutput("button");

            await tagHelper.ProcessAsync(context, output);

            Assert.Equal(expected, output.Attributes["data-bs-placement"]?.Value);
        }
    }
}
