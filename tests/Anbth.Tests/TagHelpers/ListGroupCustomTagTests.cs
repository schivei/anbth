using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class ListGroupCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void ListGroupCustomTag_RendersBasicListGroupAsUl()
    {
        var tagHelper = new ListGroupCustomTagHelper();
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("ul", output.TagName);
        Assert.Contains("list-group", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ListGroupCustomTag_RendersAsOlWhenNumbered()
    {
        var tagHelper = new ListGroupCustomTagHelper { Numbered = true };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("ol", output.TagName);
        Assert.Contains("list-group-numbered", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ListGroupCustomTag_AppliesFlush()
    {
        var tagHelper = new ListGroupCustomTagHelper { Flush = true };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("list-group-flush", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ListGroupCustomTag_AppliesHorizontalTrue()
    {
        var tagHelper = new ListGroupCustomTagHelper { Horizontal = "true" };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("list-group-horizontal", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ListGroupCustomTag_AppliesHorizontalWithBreakpoint()
    {
        var tagHelper = new ListGroupCustomTagHelper { Horizontal = "md" };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("list-group-horizontal-md", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void ListGroupCustomTag_CombinesFlushAndHorizontal()
    {
        var tagHelper = new ListGroupCustomTagHelper { Flush = true, Horizontal = "lg" };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("list-group-flush", classes);
        Assert.Contains("list-group-horizontal-lg", classes);
    }

    [Fact]
    public void ListGroupCustomTag_SetsCustomId()
    {
        var tagHelper = new ListGroupCustomTagHelper { Id = "customListGroup" };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customListGroup", output.Attributes["id"].Value);
    }

    [Fact]
    public void ListGroupCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new ListGroupCustomTagHelper();
        var output = CreateTagHelperOutput("list-group");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("list-group", classes);
    }

    [Fact]
    public void ListGroupCustomTag_CombinesAllFeatures()
    {
        var tagHelper = new ListGroupCustomTagHelper
        {
            Flush = true,
            Horizontal = "sm",
            Numbered = true,
            Id = "myList",
        };
        var output = CreateTagHelperOutput("list-group");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("ol", output.TagName);
        var classes = GetAttributeValue(output, "class");
        Assert.Contains("list-group", classes);
        Assert.Contains("list-group-flush", classes);
        Assert.Contains("list-group-horizontal-sm", classes);
        Assert.Contains("list-group-numbered", classes);
        Assert.Equal("myList", output.Attributes["id"].Value);
    }

    [Fact]
    public void ListGroupCustomTag_DefaultsAreCorrect()
    {
        var tagHelper = new ListGroupCustomTagHelper();
        Assert.False(tagHelper.Flush);
        Assert.Null(tagHelper.Horizontal);
        Assert.False(tagHelper.Numbered);
        Assert.Null(tagHelper.Id);
    }
}
