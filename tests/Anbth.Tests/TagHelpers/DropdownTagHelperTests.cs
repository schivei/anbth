using Anbth.Enums;
using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class DropdownTagHelperTests : TagHelperTestBase
{
    [Theory]
    [InlineData(DropdownDirection.Down, "dropdown")]
    [InlineData(DropdownDirection.Up, "dropup")]
    [InlineData(DropdownDirection.End, "dropend")]
    [InlineData(DropdownDirection.Start, "dropstart")]
    public void Process_OnContainer_WithDirection_ShouldAddCorrectClass(
        DropdownDirection direction,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new DropdownTagHelper { Direction = direction };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-dropdown", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void Process_OnContainer_ShouldRemoveBsDropdownAttribute()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-dropdown", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Attributes.ContainsName("bs-dropdown").Should().BeFalse();
    }

    [Fact]
    public void Process_OnToggleButton_ShouldAddDropdownToggleClass()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-dropdown-toggle", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "dropdown-toggle").Should().BeTrue();
    }

    [Fact]
    public void Process_OnToggleButton_ShouldAddDataBsToggleAttribute()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-dropdown-toggle", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "data-bs-toggle").Should().Be("dropdown");
    }

    [Fact]
    public void Process_OnToggleButton_ShouldAddAriaExpandedAttribute()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-dropdown-toggle", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "aria-expanded").Should().Be("false");
    }

    [Fact]
    public void Process_OnToggleButton_WithoutId_ShouldGenerateId()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-dropdown-toggle", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        var id = GetAttributeValue(output, "id");
        id.Should().NotBeNullOrEmpty();
        id.Should().StartWith("anbth-");
    }

    [Fact]
    public void Process_OnToggleAnchor_ShouldWork()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper();
        var context = CreateTagHelperContext("a");
        var output = CreateTagHelperOutput("a");
        output.Attributes.Add("bs-dropdown-toggle", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "dropdown-toggle").Should().BeTrue();
        GetAttributeValue(output, "data-bs-toggle").Should().Be("dropdown");
    }

    [Fact]
    public void Process_OnContainer_WithAutoClose_ShouldAddDataAttribute()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper { AutoClose = "outside" };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-dropdown", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "data-bs-auto-close").Should().Be("outside");
    }

    [Fact]
    public void Process_OnContainer_WithAutoCloseTrue_ShouldNotAddDataAttribute()
    {
        // Arrange
        var tagHelper = new DropdownTagHelper { AutoClose = "true" };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-dropdown", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Attributes.ContainsName("data-bs-auto-close").Should().BeFalse();
    }
}
