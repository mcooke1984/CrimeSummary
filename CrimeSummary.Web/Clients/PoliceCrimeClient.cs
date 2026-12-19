using System.Globalization;
using System.Net;
using CrimeSummary.Web.Models;

namespace CrimeSummary.Web.Clients;

/// <summary>Talks to https://data.police.uk/api/ (base address is configured in Program.cs).</summary>
public sealed class PoliceCrimeClient(HttpClient http) : IPoliceCrimeClient
{
    private const string ServiceName = "police data service";

    public async Task<DateOnly> GetLatestMonthAsync(CancellationToken cancellationToken = default)
    {
        using var response = await ApiCall.GetAsync(http, "crime-last-updated", ServiceName, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw ToException(response.StatusCode);
        }

        var payload = await ApiCall.ReadJsonAsync<LastUpdatedResponse>(response, ServiceName, cancellationToken);

        if (payload?.Date is { } text
            && DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return new DateOnly(parsed.Year, parsed.Month, 1);
        }

        throw new CrimeLookupException("Could not work out the latest month of police data.");
    }

    public async Task<IReadOnlyList<PoliceCrime>> GetCrimesAsync(
        double latitude, double longitude, string month, CancellationToken cancellationToken = default)
    {
        var url = $"crimes-street/all-crime?lat={Format(latitude)}&lng={Format(longitude)}&date={Uri.EscapeDataString(month)}";

        using var response = await ApiCall.GetAsync(http, url, ServiceName, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw ToException(response.StatusCode);
        }

        var crimes = await ApiCall.ReadJsonAsync<List<PoliceCrime>>(response, ServiceName, cancellationToken);
        return crimes ?? new List<PoliceCrime>();
    }

    // Always use a dot as the decimal separator, whatever the machine's culture is.
    private static string Format(double value) =>
        value.ToString("0.#######", CultureInfo.InvariantCulture);

    private static CrimeLookupException ToException(HttpStatusCode status) => status switch
    {
        HttpStatusCode.ServiceUnavailable => new CrimeLookupException(
            "The police data service could not return this search. This happens when an area has more than 10,000 crimes, " +
            "or when the service is temporarily unavailable. Try a different location or month."),
        HttpStatusCode.TooManyRequests => new CrimeLookupException(
            "The police data service is busy right now. Please try again in a moment."),
        HttpStatusCode.NotFound => new CrimeLookupException(
            "The police data service has no data for that request."),
        _ => new CrimeLookupException(
            $"The police data service returned an error ({(int)status}). Please try again later."),
    };
}

internal sealed record LastUpdatedResponse(string? Date);