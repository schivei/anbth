using Anbth.Enums;
using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class PopoverTagHelperTests : Helpers.TagHelperTestBase
{
    [Fact]
    public async Task PopoverTagHelper_ShouldAddDataAttributes()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("popover", output.Attributes["data-bs-toggle"]?.Value);
        Assert.Equal("right", output.Attributes["data-bs-placement"]?.Value);
        Assert.Equal("Test content", output.Attributes["data-bs-content"]?.Value);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldAddTitle()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper
        {
            PopoverContent = "Test content",
            PopoverTitle = "Test title",
        };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("Test title", output.Attributes["data-bs-title"]?.Value);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldAddCustomPlacement()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper
        {
            PopoverContent = "Test content",
            Placement = Placement.Top,
        };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("top", output.Attributes["data-bs-placement"]?.Value);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldAddCustomTrigger()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content", Trigger = "hover" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("hover", output.Attributes["data-bs-trigger"]?.Value);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldInjectInitializationScript()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        var postElement = output.PostElement.GetContent();
        Assert.Contains("<script>new bootstrap.Popover(document.getElementById('", postElement);
        Assert.Contains("'));</script>", postElement);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldAutoGenerateId()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content" };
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
    public async Task PopoverTagHelper_ShouldPreserveExistingId()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");
        output.Attributes.SetAttribute("id", "my-popover");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Equal("my-popover", output.Attributes["id"]?.Value);
        var postElement = output.PostElement.GetContent();
        Assert.Contains("document.getElementById('my-popover')", postElement);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldNotInjectScriptWhenNoInit()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content", NoInit = true };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        var postElement = output.PostElement.GetContent();
        Assert.Empty(postElement);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldRemovePopoverAttributes()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");
        output.Attributes.SetAttribute("bs-popover", "Test content");
        output.Attributes.SetAttribute("bs-popover-no-init", "true");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Null(output.Attributes["bs-popover"]);
        Assert.Null(output.Attributes["bs-popover-no-init"]);
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldNotProcessEmptyContent()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Null(output.Attributes["data-bs-toggle"]);
        Assert.Empty(output.PostElement.GetContent());
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldWorkWithAllPlacements()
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
            var tagHelper = new PopoverTagHelper { PopoverContent = "Test", Placement = placement };
            var context = CreateTagHelperContext();
            var output = CreateTagHelperOutput("button");

            await tagHelper.ProcessAsync(context, output);

            Assert.Equal(expected, output.Attributes["data-bs-placement"]?.Value);
        }
    }

    [Fact]
    public async Task PopoverTagHelper_ShouldNotAddTriggerForDefaultClick()
    {
        // Arrange
        var tagHelper = new PopoverTagHelper { PopoverContent = "Test content", Trigger = "click" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("button");

        // Act
        await tagHelper.ProcessAsync(context, output);

        // Assert
        Assert.Null(output.Attributes["data-bs-trigger"]);
    }
}
