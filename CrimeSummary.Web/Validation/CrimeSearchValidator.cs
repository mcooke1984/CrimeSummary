using System.Globalization;
using System.Text.RegularExpressions;

namespace CrimeSummary.Web.Validation;

public sealed class CrimeSearchValidator
{
    /// <summary>How many months, including the latest one, a user may choose from.</summary>
    public const int MonthsAvailable = 12;

    // A rough bounding box around the UK. It is only an early warning for obviously
    // wrong input (e.g. New York); it also admits some sea and a little of France.
    private const double MinUkLatitude = 49.8;
    private const double MaxUkLatitude = 60.9;
    private const double MinUkLongitude = -8.7;
    private const double MaxUkLongitude = 1.8;

    // [0-9] rather than \d, because \d also matches non-ASCII digits in .NET.
    private static readonly Regex MonthPattern =
        new(@"^[0-9]{4}-[0-9]{2}$", RegexOptions.CultureInvariant);

    // A common UK postcode shape (e.g. BS1 4DJ, SW1A 1AA). postcodes.io does the real check.
    private static readonly Regex PostcodePattern =
        new(@"^[A-Z]{1,2}[0-9][A-Z0-9]?\s*[0-9][A-Z]{2}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public ValidationOutcome Validate(double? latitude, double? longitude, string? month, DateOnly latestAvailableMonth)
    {
        var errors = new List<string>();

        var latitudeOk = CheckRange(latitude, -90, 90, "Latitude", errors);
        var longitudeOk = CheckRange(longitude, -180, 180, "Longitude", errors);

        if (latitudeOk && longitudeOk
            && latitude is double lat
            && longitude is double lng
            && !IsInsideUk(lat, lng))
        {
            errors.Add("That location is outside the UK. Enter a UK latitude and longitude.");
        }

        CheckMonth(month, latestAvailableMonth, errors);

        return new ValidationOutcome(errors);
    }

    public ValidationOutcome ValidatePostcode(string? postcode)
    {
        if (string.IsNullOrWhiteSpace(postcode))
        {
            return new ValidationOutcome(new List<string> { "Postcode is required." });
        }

        return PostcodePattern.IsMatch(postcode.Trim())
            ? ValidationOutcome.Success
            : new ValidationOutcome(new List<string> { "That doesn't look like a valid UK postcode, for example BS1 4DJ." });
    }

    private static bool CheckRange(double? value, double min, double max, string name, List<string> errors)
    {
        if (value is null)
        {
            errors.Add($"{name} is required.");
            return false;
        }

        var number = value.Value;
        if (double.IsNaN(number) || number < min || number > max)
        {
            errors.Add($"{name} must be between {min} and {max}.");
            return false;
        }

        return true;
    }

    private static bool IsInsideUk(double latitude, double longitude) =>
        latitude >= MinUkLatitude && latitude <= MaxUkLatitude
        && longitude >= MinUkLongitude && longitude <= MaxUkLongitude;

    private static void CheckMonth(string? month, DateOnly latestAvailableMonth, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            errors.Add("Month is required.");
            return;
        }

        if (!MonthPattern.IsMatch(month)
            || !DateOnly.TryParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            errors.Add("Month must be in the format yyyy-MM, for example 2025-01.");
            return;
        }

        var latest = new DateOnly(latestAvailableMonth.Year, latestAvailableMonth.Month, 1);
        var earliest = latest.AddMonths(-(MonthsAvailable - 1));

        if (parsed > latest)
        {
            errors.Add($"That month isn't available yet. The latest month is {Describe(latest)}.");
        }
        else if (parsed < earliest)
        {
            errors.Add($"Data is only offered for the last {MonthsAvailable} months, from {Describe(earliest)} to {Describe(latest)}.");
        }
    }

    private static string Describe(DateOnly month) =>
        month.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
}