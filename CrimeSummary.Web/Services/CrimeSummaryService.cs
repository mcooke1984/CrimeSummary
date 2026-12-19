using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Models;

namespace CrimeSummary.Web.Services;

public sealed class CrimeSummaryService(IPoliceCrimeClient client)
{
    public async Task<CrimeSummaryResult> GetSummaryAsync(
        double latitude, double longitude, string month, CancellationToken cancellationToken = default)
    {
        var crimes = await client.GetCrimesAsync(latitude, longitude, month, cancellationToken);
        return Summarise(crimes, latitude, longitude, month);
    }

    /// <summary>
    /// The pure part: groups by category, counts, and sorts highest count first
    /// (ties broken alphabetically).
    /// </summary>
    public static CrimeSummaryResult Summarise(
        IReadOnlyCollection<PoliceCrime> crimes, double latitude, double longitude, string month)
    {
        var total = crimes.Count;

        var categories = crimes
            .GroupBy(crime => crime.Category)
            .Select(group => new CategoryCount(
                Category: group.Key,
                Label: CategoryLabels.For(group.Key),
                Count: group.Count(),
                Share: Math.Round(100.0 * group.Count() / total, 1)))
            .OrderByDescending(row => row.Count)
            .ThenBy(row => row.Label, StringComparer.Ordinal)
            .ToList();

        return new CrimeSummaryResult(month, latitude, longitude, total, categories);
    }
}