namespace CrimeSummary.Web.Services;

/// <summary>Turns the API's category slugs into readable names.</summary>
public static class CategoryLabels
{
    private static readonly Dictionary<string, string> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["anti-social-behaviour"] = "Anti-social behaviour",
        ["bicycle-theft"] = "Bicycle theft",
        ["burglary"] = "Burglary",
        ["criminal-damage-arson"] = "Criminal damage and arson",
        ["drugs"] = "Drugs",
        ["other-theft"] = "Other theft",
        ["possession-of-weapons"] = "Possession of weapons",
        ["public-order"] = "Public order",
        ["robbery"] = "Robbery",
        ["shoplifting"] = "Shoplifting",
        ["theft-from-the-person"] = "Theft from the person",
        ["vehicle-crime"] = "Vehicle crime",
        ["violent-crime"] = "Violence and sexual offences",
        ["other-crime"] = "Other crime",
    };

    public static string For(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return "Unknown";
        }

        if (Known.TryGetValue(slug, out var label))
        {
            return label;
        }

        // A category we have not seen before: tidy the slug so the page still reads sensibly.
        var text = slug.Replace('-', ' ');
        return char.ToUpperInvariant(text[0]) + text[1..];
    }
}