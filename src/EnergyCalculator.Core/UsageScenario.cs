namespace EnergyCalculator.Core;

/// <summary>
/// A single named usage profile used as a comparison scenario.
/// </summary>
public sealed class UsageScenario
{
    /// <summary>
    /// Creates a named scenario around a validated usage profile.
    /// </summary>
    /// <param name="name">The non-whitespace scenario name shown in output.</param>
    /// <param name="profile">The half-hourly usage profile for the scenario.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/> is null, empty, or whitespace only.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="profile"/> is null.
    /// </exception>
    public UsageScenario(string name, UsageProfile profile)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(profile);
        Name = name;
        Profile = profile;
    }

    /// <summary>The scenario name shown in the comparison output.</summary>
    public string Name { get; }

    /// <summary>The half-hourly usage profile for this scenario.</summary>
    public UsageProfile Profile { get; }
}
