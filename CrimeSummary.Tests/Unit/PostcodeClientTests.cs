using System.Net;
using CrimeSummary.Tests.Fakes;
using CrimeSummary.Web.Clients;

namespace CrimeSummary.Tests.Unit;

public class PostcodeClientTests
{
    private static (PostcodeClient Client, StubHttpMessageHandler Handler) Create(
        Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var handler = new StubHttpMessageHandler(respond);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.postcodes.io/") };
        return (new PostcodeClient(http), handler);
    }

    [Fact]
    public async Task A_known_postcode_gives_its_coordinates()
    {
        var json = """
            { "status": 200,
              "result": { "postcode": "BS1 4DJ", "latitude": 51.4501, "longitude": -2.5812, "country": "England" } }
            """;
        var (client, _) = Create(_ => StubHttpMessageHandler.Json(json));

        var coordinates = await client.LookupAsync("BS1 4DJ");

        Assert.NotNull(coordinates);
        Assert.Equal(51.4501, coordinates.Latitude);
        Assert.Equal(-2.5812, coordinates.Longitude);
    }

    [Fact]
    public async Task The_request_url_has_the_postcode_without_spaces()
    {
        var (client, handler) = Create(_ => StubHttpMessageHandler.Json("""{ "result": { "latitude": 1, "longitude": 1 } }"""));

        await client.LookupAsync("BS1 4DJ");

        Assert.Equal("https://api.postcodes.io/postcodes/BS14DJ", handler.LastRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task An_unknown_postcode_gives_null()
    {
        var (client, _) = Create(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        Assert.Null(await client.LookupAsync("ZZ99 9ZZ"));
    }

    [Fact]
    public async Task A_postcode_with_no_coordinates_gives_null()
    {
        var (client, _) = Create(_ => StubHttpMessageHandler.Json("""{ "result": { "latitude": null, "longitude": null } }"""));

        Assert.Null(await client.LookupAsync("BS1 4DJ"));
    }

    [Fact]
    public async Task A_server_error_becomes_a_friendly_error()
    {
        var (client, _) = Create(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var ex = await Assert.ThrowsAsync<CrimeLookupException>(() => client.LookupAsync("BS1 4DJ"));

        Assert.Contains("postcode service", ex.Message);
    }
}
