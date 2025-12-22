using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class InputGroupCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void InputGroupCustomTag_RendersBasicInputGroup()
    {
        var tagHelper = new InputGroupCustomTagHelper();
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("div", output.TagName);
        Assert.Contains("input-group", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void InputGroupCustomTag_AppliesSmallSize()
    {
        var tagHelper = new InputGroupCustomTagHelper { Size = Enums.BootstrapSize.Small };
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("input-group-sm", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void InputGroupCustomTag_AppliesLargeSize()
    {
        var tagHelper = new InputGroupCustomTagHelper { Size = Enums.BootstrapSize.Large };
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("input-group-lg", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void InputGroupCustomTag_DoesNotApplyDefaultSize()
    {
        var tagHelper = new InputGroupCustomTagHelper { Size = Enums.BootstrapSize.Default };
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.DoesNotContain("input-group-sm", classes);
        Assert.DoesNotContain("input-group-lg", classes);
    }

    [Fact]
    public void InputGroupCustomTag_SetsCustomId()
    {
        var tagHelper = new InputGroupCustomTagHelper { Id = "customInputGroup" };
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customInputGroup", output.Attributes["id"].Value);
    }

    [Fact]
    public void InputGroupCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new InputGroupCustomTagHelper();
        var output = CreateTagHelperOutput("input-group");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("input-group", classes);
    }

    [Fact]
    public void InputGroupCustomTag_WithSizeAndId()
    {
        var tagHelper = new InputGroupCustomTagHelper
        {
            Size = Enums.BootstrapSize.Small,
            Id = "myInputGroup",
        };
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("input-group", GetAttributeValue(output, "class"));
        Assert.Contains("input-group-sm", GetAttributeValue(output, "class"));
        Assert.Equal("myInputGroup", output.Attributes["id"].Value);
    }

    [Fact]
    public void InputGroupCustomTag_RendersStartAndEndTag()
    {
        var tagHelper = new InputGroupCustomTagHelper();
        var output = CreateTagHelperOutput("input-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal(TagMode.StartTagAndEndTag, output.TagMode);
    }

    [Fact]
    public void InputGroupCustomTag_DefaultSizeIsDefault()
    {
        var tagHelper = new InputGroupCustomTagHelper();
        Assert.Equal(Enums.BootstrapSize.Default, tagHelper.Size);
    }

    [Fact]
    public void InputGroupCustomTag_IdIsNullByDefault()
    {
        var tagHelper = new InputGroupCustomTagHelper();
        Assert.Null(tagHelper.Id);
    }
}
