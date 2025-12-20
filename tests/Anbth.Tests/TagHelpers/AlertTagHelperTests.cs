using Anbth.Enums;
using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class AlertTagHelperTests : TagHelperTestBase
{
    [Fact]
    public void Process_ShouldAddAlertClass()
    {
        // Arrange
        var tagHelper = new AlertTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "alert").Should().BeTrue();
    }

    [Theory]
    [InlineData(BootstrapVariant.Primary, "alert-primary")]
    [InlineData(BootstrapVariant.Success, "alert-success")]
    [InlineData(BootstrapVariant.Danger, "alert-danger")]
    [InlineData(BootstrapVariant.Warning, "alert-warning")]
    [InlineData(BootstrapVariant.Info, "alert-info")]
    public void Process_ShouldAddCorrectVariantClass(BootstrapVariant variant, string expectedClass)
    {
        // Arrange
        var tagHelper = new AlertTagHelper { Variant = variant };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void Process_WithDismissible_ShouldAddDismissibleClass()
    {
        // Arrange
        var tagHelper = new AlertTagHelper { Dismissible = true };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "alert-dismissible").Should().BeTrue();
    }

    [Fact]
    public void Process_WithDismissibleAndFade_ShouldAddFadeAndShowClasses()
    {
        // Arrange
        var tagHelper = new AlertTagHelper { Dismissible = true, Fade = true };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "fade").Should().BeTrue();
        HasClass(output, "show").Should().BeTrue();
    }

    [Fact]
    public void Process_WithDismissible_ShouldAddCloseButton()
    {
        // Arrange
        var tagHelper = new AlertTagHelper { Dismissible = true };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PostContent.GetContent().Should().Contain("btn-close");
        output.PostContent.GetContent().Should().Contain("data-bs-dismiss=\"alert\"");
    }

    [Fact]
    public void Process_ShouldAddRoleAttribute()
    {
        // Arrange
        var tagHelper = new AlertTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "role").Should().Be("alert");
    }

    [Fact]
    public void Process_ShouldRemoveBsAlertAttribute()
    {
        // Arrange
        var tagHelper = new AlertTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Attributes.ContainsName("bs-alert").Should().BeFalse();
    }

    [Fact]
    public void Process_WithExistingClass_ShouldPreserveExistingClass()
    {
        // Arrange
        var tagHelper = new AlertTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-alert", "");
        output.Attributes.Add("class", "my-custom-class");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "my-custom-class").Should().BeTrue();
        HasClass(output, "alert").Should().BeTrue();
    }
}
