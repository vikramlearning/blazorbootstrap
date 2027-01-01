namespace BlazorBootstrap;

/// <summary>
/// One rule of an <see cref="AdvancedFilterGroup" />: an <see cref="AdvancedFilterCondition" /> or another <see cref="AdvancedFilterGroup" />.
/// Rules never change after they are created.
/// </summary>
[AddedVersion("4.2.0")]
[JsonConverter(typeof(AdvancedFilterJsonConverter<AdvancedFilterRule>))]
public abstract class AdvancedFilterRule
{
    #region Constructors and Finalizers

    /// <summary>
    /// Keeps the two rule types the only ones, because the JSON form and the queries know no others.
    /// </summary>
    private protected AdvancedFilterRule() { }

    #endregion
}
