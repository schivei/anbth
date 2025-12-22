using Anbth.Enums;
using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class FormControlTagHelperTests : TagHelperTestBase
{
    [Fact]
    public void Process_ShouldAddFormControlClass()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper();
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "form-control").Should().BeTrue();
    }

    [Fact]
    public void Process_WithPlainText_ShouldAddPlaintextClass()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { PlainText = true };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "form-control-plaintext").Should().BeTrue();
        HasClass(output, "form-control").Should().BeFalse();
    }

    [Theory]
    [InlineData(BootstrapSize.Small, "form-control-sm")]
    [InlineData(BootstrapSize.Large, "form-control-lg")]
    public void Process_WithSize_ShouldAddCorrectSizeClass(BootstrapSize size, string expectedClass)
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { Size = size };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void Process_WithValidTrue_ShouldAddIsValidClass()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { Valid = true };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "is-valid").Should().BeTrue();
    }

    [Fact]
    public void Process_WithValidFalse_ShouldAddIsInvalidClass()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { Valid = false };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "is-invalid").Should().BeTrue();
    }

    [Fact]
    public void Process_WithReadOnly_ShouldAddReadonlyAttribute()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { ReadOnly = true };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "readonly").Should().Be("readonly");
    }

    [Fact]
    public void Process_WithDisabled_ShouldAddDisabledAttribute()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper { Disabled = true };
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "disabled").Should().Be("disabled");
    }

    [Fact]
    public void Process_ShouldRemoveBsFormControlAttribute()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper();
        var context = CreateTagHelperContext("input");
        var output = CreateTagHelperOutput("input");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Attributes.ContainsName("bs-form-control").Should().BeFalse();
    }

    [Fact]
    public void Process_OnTextarea_ShouldAddFormControlClass()
    {
        // Arrange
        var tagHelper = new FormControlTagHelper();
        var context = CreateTagHelperContext("textarea");
        var output = CreateTagHelperOutput("textarea");
        output.Attributes.Add("bs-form-control", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "form-control").Should().BeTrue();
    }
}
