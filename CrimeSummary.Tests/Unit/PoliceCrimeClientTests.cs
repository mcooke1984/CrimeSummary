using System.Net;
using CrimeSummary.Tests.Fakes;
using CrimeSummary.Web.Clients;

namespace CrimeSummary.Tests.Unit;

public class PoliceCrimeClientTests
{
    private static (PoliceCrimeClient Client, StubHttpMessageHandler Handler) Create(
        Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var handler = new StubHttpMessageHandler(respond);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://data.police.uk/api/") };
        return (new PoliceCrimeClient(http), handler);
    }

    [Fact]
    public async Task Crimes_are_read_from_the_json_and_extra_fields_are_ignored()
    {
        var json = """
            [
              { "category": "burglary", "persistent_id": "abc", "month": "2025-01",
                "location": { "latitude": "51.44", "longitude": "-2.49" } },
              { "category": "drugs" }
            ]
            """;
        var (client, _) = Create(_ => StubHttpMessageHandler.Json(json));

        var crimes = await client.GetCrimesAsync(51.44237, -2.4981, "2025-01");

        Assert.Equal(new[] { "burglary", "drugs" }, crimes.Select(c => c.Category));
    }

    [Fact]
    public async Task The_request_url_has_the_location_and_month()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json("[]"));

        await client.GetCrimesAsync(51.44237, -2.4981, "2025-01");

        Assert.Equal(
            "https://data.police.uk/api/crimes-street/all-crime?lat=51.44237&lng=-2.4981&date=2025-01",
            handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task A_503_explains_the_10000_crime_limit()
    {
        var (client, _) = Create(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetCrimesAsync(51.4, -2.5, "2025-01"));

        Assert.Contains("10,000", ex.Message);
    }

    [Fact]
    public async Task A_429_says_the_service_is_busy()
    {
        var (client, _) = Create(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests));

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetCrimesAsync(51.4, -2.5, "2025-01"));

        Assert.Contains("busy", ex.Message);
    }

    [Fact]
    public async Task A_network_failure_becomes_a_friendly_error()
    {
        var (client, _) = Create(_ => throw new HttpRequestException("no network"));

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetCrimesAsync(51.4, -2.5, "2025-01"));

        Assert.Contains("Could not reach", ex.Message);
    }

    [Fact]
    public async Task A_timeout_becomes_a_friendly_error()
    {
        var (client, _) = Create(_ => throw new TaskCanceledException());

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetCrimesAsync(51.4, -2.5, "2025-01"));

        Assert.Contains("too long", ex.Message);
    }

    [Fact]
    public async Task Latest_month_is_read_from_the_date_field()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json("""{ "date": "2026-05-01" }"""));

        var latest = await client.GetLatestMonthAsync();

        Assert.Equal(new DateOnly(2026, 5, 1), latest);
        Assert.Equal("https://data.police.uk/api/crime-last-updated", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task Latest_month_ignores_the_day()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Json("""{ "date": "2026-05-17" }"""));

        var latest = await client.GetLatestMonthAsync();

        Assert.Equal(new DateOnly(2026, 5, 1), latest);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "date": "not a date" }""")]
    public async Task A_missing_or_unreadable_date_is_a_friendly_error(string json)
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Json(json));

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetLatestMonthAsync());

        Assert.Contains("latest month", ex.Message);
    }

    [Fact]
    public async Task A_failing_status_on_the_latest_month_call_is_a_friendly_error()
    {
        var (client, _) = Create(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        await Assert.ThrowsAsync<CrimeLookupException>(() => client.GetLatestMonthAsync());
    }
}