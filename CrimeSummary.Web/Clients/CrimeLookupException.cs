namespace CrimeSummary.Web.Clients;

/// <summary>
/// Thrown when an external service (police data or postcode lookup) cannot give us an answer.
/// The message is written for the end user and is shown on the page as it is.
/// </summary>
public sealed class CrimeLookupException : Exception
{
    public CrimeLookupException(string message) : base(message)
    {
    }
}
