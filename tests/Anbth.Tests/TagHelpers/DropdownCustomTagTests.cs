using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class DropdownCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void DropdownCustomTag_RendersBasicDropdown()
    {
        var tagHelper = new DropdownCustomTagHelper();
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("div", output.TagName);
        Assert.Contains("dropdown", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void DropdownCustomTag_AppliesUpDirection()
    {
        var tagHelper = new DropdownCustomTagHelper { Direction = Enums.DropdownDirection.Up };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("dropup", GetAttributeValue(output, "class"));
        Assert.DoesNotContain("dropdown", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void DropdownCustomTag_AppliesEndDirection()
    {
        var tagHelper = new DropdownCustomTagHelper { Direction = Enums.DropdownDirection.End };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("dropend", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void DropdownCustomTag_AppliesStartDirection()
    {
        var tagHelper = new DropdownCustomTagHelper { Direction = Enums.DropdownDirection.Start };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("dropstart", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void DropdownCustomTag_AppliesAutoClose()
    {
        var tagHelper = new DropdownCustomTagHelper { AutoClose = "outside" };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("outside", output.Attributes["data-bs-auto-close"].Value);
    }

    [Fact]
    public void DropdownCustomTag_DoesNotSetAutoCloseWhenTrue()
    {
        var tagHelper = new DropdownCustomTagHelper { AutoClose = "true" };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.False(output.Attributes.ContainsName("data-bs-auto-close"));
    }

    [Fact]
    public void DropdownCustomTag_SetsCustomId()
    {
        var tagHelper = new DropdownCustomTagHelper { Id = "customDropdown" };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customDropdown", output.Attributes["id"].Value);
    }

    [Fact]
    public void DropdownCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new DropdownCustomTagHelper();
        var output = CreateTagHelperOutput("dropdown");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("dropdown", classes);
    }

    [Fact]
    public void DropdownCustomTag_CombinesDirectionAndAutoClose()
    {
        var tagHelper = new DropdownCustomTagHelper
        {
            Direction = Enums.DropdownDirection.Up,
            AutoClose = "inside",
        };
        var output = CreateTagHelperOutput("dropdown");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("dropup", GetAttributeValue(output, "class"));
        Assert.Equal("inside", output.Attributes["data-bs-auto-close"].Value);
    }

    [Fact]
    public void DropdownCustomTag_DefaultsAreCorrect()
    {
        var tagHelper = new DropdownCustomTagHelper();
        Assert.Equal(Enums.DropdownDirection.Down, tagHelper.Direction);
        Assert.Equal("true", tagHelper.AutoClose);
        Assert.Null(tagHelper.Id);
    }
}
