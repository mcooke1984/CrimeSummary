using CrimeSummary.Web.Services;

namespace CrimeSummary.Tests.Unit;

public class CategoryLabelsTests
{
    [Theory]
    [InlineData("anti-social-behaviour", "Anti-social behaviour")]
    [InlineData("violent-crime", "Violence and sexual offences")]
    [InlineData("criminal-damage-arson", "Criminal damage and arson")]
    [InlineData("brand-new-category", "Brand new category")]
    [InlineData("", "Unknown")]
    [InlineData(null, "Unknown")]
    public void Category_labels_are_readable(string? slug, string expected)
    {
        Assert.Equal(expected, CategoryLabels.For(slug));
    }
}
