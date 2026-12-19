using CrimeSummary.Tests.Fakes;
using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Models;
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

    [Fact]
    public async Task Searching_by_coordinates_shows_the_summary_table()
    {
        var (http, police, _) = CreateClient();
        police.Crimes = FakePoliceCrimeClient.CrimesOf(("burglary", 2), ("shoplifting", 3));

        var html = await http.GetStringAsync("/?Mode=coordinates&Latitude=51.44237&Longitude=-2.49810&Month=2025-01");

        Assert.Contains("data-testid=\"total\">5<", html);
        Assert.Contains("Shoplifting", html);
        Assert.Contains("Burglary", html);
        Assert.Equal(51.44237, police.LastLatitude);
        Assert.Equal(-2.4981, police.LastLongitude);
        Assert.Equal("2025-01", police.LastMonth);
    }

    [Fact]
    public async Task Searching_by_postcode_looks_up_the_coordinates_first()
    {
        var (http, police, postcodes) = CreateClient();
        postcodes.Result = new Coordinates(51.45, -2.58);
        police.Crimes = FakePoliceCrimeClient.CrimesOf(("drugs", 1));

        var html = await http.GetStringAsync("/?Mode=postcode&Postcode=BS1+4DJ&Month=2025-01");

        Assert.Equal("BS1 4DJ", postcodes.LastPostcode);
        Assert.Equal(51.45, police.LastLatitude);
        Assert.Contains("Drugs", html);
    }

    [Fact]
    public async Task Unknown_postcode_shows_an_error_and_does_not_query_police_data()
    {
        var (http, police, postcodes) = CreateClient();
        postcodes.Result = null;

        var html = await http.GetStringAsync("/?Mode=postcode&Postcode=ZZ99+9ZZ&Month=2025-01");

        Assert.Contains("could not find that postcode", html);
        Assert.Equal(0, police.CrimeCalls);
    }

    [Fact]
    public async Task A_postcode_that_is_clearly_not_one_is_rejected_before_any_lookup()
    {
        var (http, police, postcodes) = CreateClient();

        var html = await http.GetStringAsync("/?Mode=postcode&Postcode=hello&Month=2025-01");

        Assert.Contains("valid UK postcode", html);
        Assert.Null(postcodes.LastPostcode);
        Assert.Equal(0, police.CrimeCalls);
    }

    [Fact]
    public async Task Invalid_coordinates_show_errors_and_do_not_call_the_api()
    {
        var (http, police, _) = CreateClient();

        var html = await http.GetStringAsync("/?Mode=coordinates&Latitude=95&Longitude=-2.5&Month=2025-01");

        Assert.Contains("data-testid=\"errors\"", html);
        Assert.Contains("Latitude must be between", html);
        Assert.Equal(0, police.CrimeCalls);
    }

    [Fact]
    public async Task Non_numeric_coordinates_give_a_friendly_error()
    {
        var (http, police, _) = CreateClient();

        var html = await http.GetStringAsync("/?Mode=coordinates&Latitude=abc&Longitude=-2.5&Month=2025-01");

        Assert.Contains("Latitude must be a number", html);
        Assert.Equal(0, police.CrimeCalls);
    }

    [Fact]
    public async Task A_month_outside_the_allowed_window_is_rejected()
    {
        var (http, police, _) = CreateClient();

        var html = await http.GetStringAsync("/?Mode=coordinates&Latitude=51.4&Longitude=-2.5&Month=2020-01");

        Assert.Contains("last 12 months", html);
        Assert.Equal(0, police.CrimeCalls);
    }

    [Fact]
    public async Task A_month_with_no_crimes_shows_a_friendly_empty_state()
    {
        var (http, police, _) = CreateClient();
        police.Crimes = new List<PoliceCrime>();

        var html = await http.GetStringAsync("/?Mode=coordinates&Latitude=51.4&Longitude=-2.5&Month=2025-01");

        Assert.Contains("data-testid=\"empty\"", html);
        Assert.DoesNotContain("<table", html);
    }

    [Fact]
    public async Task A_failing_police_service_shows_its_message_instead_of_a_crash()
    {
        var (http, police, _) = CreateClient();
        police.CrimesError = new CrimeLookupException("The police data service is busy right now.");

        var response = await http.GetAsync("/?Mode=coordinates&Latitude=51.4&Longitude=-2.5&Month=2025-01");
        var html = await response.Content.ReadAsStringAsync();

        Assert.True(response.IsSuccessStatusCode);
        Assert.Contains("The police data service is busy right now.", html);
    }
}