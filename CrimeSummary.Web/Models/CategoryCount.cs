namespace CrimeSummary.Web.Models;

/// <summary>One row of the summary: a crime category and how many crimes it holds.</summary>
/// <param name="Category">The API's slug, e.g. "anti-social-behaviour".</param>
/// <param name="Label">A readable name, e.g. "Anti-social behaviour".</param>
/// <param name="Count">Number of crimes in this category.</param>
/// <param name="Share">Percentage of all crimes in the search, rounded to one decimal place.</param>
public sealed record CategoryCount(string Category, string Label, int Count, double Share);