using System.Text.Json;

namespace CrimeSummary.Web.Clients;

/// <summary>Shared HTTP plumbing for the clients: turns network failures into friendly exceptions.</summary>
internal static class ApiCall
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task<HttpResponseMessage> GetAsync(
        HttpClient http, string url, string serviceName, CancellationToken cancellationToken)
    {
        try
        {
            return await http.GetAsync(url, cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new CrimeLookupException($"Could not reach the {serviceName}. Check your connection and try again.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient reports its own timeout as a cancellation we did not ask for.
            throw new CrimeLookupException($"The {serviceName} took too long to respond. Please try again.");
        }
    }

    public static async Task<T?> ReadJsonAsync<T>(
        HttpResponseMessage response, string serviceName, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        }
        catch (JsonException)
        {
            throw new CrimeLookupException($"The {serviceName} sent a response we could not read.");
        }
    }
}