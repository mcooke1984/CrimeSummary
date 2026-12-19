using CrimeSummary.Web.Models;

namespace CrimeSummary.Web.Clients;

/// <summary>Turns a UK postcode into coordinates (postcodes.io). Tests replace this with a fake.</summary>
public interface IPostcodeClient
{
    /// <summary>Coordinates for the postcode, or null if the postcode does not exist.</summary>
    Task<Coordinates?> LookupAsync(string postcode, CancellationToken cancellationToken = default);
}