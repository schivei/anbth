using Anbth.Enums;
using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class ModalCustomTagHelperTests : TagHelperTestBase
{
    [Fact]
    public void Process_ShouldConvertToDiv()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.Should().Be("div");
    }

    [Fact]
    public void Process_ShouldAddModalClass()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "modal").Should().BeTrue();
    }

    [Fact]
    public void Process_WithFade_ShouldAddFadeClass()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Fade = true };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "fade").Should().BeTrue();
    }

    [Fact]
    public void Process_WithoutFade_ShouldNotAddFadeClass()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Fade = false };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "fade").Should().BeFalse();
    }

    [Theory]
    [InlineData(BootstrapSize.Small, "modal-sm")]
    [InlineData(BootstrapSize.Large, "modal-lg")]
    public void Process_WithSize_ShouldAddCorrectSizeClassToDialog(
        BootstrapSize size,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Size = size };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PreContent.GetContent().Should().Contain(expectedClass);
    }

    [Fact]
    public void Process_WithCentered_ShouldAddCenteredClassToDialog()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Centered = true };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PreContent.GetContent().Should().Contain("modal-dialog-centered");
    }

    [Fact]
    public void Process_WithScrollable_ShouldAddScrollableClassToDialog()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Scrollable = true };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PreContent.GetContent().Should().Contain("modal-dialog-scrollable");
    }

    [Fact]
    public void Process_WithFullscreen_ShouldAddFullscreenClassToDialog()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Fullscreen = true };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PreContent.GetContent().Should().Contain("modal-fullscreen");
    }

    [Fact]
    public void Process_ShouldAddTabindexAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "tabindex").Should().Be("-1");
    }

    [Fact]
    public void Process_ShouldAddAriaHiddenAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "aria-hidden").Should().Be("true");
    }

    [Fact]
    public void Process_WithoutId_ShouldGenerateId()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        var id = GetAttributeValue(output, "id");
        id.Should().NotBeNullOrEmpty();
        id.Should().StartWith("anbth-");
    }

    [Fact]
    public void Process_WithId_ShouldUseProvidedId()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Id = "myModal" };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "id").Should().Be("myModal");
    }

    [Fact]
    public void Process_ShouldAddAriaLabelledbyAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Id = "myModal" };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "aria-labelledby").Should().Be("myModalLabel");
    }

    [Fact]
    public void Process_WithBackdropStatic_ShouldAddDataAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { BackdropStatic = true };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "data-bs-backdrop").Should().Be("static");
    }

    [Fact]
    public void Process_WithBackdropFalse_ShouldAddDataAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Backdrop = false };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "data-bs-backdrop").Should().Be("false");
    }

    [Fact]
    public void Process_WithKeyboardFalse_ShouldAddDataAttribute()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper { Keyboard = false };
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        GetAttributeValue(output, "data-bs-keyboard").Should().Be("false");
    }

    [Fact]
    public void Process_ShouldWrapContentWithModalDialogAndContent()
    {
        // Arrange
        var tagHelper = new ModalCustomTagHelper();
        var context = CreateTagHelperContext("modal");
        var output = CreateTagHelperOutput("modal");

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.PreContent.GetContent().Should().Contain("modal-dialog");
        output.PreContent.GetContent().Should().Contain("modal-content");
        output.PostContent.GetContent().Should().Contain("</div></div>");
    }
}
