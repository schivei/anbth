using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class ButtonGroupCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void ButtonGroupCustomTag_RendersBasicButtonGroup()
    {
        var tagHelper = new ButtonGroupCustomTagHelper();
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("div", output.TagName);
        Assert.Contains("btn-group", GetAttributeValue(output, "class"));
        Assert.Equal("group", output.Attributes["role"].Value);
        Assert.Equal("Button group", output.Attributes["aria-label"].Value);
    }

    [Fact]
    public void ButtonGroupCustomTag_AppliesVertical()
    {
        var tagHelper = new ButtonGroupCustomTagHelper { Vertical = true };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("btn-group-vertical", GetAttributeValue(output, "class"));
        Assert.DoesNotContain("btn-group-horizontal", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ButtonGroupCustomTag_AppliesToolbar()
    {
        var tagHelper = new ButtonGroupCustomTagHelper { Toolbar = true };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("btn-toolbar", GetAttributeValue(output, "class"));
        Assert.DoesNotContain("btn-group", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ButtonGroupCustomTag_AppliesSmallSize()
    {
        var tagHelper = new ButtonGroupCustomTagHelper { Size = Enums.BootstrapSize.Small };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("btn-group-sm", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ButtonGroupCustomTag_AppliesLargeSize()
    {
        var tagHelper = new ButtonGroupCustomTagHelper { Size = Enums.BootstrapSize.Large };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("btn-group-lg", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ButtonGroupCustomTag_ToolbarDoesNotApplySize()
    {
        var tagHelper = new ButtonGroupCustomTagHelper
        {
            Toolbar = true,
            Size = Enums.BootstrapSize.Large,
        };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.DoesNotContain("btn-group-lg", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ButtonGroupCustomTag_SetsCustomId()
    {
        var tagHelper = new ButtonGroupCustomTagHelper { Id = "customBtnGroup" };
        var output = CreateTagHelperOutput("button-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customBtnGroup", output.Attributes["id"].Value);
    }

    [Fact]
    public void ButtonGroupCustomTag_PreservesExistingAriaLabel()
    {
        var tagHelper = new ButtonGroupCustomTagHelper();
        var output = CreateTagHelperOutput("button-group");
        output.Attributes.SetAttribute("aria-label", "My custom label");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("My custom label", output.Attributes["aria-label"].Value);
    }

    [Fact]
    public void ButtonGroupCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new ButtonGroupCustomTagHelper();
        var output = CreateTagHelperOutput("button-group");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("btn-group", classes);
    }

    [Fact]
    public void ButtonGroupCustomTag_DefaultsAreCorrect()
    {
        var tagHelper = new ButtonGroupCustomTagHelper();
        Assert.Equal(Enums.BootstrapSize.Default, tagHelper.Size);
        Assert.False(tagHelper.Vertical);
        Assert.False(tagHelper.Toolbar);
        Assert.Null(tagHelper.Id);
    }
}
