using Anbth.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Xunit;

namespace Anbth.Tests.TagHelpers;

public class CardCustomTagTests : Helpers.TagHelperTestBase
{
    [Fact]
    public void CardCustomTag_RendersBasicCard()
    {
        var tagHelper = new CardCustomTagHelper();
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("div", output.TagName);
        Assert.Contains("card", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_AppliesPrimaryVariant()
    {
        var tagHelper = new CardCustomTagHelper { Variant = Enums.BootstrapVariant.Primary };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("text-bg-primary", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_AppliesTextVariant()
    {
        var tagHelper = new CardCustomTagHelper { TextVariant = Enums.BootstrapVariant.Success };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("text-success", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_AppliesTextAlignCenter()
    {
        var tagHelper = new CardCustomTagHelper { TextAlign = Enums.TextAlignment.Center };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("text-center", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_AppliesTextAlignStart()
    {
        var tagHelper = new CardCustomTagHelper { TextAlign = Enums.TextAlignment.Start };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("text-start", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_AppliesTextAlignEnd()
    {
        var tagHelper = new CardCustomTagHelper { TextAlign = Enums.TextAlignment.End };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Contains("text-end", GetAttributeValue(output, "class"));
    }

    [Fact]
    public void CardCustomTag_CombinesVariantAndTextAlignment()
    {
        var tagHelper = new CardCustomTagHelper
        {
            Variant = Enums.BootstrapVariant.Danger,
            TextAlign = Enums.TextAlignment.Center,
        };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("text-bg-danger", classes);
        Assert.Contains("text-center", classes);
    }

    [Fact]
    public void CardCustomTag_SetsCustomId()
    {
        var tagHelper = new CardCustomTagHelper { Id = "customCard" };
        var output = CreateTagHelperOutput("card");

        tagHelper.Process(CreateTagHelperContext(), output);

        Assert.Equal("customCard", output.Attributes["id"].Value);
    }

    [Fact]
    public void CardCustomTag_PreservesExistingClasses()
    {
        var tagHelper = new CardCustomTagHelper();
        var output = CreateTagHelperOutput("card");
        output.Attributes.SetAttribute("class", "custom-class");

        tagHelper.Process(CreateTagHelperContext(), output);

        var classes = GetAttributeValue(output, "class");
        Assert.Contains("custom-class", classes);
        Assert.Contains("card", classes);
    }

    [Fact]
    public void CardCustomTag_DefaultsAreCorrect()
    {
        var tagHelper = new CardCustomTagHelper();
        Assert.Equal(Enums.BootstrapVariant.None, tagHelper.Variant);
        Assert.Equal(Enums.BootstrapVariant.None, tagHelper.TextVariant);
        Assert.Equal(Enums.TextAlignment.None, tagHelper.TextAlign);
        Assert.Null(tagHelper.Id);
    }
}
