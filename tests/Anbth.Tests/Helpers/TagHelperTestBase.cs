using Microsoft.AspNetCore.Razor.TagHelpers;
using Moq;

namespace Anbth.Tests.Helpers;

/// <summary>
/// Base class for tag helper tests providing common setup and utilities.
/// </summary>
public abstract class TagHelperTestBase
{
    protected TagHelperContext CreateTagHelperContext(
        string tagName = "div",
        TagHelperAttributeList? attributes = null
    )
    {
        return new TagHelperContext(
            tagName: tagName,
            allAttributes: attributes ?? new TagHelperAttributeList(),
            items: new Dictionary<object, object>(),
            uniqueId: Guid.NewGuid().ToString("N")
        );
    }

    protected TagHelperOutput CreateTagHelperOutput(
        string tagName,
        TagHelperAttributeList? attributes = null
    )
    {
        var output = new TagHelperOutput(
            tagName: tagName,
            attributes: attributes ?? new TagHelperAttributeList(),
            getChildContentAsync: (useCachedResult, encoder) =>
            {
                var tagHelperContent = new DefaultTagHelperContent();
                return Task.FromResult<TagHelperContent>(tagHelperContent);
            }
        );

        return output;
    }

    protected string GetAttributeValue(TagHelperOutput output, string attributeName)
    {
        var attribute = output.Attributes.FirstOrDefault(a => a.Name == attributeName);
        return attribute?.Value?.ToString() ?? string.Empty;
    }

    protected bool HasClass(TagHelperOutput output, string className)
    {
        var classValue = GetAttributeValue(output, "class");
        var classes = classValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return classes.Contains(className);
    }

    protected IEnumerable<string> GetClasses(TagHelperOutput output)
    {
        var classValue = GetAttributeValue(output, "class");
        return classValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
