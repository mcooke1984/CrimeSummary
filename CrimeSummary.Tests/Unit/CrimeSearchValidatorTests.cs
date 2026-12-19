using CrimeSummary.Web.Validation;

namespace CrimeSummary.Tests.Unit;

public class CrimeSearchValidatorTests
{
    [Fact]
    public void Valid_input_passes()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.44237, -2.49810, "2025-01", new DateOnly(2025, 1, 1));

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(91)]
    [InlineData(-91)]
    [InlineData(double.NaN)]
    public void Latitude_out_of_range_is_invalid(double latitude)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(latitude, -2.5, "2025-01", new DateOnly(2025, 1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Latitude"));
    }

    [Theory]
    [InlineData(181)]
    [InlineData(-181)]
    public void Longitude_out_of_range_is_invalid(double longitude)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, longitude, "2025-01", new DateOnly(2025, 1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Longitude"));
    }

    [Fact]
    public void Missing_latitude_is_required()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(null, -2.5, "2025-01", new DateOnly(2025, 1, 1));

        Assert.Contains(result.Errors, e => e.Contains("Latitude") && e.Contains("required"));
    }

    [Fact]
    public void Missing_longitude_is_required()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, null, "2025-01", new DateOnly(2025, 1, 1));

        Assert.Contains(result.Errors, e => e.Contains("Longitude") && e.Contains("required"));
    }

    [Theory]
    [InlineData(40.7128, -74.0060)] // New York
    [InlineData(48.8566, 2.3522)]   // Paris
    public void Valid_coordinates_outside_the_UK_are_rejected(double latitude, double longitude)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(latitude, longitude, "2025-01", new DateOnly(2025, 1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("outside the UK"));
    }

    [Theory]
    [InlineData(51.5074, -0.1278)] // London
    [InlineData(60.5, -1.2)]       // Shetland
    [InlineData(54.5973, -5.9301)] // Belfast
    public void Coordinates_inside_the_UK_are_accepted(double latitude, double longitude)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(latitude, longitude, "2025-01", new DateOnly(2025, 1, 1));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("2025-1")]
    [InlineData("January")]
    [InlineData("2025-13")]
    [InlineData("2025-00")]
    [InlineData("01-2025")]
    [InlineData("2025/01")]
    public void Badly_formatted_month_is_invalid(string month)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, -2.5, month, new DateOnly(2025, 1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("yyyy-MM"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Missing_month_is_required(string? month)
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, -2.5, month, new DateOnly(2025, 1, 1));

        Assert.Contains(result.Errors, e => e.Contains("Month") && e.Contains("required"));
    }

    [Fact]
    public void Month_after_the_latest_is_not_available_yet()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, -2.5, "2025-02", new DateOnly(2025, 1, 1));

        Assert.Contains(result.Errors, e => e.Contains("isn't available yet"));
    }

    [Fact]
    public void Eleven_months_before_the_latest_is_still_allowed()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, -2.5, "2024-02", new DateOnly(2025, 1, 1));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Twelve_months_before_the_latest_is_too_old()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(51.4, -2.5, "2024-01", new DateOnly(2025, 1, 1));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("last 12 months"));
    }

    [Fact]
    public void Several_problems_are_all_reported_together()
    {
        var validator = new CrimeSearchValidator();

        var result = validator.Validate(null, 500, "nonsense", new DateOnly(2025, 1, 1));

        Assert.Equal(3, result.Errors.Count);
    }

    [Theory]
    [InlineData("BS1 4DJ")]
    [InlineData("bs14dj")]
    [InlineData("SW1A 1AA")]
    [InlineData("M1 1AE")]
    [InlineData("  TA9 3AA  ")]
    public void Plausible_postcodes_pass(string postcode)
    {
        var validator = new CrimeSearchValidator();

        Assert.True(validator.ValidatePostcode(postcode).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("hello")]
    [InlineData("12345")]
    [InlineData("BS1")]
    public void Implausible_postcodes_fail(string? postcode)
    {
        var validator = new CrimeSearchValidator();

        Assert.False(validator.ValidatePostcode(postcode).IsValid);
    }
}
