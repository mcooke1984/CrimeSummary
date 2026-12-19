using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Models;

namespace CrimeSummary.Tests.Fakes;

/// <summary>Hand-written fake: returns what the test sets up and remembers how it was called.</summary>
public sealed class FakePoliceCrimeClient : IPoliceCrimeClient
{
    public DateOnly LatestMonth { get; set; } = new(2025, 1, 1);

    /// <summary>When set, GetLatestMonthAsync throws this.</summary>
    public CrimeLookupException? LatestMonthError { get; set; }

    public List<PoliceCrime> Crimes { get; set; } = new();

    /// <summary>When set, GetCrimesAsync throws this (simulates a 503, timeout, etc.).</summary>
    public CrimeLookupException? CrimesError { get; set; }

    public int CrimeCalls { get; private set; }
    public double? LastLatitude { get; private set; }
    public double? LastLongitude { get; private set; }
    public string? LastMonth { get; private set; }

    public Task<DateOnly> GetLatestMonthAsync(CancellationToken cancellationToken = default)
    {
        if (LatestMonthError is not null)
        {
            throw LatestMonthError;
        }

        return Task.FromResult(LatestMonth);
    }

    public Task<IReadOnlyList<PoliceCrime>> GetCrimesAsync(
        double latitude, double longitude, string month, CancellationToken cancellationToken = default)
    {
        CrimeCalls++;
        LastLatitude = latitude;
        LastLongitude = longitude;
        LastMonth = month;

        if (CrimesError is not null)
        {
            throw CrimesError;
        }

        return Task.FromResult<IReadOnlyList<PoliceCrime>>(Crimes);
    }

    public static List<PoliceCrime> CrimesOf(params (string Category, int Count)[] groups) =>
        groups.SelectMany(group => Enumerable.Repeat(new PoliceCrime(group.Category), group.Count)).ToList();
}