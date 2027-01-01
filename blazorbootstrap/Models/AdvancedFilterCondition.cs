namespace BlazorBootstrap;

/// <summary>
/// Compares one property of a row with zero, one, or more values. A condition never changes after it is created.
/// </summary>
[AddedVersion("4.2.0")]
[JsonConverter(typeof(AdvancedFilterJsonConverter<AdvancedFilterCondition>))]
public sealed class AdvancedFilterCondition : AdvancedFilterRule
{
    #region Constructors and Finalizers

    /// <summary>
    /// Creates a condition.
    /// </summary>
    /// <param name="propertyName">The property to compare, such as <c>Status</c> or <c>Customer.City</c>.</param>
    /// <param name="operator">How to compare it.</param>
    /// <param name="values">The values to compare it with, in the form <see cref="Values" /> describes.</param>
    public AdvancedFilterCondition(string propertyName, FilterOperator @operator, params string[] values)
        : this(propertyName, @operator, (IEnumerable<string>)values) { }

    /// <summary>
    /// Creates a condition.
    /// </summary>
    /// <param name="propertyName">The property to compare, such as <c>Status</c> or <c>Customer.City</c>.</param>
    /// <param name="operator">How to compare it.</param>
    /// <param name="values">The values to compare it with, in the form <see cref="Values" /> describes.</param>
    public AdvancedFilterCondition(string propertyName, FilterOperator @operator, IEnumerable<string> values)
        : this(propertyName, @operator, @operator.ToString(), values) { }

    /// <summary>
    /// Creates a condition whose operator came from JSON and may be one this version does not know.
    /// </summary>
    internal AdvancedFilterCondition(string propertyName, FilterOperator @operator, string operatorName, IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(propertyName);
        ArgumentNullException.ThrowIfNull(values);

        PropertyName = propertyName;
        Operator = @operator;
        OperatorName = operatorName;
        Values = Array.AsReadOnly(values.Select(value => value ?? throw new ArgumentException("A value cannot be null.", nameof(values))).ToArray());
    }

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets how the property is compared. An operator this version does not know, read from JSON, shows as
    /// <see cref="FilterOperator.None" />; it is kept when the filter is written again, and it cannot be applied.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets how the property is compared. An operator this version does not know, read from JSON, shows as <b>None</b>; it is kept when the filter is written again, and it cannot be applied.")]
    public FilterOperator Operator { get; }

    /// <summary>
    /// Gets the operator's name as it is written to JSON.
    /// </summary>
    internal string OperatorName { get; }

    /// <summary>
    /// Gets the property to compare, such as <c>Status</c> or <c>Customer.City</c>.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the property to compare, such as <b>Status</b> or <b>Customer.City</b>.")]
    public string PropertyName { get; }

    /// <summary>
    /// Gets the values to compare the property with, as text that is the same in every culture: <c>1234.5</c>, <c>true</c>, an enum
    /// member's name, <c>2026-10-12</c> for a whole day, or <c>2026-10-12T14:30:00</c> for an exact time.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the values to compare the property with, as text that is the same in every culture: <b>1234.5</b>, <b>true</b>, an enum member's name, <b>2026-10-12</b> for a whole day, or <b>2026-10-12T14:30:00</b> for an exact time.")]
    public IReadOnlyList<string> Values { get; }

    #endregion
}
