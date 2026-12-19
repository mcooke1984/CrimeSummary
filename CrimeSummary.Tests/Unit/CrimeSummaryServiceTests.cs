using CrimeSummary.Web.Models;
using CrimeSummary.Web.Services;

namespace CrimeSummary.Tests.Unit;

public class CrimeSummaryServiceTests
{
    private static List<PoliceCrime> CrimesOf(params (string Category, int Count)[] groups) =>
        groups.SelectMany(group => Enumerable.Repeat(new PoliceCrime(group.Category), group.Count)).ToList();

    [Fact]
    public void Crimes_are_grouped_by_category_with_counts()
    {
        var crimes = CrimesOf(("burglary", 2), ("shoplifting", 3));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal(5, result.Total);
        Assert.Equal(2, result.Categories.Count);
        Assert.Equal(3, result.Categories.Single(c => c.Category == "shoplifting").Count);
        Assert.Equal(2, result.Categories.Single(c => c.Category == "burglary").Count);
    }

    [Fact]
    public void Categories_are_sorted_highest_count_first()
    {
        var crimes = CrimesOf(("burglary", 1), ("drugs", 5), ("robbery", 3));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal(new[] { "drugs", "robbery", "burglary" }, result.Categories.Select(c => c.Category));
    }

    [Fact]
    public void Ties_are_broken_alphabetically()
    {
        var crimes = CrimesOf(("shoplifting", 2), ("burglary", 2));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal(new[] { "burglary", "shoplifting" }, result.Categories.Select(c => c.Category));
    }

    [Fact]
    public void No_crimes_gives_an_empty_summary_not_an_error()
    {
        var result = CrimeSummaryService.Summarise(new List<PoliceCrime>(), 51.4, -2.5, "2025-01");

        Assert.Equal(0, result.Total);
        Assert.Empty(result.Categories);
    }

    [Fact]
    public void Share_is_a_percentage_of_the_total_rounded_to_one_decimal()
    {
        var crimes = CrimesOf(("burglary", 1), ("drugs", 2));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal(66.7, result.Categories.Single(c => c.Category == "drugs").Share);
        Assert.Equal(33.3, result.Categories.Single(c => c.Category == "burglary").Share);
    }

    [Fact]
    public void A_single_category_has_a_share_of_100()
    {
        var crimes = CrimesOf(("drugs", 4));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal(100.0, result.Categories.Single().Share);
    }

    [Fact]
    public void Each_row_carries_a_readable_label()
    {
        var crimes = CrimesOf(("anti-social-behaviour", 2));

        var result = CrimeSummaryService.Summarise(crimes, 51.4, -2.5, "2025-01");

        Assert.Equal("Anti-social behaviour", result.Categories.Single().Label);
    }
}
