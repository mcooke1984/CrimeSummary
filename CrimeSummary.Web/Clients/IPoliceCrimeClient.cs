using CrimeSummary.Web.Models;

namespace CrimeSummary.Web.Clients;

/// <summary>The police data service (data.police.uk). Tests replace this with a fake.</summary>
public interface IPoliceCrimeClient
{
    /// <summary>The most recent month for which crime data is available (day is always 1).</summary>
    Task<DateOnly> GetLatestMonthAsync(CancellationToken cancellationToken = default);

    /// <summary>All street-level crimes within one mile of the point, for a month in "yyyy-MM" format.</summary>
    Task<IReadOnlyList<PoliceCrime>> GetCrimesAsync(
        double latitude, double longitude, string month, CancellationToken cancellationToken = default);
}
