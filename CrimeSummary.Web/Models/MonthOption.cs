namespace CrimeSummary.Web.Models;

/// <summary>An entry in the month drop-down, e.g. Value "2025-01", Label "January 2025".</summary>
public sealed record MonthOption(string Value, string Label);