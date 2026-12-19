using CrimeSummary.Tests.Fakes;
using CrimeSummary.Web.Clients;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CrimeSummary.Tests.Integration;

/// <summary>
/// Runs the real app in memory (routing, model binding, Razor rendering) with the two
/// network clients swapped for fakes, so no test touches the internet.
/// </summary>
public class IndexPageTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public IndexPageTests(WebApplicationFactory<Program> factory) => _factory = factory;

    private (HttpClient Http, FakePoliceCrimeClient Police, FakePostcodeClient Postcodes) CreateClient()
    {
        var police = new FakePoliceCrimeClient();
        var postcodes = new FakePostcodeClient();

        var http = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPoliceCrimeClient>();
                services.RemoveAll<IPostcodeClient>();
                services.AddSingleton<IPoliceCrimeClient>(police);
                services.AddSingleton<IPostcodeClient>(postcodes);
            })).CreateClient();

        return (http, police, postcodes);
    }

    [Fact]
    public async Task Opening_the_page_shows_the_form_with_twelve_months()
    {
        var (http, _, _) = CreateClient();

        var html = await http.GetStringAsync("/");

        Assert.Contains("Show summary", html);
        Assert.Contains("January 2025", html);
        Assert.Contains("February 2024", html);
        Assert.DoesNotContain("January 2024", html);
        Assert.DoesNotContain("id=\"results\"", html);
    }

    [Fact]
    public async Task If_the_latest_month_cannot_be_found_the_page_shows_why_instead_of_crashing()
    {
        var (http, police, _) = CreateClient();
        police.LatestMonthError = new CrimeLookupException("The police data service is busy right now.");

        var response = await http.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.True(response.IsSuccessStatusCode);
        Assert.Contains("The police data service is busy right now.", html);
        Assert.DoesNotContain("Show summary", html);
    }
}