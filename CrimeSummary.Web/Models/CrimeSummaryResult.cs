namespace CrimeSummary.Web.Models;

/// <summary>The result of one search: totals and the per-category breakdown, highest count first.</summary>
public sealed record CrimeSummaryResult(
    string Month,
    double Latitude,
    double Longitude,
    int Total,
    IReadOnlyList<CategoryCount> Categories);
