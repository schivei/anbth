using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class ModalSubTagsTests : TagHelperTestBase
{
    [Fact]
    public void ModalHeader_ShouldConvertToDivWithCorrectClass()
    {
        // Arrange
        var tagHelper = new ModalHeaderTagHelper();
        var context = CreateTagHelperContext("modal-header");
        var output = CreateTagHelperOutput("modal-header");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("div");
        HasClass(output, "modal-header").Should().BeTrue();
    }

    [Fact]
    public void ModalBody_ShouldConvertToDivWithCorrectClass()
    {
        // Arrange
        var tagHelper = new ModalBodyTagHelper();
        var context = CreateTagHelperContext("modal-body");
        var output = CreateTagHelperOutput("modal-body");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("div");
        HasClass(output, "modal-body").Should().BeTrue();
    }

    [Fact]
    public void ModalFooter_ShouldConvertToDivWithCorrectClass()
    {
        // Arrange
        var tagHelper = new ModalFooterTagHelper();
        var context = CreateTagHelperContext("modal-footer");
        var output = CreateTagHelperOutput("modal-footer");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("div");
        HasClass(output, "modal-footer").Should().BeTrue();
    }

    [Fact]
    public void ModalTitle_ShouldConvertToH5WithCorrectClass()
    {
        // Arrange
        var tagHelper = new ModalTitleTagHelper();
        var context = CreateTagHelperContext("modal-title");
        var output = CreateTagHelperOutput("modal-title");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("h5");
        HasClass(output, "modal-title").Should().BeTrue();
    }

    [Fact]
    public void ModalHeader_WithExistingClass_ShouldPreserveIt()
    {
        // Arrange
        var tagHelper = new ModalHeaderTagHelper();
        var context = CreateTagHelperContext("modal-header");
        var output = CreateTagHelperOutput("modal-header");
        output.Attributes.Add("class", "my-custom-class");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "my-custom-class").Should().BeTrue();
        HasClass(output, "modal-header").Should().BeTrue();
    }
}
