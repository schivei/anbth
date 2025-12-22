using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class GridSystemTagHelperTests : TagHelperTestBase
{
    #region Container Tests

    [Fact]
    public void Container_ShouldAddContainerClass()
    {
        // Arrange
        var tagHelper = new ContainerTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-container", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "container").Should().BeTrue();
    }

    [Fact]
    public void ContainerFluid_ShouldAddContainerFluidClass()
    {
        // Arrange
        var tagHelper = new ContainerTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-container-fluid", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "container-fluid").Should().BeTrue();
        HasClass(output, "container").Should().BeFalse();
    }

    [Theory]
    [InlineData("bs-container-sm", "container-sm")]
    [InlineData("bs-container-md", "container-md")]
    [InlineData("bs-container-lg", "container-lg")]
    [InlineData("bs-container-xl", "container-xl")]
    [InlineData("bs-container-xxl", "container-xxl")]
    public void Container_WithBreakpointAttribute_ShouldAddCorrectClass(
        string attribute,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new ContainerTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add(attribute, "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    #endregion

    #region Row Tests

    [Fact]
    public void Row_ShouldAddRowClass()
    {
        // Arrange
        var tagHelper = new RowTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-row", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "row").Should().BeTrue();
    }

    [Theory]
    [InlineData(0, "g-0")]
    [InlineData(1, "g-1")]
    [InlineData(3, "g-3")]
    [InlineData(5, "g-5")]
    public void Row_WithGutter_ShouldAddCorrectGutterClass(int gutter, string expectedClass)
    {
        // Arrange
        var tagHelper = new RowTagHelper { Gutter = gutter };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-row", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    #endregion

    #region Col Tests

    [Fact]
    public void Col_WithoutSize_ShouldAddColClass()
    {
        // Arrange
        var tagHelper = new ColTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-col", "");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "col").Should().BeTrue();
    }

    [Theory]
    [InlineData("1", "col-1")]
    [InlineData("6", "col-6")]
    [InlineData("12", "col-12")]
    [InlineData("auto", "col-auto")]
    public void Col_WithSize_ShouldAddCorrectClass(string size, string expectedClass)
    {
        // Arrange
        var tagHelper = new ColTagHelper { ColSize = size };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-col", size);

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    [Fact]
    public void Col_WithResponsiveSizes_ShouldAddAllClasses()
    {
        // Arrange
        var tagHelper = new ColTagHelper
        {
            ColSize = "12",
            ColSm = "6",
            ColMd = "4",
            ColLg = "3",
        };
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-col", "12");

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, "col-12").Should().BeTrue();
        HasClass(output, "col-sm-6").Should().BeTrue();
        HasClass(output, "col-md-4").Should().BeTrue();
        HasClass(output, "col-lg-3").Should().BeTrue();
    }

    [Theory]
    [InlineData("ColXl", "8", "col-xl-8")]
    [InlineData("ColXxl", "6", "col-xxl-6")]
    public void Col_WithExtraLargeSizes_ShouldAddCorrectClass(
        string property,
        string value,
        string expectedClass
    )
    {
        // Arrange
        var tagHelper = new ColTagHelper();
        var context = CreateTagHelperContext("div");
        var output = CreateTagHelperOutput("div");
        output.Attributes.Add("bs-col", "");

        // Set property using reflection
        var prop = typeof(ColTagHelper).GetProperty(property);
        prop?.SetValue(tagHelper, value);

        // Act
        tagHelper.Process(context, output);

        // Assert
        HasClass(output, expectedClass).Should().BeTrue();
    }

    #endregion
}
