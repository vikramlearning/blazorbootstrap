namespace BlazorBootstrap;

/// <summary>
/// Defines how an <see cref="AdvancedFilterGroup" /> joins its rules.
/// </summary>
[AddedVersion("4.2.0")]
public enum AdvancedFilterMatch
{
    /// <summary>
    /// A row must match every rule.
    /// </summary>
    All = 0,

    /// <summary>
    /// A row must match at least one rule.
    /// </summary>
    Any = 1,

    /// <summary>
    /// A row must match none of the rules.
    /// </summary>
    None = 2
}
