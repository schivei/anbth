using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class AlertCustomTagTests : TagHelperTestBase
{
    [Fact]
    public void AlertCustomTag_RendersWithDefaultVariant()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper();
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("div");
        HasClass(output, "alert").Should().BeTrue();
        HasClass(output, "alert-primary").Should().BeTrue();
        output.Attributes.ContainsName("role").Should().BeTrue();
        GetAttributeValue(output, "role").Should().Be("alert");
    }

    [Fact]
    public void AlertCustomTag_RendersWithSuccessVariant()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper { Variant = Enums.BootstrapVariant.Success };
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "alert-success").Should().BeTrue();
    }

    [Fact]
    public void AlertCustomTag_RendersDismissibleWithButton()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper { Dismissible = true };
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "alert-dismissible").Should().BeTrue();
        HasClass(output, "fade").Should().BeTrue();
        HasClass(output, "show").Should().BeTrue();
        output
            .PostContent.GetContent()
            .Should()
            .Contain(
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Close\"></button>"
            );
    }

    [Fact]
    public void AlertCustomTag_DismissibleWithoutFade()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper { Dismissible = true, Fade = false };
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "alert-dismissible").Should().BeTrue();
        HasClass(output, "fade").Should().BeFalse();
        HasClass(output, "show").Should().BeFalse();
    }

    [Fact]
    public void AlertCustomTag_SetsCustomId()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper { Id = "my-alert" };
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "id").Should().Be("my-alert");
    }

    [Theory]
    [InlineData(Enums.BootstrapVariant.Primary, "alert-primary")]
    [InlineData(Enums.BootstrapVariant.Secondary, "alert-secondary")]
    [InlineData(Enums.BootstrapVariant.Success, "alert-success")]
    [InlineData(Enums.BootstrapVariant.Danger, "alert-danger")]
    [InlineData(Enums.BootstrapVariant.Warning, "alert-warning")]
    [InlineData(Enums.BootstrapVariant.Info, "alert-info")]
    [InlineData(Enums.BootstrapVariant.Light, "alert-light")]
    [InlineData(Enums.BootstrapVariant.Dark, "alert-dark")]
    public void AlertCustomTag_RendersAllVariants(
        Enums.BootstrapVariant variant,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper { Variant = variant };
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void AlertCustomTag_PreservesExistingClasses()
    {
        // Arrange
        var tagHelper = new AlertCustomTagHelper();
        var context = CreateTagHelperContext("alert");
        var output = CreateTagHelperOutput("alert");
        output.Attributes.SetAttribute("class", "my-custom-class");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "my-custom-class").Should().BeTrue();
        HasClass(output, "alert").Should().BeTrue();
    }
}
