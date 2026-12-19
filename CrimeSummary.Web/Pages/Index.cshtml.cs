using System.Globalization;
using CrimeSummary.Web.Clients;
using CrimeSummary.Web.Models;
using CrimeSummary.Web.Services;
using CrimeSummary.Web.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrimeSummary.Web.Pages;

/// <summary>
/// The one page. It is deliberately thin: it reads the form, asks the validator and the
/// services to do the work, and exposes the outcome for the view to render.
/// The form uses GET, so every result has a shareable URL.
/// </summary>
public class IndexModel(
    IPoliceCrimeClient policeClient,
    IPostcodeClient postcodeClient,
    CrimeSearchValidator validator,
    CrimeSummaryService summaryService) : PageModel
{
    public const string PostcodeMode = "postcode";
    public const string CoordinatesMode = "coordinates";

    // Form values are bound as text so we control parsing (always with a dot as the decimal separator).
    [BindProperty(SupportsGet = true)] public string? Mode { get; set; }
    [BindProperty(SupportsGet = true)] public string? Postcode { get; set; }
    [BindProperty(SupportsGet = true)] public string? Latitude { get; set; }
    [BindProperty(SupportsGet = true)] public string? Longitude { get; set; }
    [BindProperty(SupportsGet = true)] public string? Month { get; set; }

    public IReadOnlyList<MonthOption> MonthOptions { get; private set; } = new List<MonthOption>();

    public List<string> Errors { get; } = new();

    public CrimeSummaryResult? Summary { get; private set; }

    public string SelectedMonthLabel =>
        MonthOptions.FirstOrDefault(option => option.Value == Month)?.Label ?? Month ?? string.Empty;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        DateOnly latestMonth;
        try
        {
            latestMonth = await policeClient.GetLatestMonthAsync(cancellationToken);
        }
        catch (CrimeLookupException ex)
        {
            Errors.Add(ex.Message);
            return;
        }

        MonthOptions = BuildMonthOptions(latestMonth);

        // No Mode in the URL means the form has not been submitted yet: show it with defaults.
        if (Mode is null)
        {
            Mode = PostcodeMode;
            Month = MonthOptions[0].Value;
            return;
        }

        // Step 18: run the search here.
    }

    /// <summary>Width of a row's bar: relative to the biggest category, as a CSS-safe number.</summary>
    public string BarWidth(CategoryCount row, int maxCount) =>
        (100.0 * row.Count / maxCount).ToString("0.#", CultureInfo.InvariantCulture);

    private static List<MonthOption> BuildMonthOptions(DateOnly latestMonth)
    {
        var first = new DateOnly(latestMonth.Year, latestMonth.Month, 1);

        return Enumerable.Range(0, CrimeSearchValidator.MonthsAvailable)
            .Select(offset => first.AddMonths(-offset))
            .Select(month => new MonthOption(
                month.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                month.ToString("MMMM yyyy", CultureInfo.InvariantCulture)))
            .ToList();
    }
}
