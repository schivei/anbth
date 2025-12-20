using Anbth.Enums;
using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class ButtonTagHelperTests : TagHelperTestBase
{
    [Fact]
    public void Process_ShouldAddBtnClass()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "btn").Should().BeTrue();
    }

    [Theory]
    [InlineData(BootstrapVariant.Primary, false, "btn-primary")]
    [InlineData(BootstrapVariant.Secondary, false, "btn-secondary")]
    [InlineData(BootstrapVariant.Success, false, "btn-success")]
    [InlineData(BootstrapVariant.Danger, true, "btn-outline-danger")]
    [InlineData(BootstrapVariant.Warning, true, "btn-outline-warning")]
    public void Process_ShouldAddCorrectVariantClass(
        BootstrapVariant variant,
        bool outline,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Variant = variant, Outline = outline };
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Theory]
    [InlineData(BootstrapSize.Small, "btn-sm")]
    [InlineData(BootstrapSize.Large, "btn-lg")]
    public void Process_ShouldAddCorrectSizeClass(BootstrapSize size, string expectedClass)
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Size = size };
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void Process_WithActive_ShouldAddActiveClass()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Active = true };
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "active").Should().BeTrue();
    }

    [Fact]
    public void Process_WithBlock_ShouldAddFullWidthClass()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Block = true };
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "w-100").Should().BeTrue();
    }

    [Fact]
    public void Process_OnButtonElement_WithDisabled_ShouldAddDisabledAttribute()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Disabled = true };
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "disabled").Should().Be("disabled");
    }

    [Fact]
    public void Process_OnAnchorElement_WithDisabled_ShouldAddDisabledClassAndAriaAttributes()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper { Disabled = true };
        var context = CreateTagHelperContext("a");
        var output = CreateTagHelperOutput("a");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "disabled").Should().BeTrue();
        GetAttributeValue(output, "aria-disabled").Should().Be("true");
        GetAttributeValue(output, "tabindex").Should().Be("-1");
    }

    [Fact]
    public void Process_OnAnchorElement_ShouldAddRoleButtonAttribute()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper();
        var context = CreateTagHelperContext("a");
        var output = CreateTagHelperOutput("a");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "role").Should().Be("button");
    }

    [Fact]
    public void Process_ShouldRemoveBsButtonAttribute()
    {
        // Arrange
        var tagHelper = new ButtonTagHelper();
        var context = CreateTagHelperContext("button");
        var output = CreateTagHelperOutput("button");
        output.Attributes.Add("bs-button", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Attributes.ContainsName("bs-button").Should().BeFalse();
    }
}
