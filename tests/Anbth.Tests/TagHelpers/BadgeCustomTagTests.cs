using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class BadgeCustomTagTests : TagHelperTestBase
{
    [Fact]
    public void BadgeCustomTag_RendersWithDefaultVariant()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper();
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("span");
        HasClass(output, "badge").Should().BeTrue();
        HasClass(output, "text-bg-primary").Should().BeTrue();
    }

    [Fact]
    public void BadgeCustomTag_RendersWithSecondaryVariant()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper { Variant = Enums.BootstrapVariant.Secondary };
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "text-bg-secondary").Should().BeTrue();
    }

    [Fact]
    public void BadgeCustomTag_RendersAsPill()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper { Pill = true };
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "rounded-pill").Should().BeTrue();
    }

    [Fact]
    public void BadgeCustomTag_SetsCustomId()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper { Id = "my-badge" };
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "id").Should().Be("my-badge");
    }

    [Theory]
    [InlineData(Enums.BootstrapVariant.Primary, "text-bg-primary")]
    [InlineData(Enums.BootstrapVariant.Secondary, "text-bg-secondary")]
    [InlineData(Enums.BootstrapVariant.Success, "text-bg-success")]
    [InlineData(Enums.BootstrapVariant.Danger, "text-bg-danger")]
    [InlineData(Enums.BootstrapVariant.Warning, "text-bg-warning")]
    [InlineData(Enums.BootstrapVariant.Info, "text-bg-info")]
    [InlineData(Enums.BootstrapVariant.Light, "text-bg-light")]
    [InlineData(Enums.BootstrapVariant.Dark, "text-bg-dark")]
    public void BadgeCustomTag_RendersAllVariants(
        Enums.BootstrapVariant variant,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper { Variant = variant };
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void BadgeCustomTag_PreservesExistingClasses()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper();
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");
        output.Attributes.SetAttribute("class", "my-custom-class");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "my-custom-class").Should().BeTrue();
        HasClass(output, "badge").Should().BeTrue();
    }

    [Fact]
    public void BadgeCustomTag_CombinesPillWithVariant()
    {
        // Arrange
        var tagHelper = new BadgeCustomTagHelper
        {
            Variant = Enums.BootstrapVariant.Success,
            Pill = true,
        };
        var context = CreateTagHelperContext("badge");
        var output = CreateTagHelperOutput("badge");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "text-bg-success").Should().BeTrue();
        HasClass(output, "rounded-pill").Should().BeTrue();
    }
}
