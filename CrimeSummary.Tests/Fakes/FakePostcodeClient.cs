using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Models;

namespace CrimeSummary.Tests.Fakes;

public sealed class FakePostcodeClient : IPostcodeClient
{
    /// <summary>What a known postcode resolves to. Set to null to simulate "not found".</summary>
    public Coordinates? Result { get; set; } = new(51.44237, -2.49810);

    public string? LastPostcode { get; private set; }

    public Task<Coordinates?> LookupAsync(string postcode, CancellationToken cancellationToken = default)
    {
        LastPostcode = postcode;
        return Task.FromResult(Result);
    }
}