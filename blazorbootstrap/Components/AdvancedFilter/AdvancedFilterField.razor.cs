namespace BlazorBootstrap;

/// <summary>
/// Declares one field of an <see cref="AdvancedFilter{TItem}" />: the property it filters and what the user can choose.
/// The field renders nothing itself; its filter shows it.
/// </summary>
/// <typeparam name="TItem">The type of the rows the filter is for.</typeparam>
[AddedVersion("4.2.0")]
public partial class AdvancedFilterField<TItem> : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    /// <summary>
    /// The choices the developer gave or the enum's members; <see langword="null" /> when the user types the value.
    /// </summary>
    private IReadOnlyList<AdvancedFilterChoice>? choices;

    private bool isRegistered;

    private DisplayAttribute? propertyDisplay;

    #endregion

    #region Methods

    #region Protected Override Methods

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (isRegistered)
        {
            isRegistered = false;
            Parent?.RemoveField(this);
        }

        base.Dispose(disposing);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        ReadProperty();

        if (isRegistered)
        {
            Parent.FieldChanged();
        }
        else
        {
            if (Parent is null)
                throw new InvalidOperationException($"Place the {nameof(AdvancedFilterField<TItem>)} inside an {nameof(AdvancedFilter<TItem>)}.");

            isRegistered = true;
            Parent.AddField(this);
        }

        base.OnParametersSet();
    }

    #endregion

    #region Internal Methods

    /// <summary>
    /// Returns the operators to offer, with <paramref name="current" /> added when a loaded condition uses one that is not offered.
    /// </summary>
    internal IReadOnlyList<FilterOperator> GetOperators(FilterOperator? current = null) =>
        current is { } value && !OfferedOperators.Contains(value) && !AdvancedFilterValueUtility.IsUnknown(value)
            ? OfferedOperators.Append(value).ToList()
            : OfferedOperators;

    #endregion

    #region Private Methods

    private IReadOnlyList<AdvancedFilterChoice>? ReadChoices()
    {
        if (Choices is not null)
            return Choices.Where(choice => choice is not null).ToList();

        if (ValueKind != AdvancedFilterValueKind.Enum)
            return null;

        var type = Nullable.GetUnderlyingType(ValueType) ?? ValueType;

        return Enum.GetNames(type).Select(name => new AdvancedFilterChoice(name, type.GetDisplayName(name) ?? name)).ToList();
    }

    private IReadOnlyList<FilterOperator> ReadOperators()
    {
        var operators = Operators?.Distinct().ToList();

        if (operators is null || operators.Count == 0)
            return AdvancedFilterValueUtility.GetOperators(ValueType, choices is not null, CanBeMissing);

        foreach (var value in operators)
        {
            if (!AdvancedFilterValueUtility.IsSupported(ValueType, value))
                throw new InvalidOperationException($"The advanced filter field '{PropertyName}' cannot offer the operator {value}, because it does not suit the field's type.");
        }

        return operators;
    }

    /// <summary>
    /// Reads the property and checks the parameters that depend on its type.
    /// </summary>
    private void ReadProperty()
    {
        if (Property is null)
            throw new InvalidOperationException($"The {nameof(Property)} parameter of {nameof(AdvancedFilterField<TItem>)} is required.");

        (string Name, Expression Body) property;

        try
        {
            property = AdvancedFilterExpressionBuilder.GetProperty(Property, Property.Parameters[0]);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException($"The {nameof(Property)} parameter of {nameof(AdvancedFilterField<TItem>)} is not valid. {exception.Message}", exception);
        }

        PropertyName = property.Name;
        ValueType = property.Body.Type;
        CanBeMissing = AdvancedFilterExpressionBuilder.CanBeMissing(property.Body);
        propertyDisplay = ((MemberExpression)property.Body).Member.GetCustomAttribute<DisplayAttribute>();

        ValueKind = AdvancedFilterValueUtility.GetKind(ValueType)
                    ?? throw new InvalidOperationException($"The advanced filter field '{PropertyName}' cannot be used, because its type {ValueType.Name} is not supported.");

        if (AllowSearch && ValueKind != AdvancedFilterValueKind.Text)
            throw new InvalidOperationException($"The advanced filter field '{PropertyName}' cannot be searched, because it does not hold text.");

        choices = ReadChoices();
        OfferedOperators = ReadOperators();
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets whether text typed in the bar can be searched in this field. The search token looks in every field that allows it.
    /// Only a field that holds text can be searched.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether text typed in the bar can be searched in this field. The search token looks in every field that allows it. Only a field that holds text can be searched.")]
    [Parameter]
    public bool AllowSearch { get; set; }

    internal bool CanBeMissing { get; private set; }

    /// <summary>
    /// Gets or sets the values a user can pick, for a field whose values are not an enum. An enum field lists its members by itself.
    /// A filter set by the page can still hold another value.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the values a user can pick, for a field whose values are not an enum. An enum field lists its members by itself. A filter set by the page can still hold another value.")]
    [Parameter]
    public IEnumerable<AdvancedFilterChoice>? Choices { get; set; }

    /// <summary>
    /// Gets the choices the user picks from, or <see langword="null" /> when the user types the value.
    /// </summary>
    internal IReadOnlyList<AdvancedFilterChoice>? ChoiceList => choices;

    internal string DisplayText =>
        !string.IsNullOrWhiteSpace(Text) ? Text! : propertyDisplay?.GetName() ?? PropertyName[(PropertyName.LastIndexOf('.') + 1)..];

    /// <summary>
    /// Gets or sets the heading the field is listed under. Fields without one come first. When fields under different headings have the
    /// same name, the suggestions show the heading too.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the heading the field is listed under. Fields without one come first. When fields under different headings have the same name, the suggestions show the heading too.")]
    [Parameter]
    public string? Group { get; set; }

    internal IReadOnlyList<FilterOperator> OfferedOperators { get; private set; } = Array.Empty<FilterOperator>();

    /// <summary>
    /// Gets or sets the operators the field offers, the first one preselected. <see langword="null" /> offers the usual ones of the field's
    /// type. A filter set by the page can still hold another operator that suits the type.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the operators the field offers, the first one preselected. <b>null</b> offers the usual ones of the field's type. A filter set by the page can still hold another operator that suits the type.")]
    [Parameter]
    public IEnumerable<FilterOperator>? Operators { get; set; }

    [CascadingParameter(Name = "Parent")]
    internal AdvancedFilter<TItem> Parent { get; set; } = default!;

    /// <summary>
    /// Gets or sets the property the field filters, such as <c>o => o.Status</c> or <c>o => o.Customer.City</c>.
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the property the field filters, such as <b>o => o.Status</b> or <b>o => o.Customer.City</b>.")]
    [EditorRequired]
    [Parameter]
    public Expression<Func<TItem, object?>> Property { get; set; } = default!;

    /// <summary>
    /// Gets the property's name as it is stored in the filter, such as <c>Customer.City</c>.
    /// </summary>
    internal string PropertyName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether a <see cref="DateTime" /> field is filtered by date and time instead of by whole day.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether a <b>DateTime</b> field is filtered by date and time instead of by whole day.")]
    [Parameter]
    public bool ShowTime { get; set; }

    /// <summary>
    /// Gets or sets the field's name shown to the user. Without it, the property's <c>[Display]</c> name or its own name is shown.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the field's name shown to the user. Without it, the property's <b>[Display]</b> name or its own name is shown.")]
    [Parameter]
    public string? Text { get; set; }

    internal AdvancedFilterValueKind ValueKind { get; private set; }

    /// <summary>
    /// Gets or sets how a value of the field is shown in the tokens and in the "+ Filter" menu, such as stars or a badge.
    /// The <c>context</c> holds the stored value and its text. Dropdown lists and screen readers always use the text. A value that does not
    /// fit the field or is none of its choices is shown as text too.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets how a value of the field is shown in the tokens and in the \"+ Filter\" menu, such as stars or a badge. The <b>context</b> holds the stored value and its text. Dropdown lists and screen readers always use the text. A value that does not fit the field or is none of its choices is shown as text too.")]
    [Parameter]
    public RenderFragment<AdvancedFilterChoice>? ValueTemplate { get; set; }

    internal Type ValueType { get; private set; } = typeof(string);

    #endregion
}
