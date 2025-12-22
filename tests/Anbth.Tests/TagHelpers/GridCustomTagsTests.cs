using Anbth.TagHelpers;
using Anbth.Tests.Helpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class GridCustomTagsTests : TagHelperTestBase
{
    private string GetClassAttribute(TagHelperOutput output)
    {
        return GetAttributeValue(output, "class");
    }

    private string? GetAttribute(TagHelperOutput output, string name)
    {
        return GetAttributeValue(output, name);
    }

    [Fact]
    public void ContainerCustomTag_RendersAsDiv_WithContainerClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerFluidCustomTag_RendersAsDiv_WithContainerFluidClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-fluid");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-fluid", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerSmCustomTag_RendersAsDiv_WithContainerSmClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-sm");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-sm", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerMdCustomTag_RendersAsDiv_WithContainerMdClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-md");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-md", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerLgCustomTag_RendersAsDiv_WithContainerLgClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-lg");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-lg", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerXlCustomTag_RendersAsDiv_WithContainerXlClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-xl");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-xl", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerXxlCustomTag_RendersAsDiv_WithContainerXxlClass()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container-xxl");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("container-xxl", GetClassAttribute(output));
    }

    [Fact]
    public void ContainerCustomTag_WithId_SetsIdAttribute()
    {
        // Arrange
        var tagHelper = new ContainerCustomTagHelper { Id = "myContainer" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("container");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("myContainer", GetAttribute(output, "id"));
    }

    [Fact]
    public void RowCustomTag_RendersAsDiv_WithRowClass()
    {
        // Arrange
        var tagHelper = new RowCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("row");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("row", GetClassAttribute(output));
    }

    [Fact]
    public void RowCustomTag_WithGutter_AddsGutterClass()
    {
        // Arrange
        var tagHelper = new RowCustomTagHelper { Gutter = 3 };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("row");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("row", classAttr);
        Assert.Contains("g-3", classAttr);
    }

    [Fact]
    public void RowCustomTag_WithGutterX_AddsGutterXClass()
    {
        // Arrange
        var tagHelper = new RowCustomTagHelper { GutterX = 2 };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("row");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("row", classAttr);
        Assert.Contains("gx-2", classAttr);
    }

    [Fact]
    public void RowCustomTag_WithGutterY_AddsGutterYClass()
    {
        // Arrange
        var tagHelper = new RowCustomTagHelper { GutterY = 4 };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("row");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("row", classAttr);
        Assert.Contains("gy-4", classAttr);
    }

    [Fact]
    public void RowCustomTag_WithAllGutters_AddsAllGutterClasses()
    {
        // Arrange
        var tagHelper = new RowCustomTagHelper
        {
            Gutter = 1,
            GutterX = 2,
            GutterY = 3,
        };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("row");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("row", classAttr);
        Assert.Contains("g-1", classAttr);
        Assert.Contains("gx-2", classAttr);
        Assert.Contains("gy-3", classAttr);
    }

    [Fact]
    public void ColCustomTag_RendersAsDiv_WithColClass()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper();
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("col", GetClassAttribute(output));
    }

    [Fact]
    public void ColCustomTag_WithSize_AddsColSizeClass()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Size = "6" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("col-6", GetClassAttribute(output));
    }

    [Fact]
    public void ColCustomTag_WithAutoSize_AddsColAutoClass()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Size = "auto" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        Assert.Contains("col-auto", GetClassAttribute(output));
    }

    [Fact]
    public void ColCustomTag_WithResponsiveSizes_AddsAllBreakpointClasses()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper
        {
            Size = "12",
            Sm = "6",
            Md = "4",
            Lg = "3",
            Xl = "2",
            Xxl = "1",
        };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("col-12", classAttr);
        Assert.Contains("col-sm-6", classAttr);
        Assert.Contains("col-md-4", classAttr);
        Assert.Contains("col-lg-3", classAttr);
        Assert.Contains("col-xl-2", classAttr);
        Assert.Contains("col-xxl-1", classAttr);
    }

    [Fact]
    public void ColCustomTag_WithOffset_AddsOffsetClass()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Size = "6", Offset = "3" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("col-6", classAttr);
        Assert.Contains("offset-3", classAttr);
    }

    [Fact]
    public void ColCustomTag_WithOrder_AddsOrderClass()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Size = "4", Order = "2" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("col-4", classAttr);
        Assert.Contains("order-2", classAttr);
    }

    [Fact]
    public void ColCustomTag_WithId_SetsIdAttribute()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Id = "myColumn" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("myColumn", GetAttribute(output, "id"));
    }

    [Fact]
    public void GridCustomTags_IntegrationTest_FullGrid()
    {
        // Test Container
        var containerHelper = new ContainerCustomTagHelper();
        var containerContext = CreateTagHelperContext();
        var containerOutput = CreateTagHelperOutput("container");

        containerHelper.Process(containerContext, containerOutput);

        Assert.Equal("div", containerOutput.TagName);
        Assert.Contains("container", GetClassAttribute(containerOutput));

        // Test Row
        var rowHelper = new RowCustomTagHelper { Gutter = 3 };
        var rowContext = CreateTagHelperContext();
        var rowOutput = CreateTagHelperOutput("row");

        rowHelper.Process(rowContext, rowOutput);

        Assert.Equal("div", rowOutput.TagName);
        Assert.Contains("row", GetClassAttribute(rowOutput));
        Assert.Contains("g-3", GetClassAttribute(rowOutput));

        // Test Col
        var colHelper = new ColCustomTagHelper { Size = "12", Md = "6" };
        var colContext = CreateTagHelperContext();
        var colOutput = CreateTagHelperOutput("col");

        colHelper.Process(colContext, colOutput);

        Assert.Equal("div", colOutput.TagName);
        var colClassAttr = GetClassAttribute(colOutput);
        Assert.Contains("col-12", colClassAttr);
        Assert.Contains("col-md-6", colClassAttr);
    }

    [Fact]
    public void ColCustomTag_WithOnlyResponsiveSizes_NoBaseSize()
    {
        // Arrange
        var tagHelper = new ColCustomTagHelper { Md = "6", Lg = "4" };
        var context = CreateTagHelperContext();
        var output = CreateTagHelperOutput("col");

        // Act
        tagHelper.Process(context, output);

        // Assert
        Assert.Equal("div", output.TagName);
        var classAttr = GetClassAttribute(output);
        Assert.Contains("col", classAttr); // Base col class
        Assert.Contains("col-md-6", classAttr);
        Assert.Contains("col-lg-4", classAttr);
    }
}
