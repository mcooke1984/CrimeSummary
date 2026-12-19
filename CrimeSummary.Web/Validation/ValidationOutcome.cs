namespace CrimeSummary.Web.Validation;

/// <summary>The result of validating some input: a list of user-readable problems (empty when valid).</summary>
public sealed record ValidationOutcome(IReadOnlyList<string> Errors)
{
    public bool IsValid => Errors.Count == 0;

    public static ValidationOutcome Success { get; } = new(new List<string>());
}
