using System.Net;
using CrimeSummary.Web.Models;

namespace CrimeSummary.Web.Clients;

/// <summary>Talks to https://api.postcodes.io/ (base address is configured in Program.cs).</summary>
public sealed class PostcodeClient(HttpClient http) : IPostcodeClient
{
    private const string ServiceName = "postcode service";

    public async Task<Coordinates?> LookupAsync(string postcode, CancellationToken cancellationToken = default)
    {
        // postcodes.io accepts postcodes with or without the space, in any case.
        var url = $"postcodes/{Uri.EscapeDataString(postcode.Replace(" ", string.Empty))}";

        using var response = await ApiCall.GetAsync(http, url, ServiceName, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new CrimeLookupException(
                $"The postcode service returned an error ({(int)response.StatusCode}). Please try again later.");
        }

        var payload = await ApiCall.ReadJsonAsync<PostcodeResponse>(response, ServiceName, cancellationToken);

        // Some valid postcodes have no coordinates; treat those like "not found".
        return payload?.Result is { Latitude: { } latitude, Longitude: { } longitude }
            ? new Coordinates(latitude, longitude)
            : null;
    }
}

internal sealed record PostcodeResponse(PostcodeResult? Result);

internal sealed record PostcodeResult(double? Latitude, double? Longitude);
