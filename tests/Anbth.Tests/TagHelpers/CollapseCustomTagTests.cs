using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class CollapseCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void CollapseCustomTag_RendersBasicCollapse()
    {
        var tagHelper = new CollapseCustomTagHelper();
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("div", output.TagName);
        Assert.Contains("collapse", GetAttributeValue(output, "class"));
        Assert.True(output.Attributes.ContainsName("id"));
    }

    [Fact]
    public void CollapseCustomTag_AppliesShowClass()
    {
        var tagHelper = new CollapseCustomTagHelper { Show = true };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("show", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CollapseCustomTag_DoesNotApplyShowByDefault()
    {
        var tagHelper = new CollapseCustomTagHelper { Show = false };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.DoesNotContain("show", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CollapseCustomTag_SetsParentDataAttribute()
    {
        var tagHelper = new CollapseCustomTagHelper { Parent = "#accordion" };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("#accordion", output.Attributes["data-bs-parent"].Value);
    }

    [Fact]
    public void CollapseCustomTag_GeneratesIdWhenNotProvided()
    {
        var tagHelper = new CollapseCustomTagHelper();
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        var id = output.Attributes["id"].Value.ToString();
        Assert.NotNull(id);
        Assert.StartsWith("anbth-", id);
    }

    [Fact]
    public void CollapseCustomTag_UsesProvidedId()
    {
        var tagHelper = new CollapseCustomTagHelper { Id = "customCollapse" };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customCollapse", output.Attributes["id"].Value);
    }

    [Fact]
    public void CollapseCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new CollapseCustomTagHelper();
        var output = CreateTagHelperOutput("collapse");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("collapse", classes);
    }

    [Fact]
    public void CollapseCustomTag_CombinesShowAndParent()
    {
        var tagHelper = new CollapseCustomTagHelper { Show = true, Parent = "#myAccordion" };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("show", GetAttributeValue(output, "class"));
        Assert.Equal("#myAccordion", output.Attributes["data-bs-parent"].Value);
    }

    [Fact]
    public void CollapseCustomTag_DoesNotSetParentWhenNull()
    {
        var tagHelper = new CollapseCustomTagHelper { Parent = null };
        var output = CreateTagHelperOutput("collapse");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.False(output.Attributes.ContainsName("data-bs-parent"));
    }

    [Fact]
    public void CollapseCustomTag_DefaultsAreCorrect()
    {
        var tagHelper = new CollapseCustomTagHelper();
        Assert.False(tagHelper.Show);
        Assert.Null(tagHelper.Parent);
        Assert.Null(tagHelper.Id);
    }
}
