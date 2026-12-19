using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Services;
using CrimeSummary.Web.Validation;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CrimeSummary.Tests.Integration;

public class AppStartupTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AppStartupTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public void Our_services_are_registered()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;

        Assert.NotNull(services.GetRequiredService<IPoliceCrimeClient>());
        Assert.NotNull(services.GetRequiredService<IPostcodeClient>());
        Assert.NotNull(services.GetRequiredService<CrimeSearchValidator>());
        Assert.NotNull(services.GetRequiredService<CrimeSummaryService>());
    }
}
