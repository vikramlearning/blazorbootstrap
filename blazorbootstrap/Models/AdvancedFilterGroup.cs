namespace BlazorBootstrap;

/// <summary>
/// Joins conditions and other groups with <see cref="AdvancedFilterMatch.All" />, <see cref="AdvancedFilterMatch.Any" />, or
/// <see cref="AdvancedFilterMatch.None" />. The group a page binds to an advanced filter is the whole filter.
/// A group never changes after it is created. It serializes to plain JSON and back with <c>System.Text.Json</c>.
/// </summary>
[AddedVersion("4.2.0")]
[JsonConverter(typeof(AdvancedFilterJsonConverter<AdvancedFilterGroup>))]
public sealed class AdvancedFilterGroup : AdvancedFilterRule
{
    #region Fields and Constants

    /// <summary>
    /// The most groups that can lie inside one another, the whole filter included. Code that walks through a filter can then never
    /// overflow the stack, and the deepest filter still fits the 64 levels <c>System.Text.Json</c> reads and writes by default.
    /// </summary>
    internal const int MaxLevels = 30;

    /// <summary>
    /// How many groups lie inside one another here, this one included.
    /// </summary>
    private readonly int levels;

    #endregion

    #region Constructors and Finalizers

    /// <summary>
    /// Creates an empty group, which matches every row.
    /// </summary>
    public AdvancedFilterGroup() : this(AdvancedFilterMatch.All) { }

    /// <summary>
    /// Creates a group.
    /// </summary>
    /// <param name="match">How the rules are joined.</param>
    /// <param name="rules">The conditions and groups, in the order they are shown.</param>
    /// <exception cref="ArgumentException">More than 30 groups lie inside one another, or a rule is <see langword="null" />.</exception>
    public AdvancedFilterGroup(AdvancedFilterMatch match, params AdvancedFilterRule[] rules) : this(match, (IEnumerable<AdvancedFilterRule>)rules) { }

    /// <summary>
    /// Creates a group.
    /// </summary>
    /// <param name="match">How the rules are joined.</param>
    /// <param name="rules">The conditions and groups, in the order they are shown.</param>
    /// <exception cref="ArgumentException">More than 30 groups lie inside one another, or a rule is <see langword="null" />.</exception>
    public AdvancedFilterGroup(AdvancedFilterMatch match, IEnumerable<AdvancedFilterRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        if (match is not (AdvancedFilterMatch.All or AdvancedFilterMatch.Any or AdvancedFilterMatch.None))
            throw new ArgumentOutOfRangeException(nameof(match));

        Match = match;
        Rules = Array.AsReadOnly(rules.Select(rule => rule ?? throw new ArgumentException("A rule cannot be null.", nameof(rules))).ToArray());
        levels = 1 + Rules.Select(rule => (rule as AdvancedFilterGroup)?.levels ?? 0).DefaultIfEmpty().Max();

        if (levels > MaxLevels)
            throw new ArgumentException($"A filter can have at most {MaxLevels} groups inside one another.", nameof(rules));
    }

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Returns the filter as an expression for a database query, for a page that combines it with conditions of its own.
    /// To filter a list, use <see cref="ApplyTo{TItem}(IEnumerable{TItem}, Expression{Func{TItem, object}}[])" />, which ignores letter case.
    /// </summary>
    /// <typeparam name="TItem">The type of the items.</typeparam>
    /// <param name="properties">
    /// The properties a filter may use, such as <c>o => o.Status, o => o.Customer.City</c>. A filter can come from a saved record or from the
    /// user, so a condition on any other property is refused.
    /// </param>
    /// <returns>The expression. An empty filter gives one that matches every row.</returns>
    /// <exception cref="ArgumentException">No property is listed, or one is not a property the filter supports.</exception>
    /// <exception cref="InvalidOperationException">A condition cannot be applied: its property, operator, or value does not fit.</exception>
    [AddedVersion("4.2.0")]
    [Description("Returns the filter as an expression for a database query, for a page that combines it with conditions of its own. List the properties a filter may use; a condition on any other property is refused.")]
    public Expression<Func<TItem, bool>> ToExpression<TItem>(params Expression<Func<TItem, object?>>[] properties) =>
        AdvancedFilterExpressionBuilder.Build(this, properties, ignoreCase: false) ?? (_ => true);

    /// <summary>
    /// Returns the items of a list that match the filter. Text is compared without regard to letter case.
    /// </summary>
    /// <typeparam name="TItem">The type of the items.</typeparam>
    /// <param name="items">The list. A database query passed as an <see cref="IEnumerable{T}" /> still runs in the database.</param>
    /// <param name="properties">
    /// The properties a filter may use, such as <c>o => o.Status, o => o.Customer.City</c>. A filter can come from a saved record or from the
    /// user, so a condition on any other property is refused.
    /// </param>
    /// <exception cref="ArgumentException">No property is listed, or one is not a property the filter supports.</exception>
    /// <exception cref="InvalidOperationException">A condition cannot be applied: its property, operator, or value does not fit.</exception>
    [AddedVersion("4.2.0")]
    [Description("Returns the items of a list that match the filter. Text is compared without regard to letter case. List the properties a filter may use; a condition on any other property is refused.")]
    public IEnumerable<TItem> ApplyTo<TItem>(IEnumerable<TItem> items, params Expression<Func<TItem, object?>>[] properties)
    {
        ArgumentNullException.ThrowIfNull(items);

        if (items is IQueryable<TItem> query)
            return ApplyTo(query, properties);

        var expression = AdvancedFilterExpressionBuilder.Build(this, properties, ignoreCase: true);

        return expression is null ? items : items.Where(expression.Compile());
    }

    /// <summary>
    /// Adds the filter to a query, so the database does the filtering. The database decides whether letter case matters.
    /// A list turned into a query with <c>AsQueryable</c> is compared like a list, without regard to letter case.
    /// </summary>
    /// <typeparam name="TItem">The type of the items.</typeparam>
    /// <param name="items">The query, such as an EF Core <c>DbSet</c>.</param>
    /// <param name="properties">
    /// The properties a filter may use, such as <c>o => o.Status, o => o.Customer.City</c>. A filter can come from a saved record or from the
    /// user, so a condition on any other property is refused.
    /// </param>
    /// <exception cref="ArgumentException">No property is listed, or one is not a property the filter supports.</exception>
    /// <exception cref="InvalidOperationException">A condition cannot be applied: its property, operator, or value does not fit.</exception>
    [AddedVersion("4.2.0")]
    [Description("Adds the filter to a query, so the database does the filtering. The database decides whether letter case matters. List the properties a filter may use; a condition on any other property is refused.")]
    public IQueryable<TItem> ApplyTo<TItem>(IQueryable<TItem> items, params Expression<Func<TItem, object?>>[] properties)
    {
        ArgumentNullException.ThrowIfNull(items);

        var expression = AdvancedFilterExpressionBuilder.Build(this, properties, ignoreCase: items is EnumerableQuery);

        return expression is null ? items : items.Where(expression);
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets how the rules are joined.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets how the rules are joined.")]
    public AdvancedFilterMatch Match { get; }

    /// <summary>
    /// Gets the conditions and groups, in the order they are shown.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the conditions and groups, in the order they are shown.")]
    public IReadOnlyList<AdvancedFilterRule> Rules { get; }

    #endregion
}
