namespace CrimeSummary.Web.Models;

/// <summary>
/// One street-level crime as returned by data.police.uk.
/// We only need the category, so that is the only field we read.
/// </summary>
public sealed record PoliceCrime(string Category);
