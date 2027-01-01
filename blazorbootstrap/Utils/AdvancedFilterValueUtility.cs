namespace BlazorBootstrap;

/// <summary>
/// The kinds of value an advanced filter can compare.
/// </summary>
internal enum AdvancedFilterValueKind
{
    Text,
    Number,
    Boolean,
    Enum,
    Guid,
    Date,
    DateTime
}

/// <summary>
/// Why a condition cannot be applied. <see cref="None" /> means that it can.
/// </summary>
internal enum AdvancedFilterProblem
{
    None,
    InvalidOperator,
    InvalidValue,
    ValueRequired,
    ChoiceRequired,
    RangeRequired,
    RangeOrder
}

/// <summary>
/// Reads the culture-free values of advanced filter conditions and tells which operators and values suit a type.
/// The component and the queries share it, so what the component accepts can always be applied.
/// </summary>
internal static class AdvancedFilterValueUtility
{
    #region Fields and Constants

    private const string DateFormat = "yyyy-MM-dd";

    private static readonly FilterOperator[] comparisonOperators =
    {
        FilterOperator.Equals,
        FilterOperator.NotEquals,
        FilterOperator.LessThan,
        FilterOperator.LessThanOrEquals,
        FilterOperator.GreaterThan,
        FilterOperator.GreaterThanOrEquals,
        FilterOperator.Between
    };

    private static readonly string[] dateTimeFormats = { "yyyy-MM-dd'T'HH:mm", "yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF" };

    private static readonly FilterOperator[] textOperators =
    {
        FilterOperator.Contains,
        FilterOperator.DoesNotContain,
        FilterOperator.StartsWith,
        FilterOperator.EndsWith,
        FilterOperator.Equals,
        FilterOperator.NotEquals
    };

    #endregion

    #region Methods

    #region Internal Methods

    /// <summary>
    /// Gets the kind of a property's value, or <see langword="null" /> when an advanced filter does not support its type.
    /// </summary>
    internal static AdvancedFilterValueKind? GetKind(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        if (type.IsEnum)
            return AdvancedFilterValueKind.Enum;

        if (type == typeof(string))
            return AdvancedFilterValueKind.Text;

        if (type == typeof(bool))
            return AdvancedFilterValueKind.Boolean;

        if (type == typeof(Guid))
            return AdvancedFilterValueKind.Guid;

        if (type == typeof(DateOnly))
            return AdvancedFilterValueKind.Date;

        if (type == typeof(DateTime))
            return AdvancedFilterValueKind.DateTime;

        return type == typeof(int)
               || type == typeof(decimal)
               || type == typeof(long)
               || type == typeof(double)
               || type == typeof(float)
               || type == typeof(short)
               || type == typeof(byte)
               || type == typeof(sbyte)
               || type == typeof(ushort)
               || type == typeof(uint)
               || type == typeof(ulong)
            ? AdvancedFilterValueKind.Number
            : null;
    }

    /// <summary>
    /// Gets the operators a field of the type offers by default, the most useful one first.
    /// </summary>
    /// <param name="type">The type of the property.</param>
    /// <param name="hasChoices">Whether the user picks the value from a list.</param>
    /// <param name="canBeMissing">Whether a row can have no value.</param>
    internal static IReadOnlyList<FilterOperator> GetOperators(Type type, bool hasChoices, bool canBeMissing)
    {
        var kind = GetKind(type);
        var operators = new List<FilterOperator>();

        if (kind == AdvancedFilterValueKind.Boolean)
            operators.AddRange(new[] { FilterOperator.Equals, FilterOperator.NotEquals });
        else if (hasChoices || kind == AdvancedFilterValueKind.Enum)
            operators.AddRange(new[] { FilterOperator.Equals, FilterOperator.NotEquals, FilterOperator.In, FilterOperator.NotIn });
        else if (kind == AdvancedFilterValueKind.Guid)
            operators.AddRange(new[] { FilterOperator.Equals, FilterOperator.NotEquals });
        else if (kind == AdvancedFilterValueKind.Text)
            operators.AddRange(textOperators);
        else
            operators.AddRange(comparisonOperators);

        if (kind == AdvancedFilterValueKind.Text)
            operators.AddRange(new[] { FilterOperator.IsEmpty, FilterOperator.IsNotEmpty });
        else if (canBeMissing)
            operators.AddRange(new[] { FilterOperator.IsNull, FilterOperator.IsNotNull });

        return operators;
    }

    /// <summary>
    /// Checks whether a condition can be applied to a property of the type.
    /// </summary>
    /// <param name="type">The type of the property.</param>
    /// <param name="operator">The condition's operator.</param>
    /// <param name="values">The condition's values.</param>
    /// <param name="invalidValue">The value that does not fit, for <see cref="AdvancedFilterProblem.InvalidValue" />.</param>
    internal static AdvancedFilterProblem GetProblem(Type type, FilterOperator @operator, IReadOnlyList<string> values, out string? invalidValue)
    {
        invalidValue = null;

        if (!IsSupported(type, @operator))
            return AdvancedFilterProblem.InvalidOperator;

        if (TakesNoValue(@operator))
        {
            invalidValue = values.Count > 0 ? values[0] : null;
            return values.Count > 0 ? AdvancedFilterProblem.InvalidValue : AdvancedFilterProblem.None;
        }

        var isRange = @operator == FilterOperator.Between;
        var isList = TakesList(@operator);

        // A text can equal an empty text or one of spaces, which a page may offer as a choice; for anything else a blank is no value.
        var canBeBlank = GetKind(type) == AdvancedFilterValueKind.Text && (isList || @operator is FilterOperator.Equals or FilterOperator.NotEquals);

        if (values.Count < (isRange ? 2 : 1) || (!canBeBlank && values.Take(isRange ? 2 : 1).Any(string.IsNullOrWhiteSpace)))
            return isList ? AdvancedFilterProblem.ChoiceRequired : isRange ? AdvancedFilterProblem.RangeRequired : AdvancedFilterProblem.ValueRequired;

        for (var i = 0; i < values.Count; i++)
        {
            // A value too many cannot be applied, and leaving it out would change what the filter means.
            if ((!isList && i >= (isRange ? 2 : 1)) || !TryParse(type, values[i], out _))
            {
                invalidValue = values[i];
                return AdvancedFilterProblem.InvalidValue;
            }
        }

        return isRange && IsReversed(type, values[0], values[1]) ? AdvancedFilterProblem.RangeOrder : AdvancedFilterProblem.None;
    }

    /// <summary>
    /// Gets whether the operator suits the type.
    /// </summary>
    internal static bool IsSupported(Type type, FilterOperator @operator)
    {
        var kind = GetKind(type);

        return @operator switch
        {
            FilterOperator.Equals or FilterOperator.NotEquals or FilterOperator.In or FilterOperator.NotIn or FilterOperator.IsNull or FilterOperator.IsNotNull => kind is not null,
            FilterOperator.IsEmpty or FilterOperator.IsNotEmpty => kind == AdvancedFilterValueKind.Text,
            _ when textOperators.Contains(@operator) => kind == AdvancedFilterValueKind.Text,
            _ when comparisonOperators.Contains(@operator) => kind is AdvancedFilterValueKind.Number or AdvancedFilterValueKind.Date or AdvancedFilterValueKind.DateTime,
            _ => false
        };
    }

    /// <summary>
    /// Gets whether the value is no comparison at all: a missing or unknown operator, or the one a <see cref="Grid{TItem}" /> clears with.
    /// </summary>
    internal static bool IsUnknown(FilterOperator @operator) =>
        @operator is FilterOperator.None or FilterOperator.Clear || !Enum.IsDefined(@operator);

    /// <summary>
    /// Gets whether a <see cref="DateTime" /> value names a whole day, such as <c>2026-10-12</c>, and not an exact time.
    /// </summary>
    internal static bool IsWholeDay(string value) => DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    /// <summary>
    /// Gets whether the operator compares with a list of values.
    /// </summary>
    internal static bool TakesList(FilterOperator @operator) => @operator is FilterOperator.In or FilterOperator.NotIn;

    /// <summary>
    /// Gets whether the operator needs no value.
    /// </summary>
    internal static bool TakesNoValue(FilterOperator @operator) =>
        @operator is FilterOperator.IsNull or FilterOperator.IsNotNull or FilterOperator.IsEmpty or FilterOperator.IsNotEmpty;

    /// <summary>
    /// Reads a culture-free value as the type, without its nullable form.
    /// </summary>
    internal static bool TryParse(Type type, string text, [NotNullWhen(true)] out object? value)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        value = null;

        switch (GetKind(type))
        {
            case AdvancedFilterValueKind.Text:
                value = text;
                break;

            case AdvancedFilterValueKind.Boolean:
                if (bool.TryParse(text, out var boolean))
                    value = boolean;
                break;

            case AdvancedFilterValueKind.Enum:
                // Only the names of the members: Enum.Parse also accepts any number and combined names.
                if (Enum.GetNames(type).Contains(text, StringComparer.Ordinal))
                    value = Enum.Parse(type, text);
                break;

            case AdvancedFilterValueKind.Guid:
                if (Guid.TryParse(text, out var guid))
                    value = guid;
                break;

            case AdvancedFilterValueKind.Date:
                if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    value = date;
                break;

            case AdvancedFilterValueKind.DateTime:
                if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
                    value = day.ToDateTime(TimeOnly.MinValue);
                // The format with parts of a second also accepts a lone point at the end, which DateTime.Parse in an app's own display refuses.
                else if (!text.EndsWith('.') && DateTime.TryParseExact(text, dateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
                    value = dateTime;
                break;

            case AdvancedFilterValueKind.Number:
                value = ParseNumber(type, text);
                break;
        }

        return value is not null;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets whether the first value of a range lies after the second. A whole day at the end counts to its last moment.
    /// </summary>
    private static bool IsReversed(Type type, string from, string to)
    {
        TryParse(type, from, out var first);
        TryParse(type, to, out var last);

        if (first is DateTime firstTime && last is DateTime lastTime && IsWholeDay(to))
            return firstTime.Date > lastTime;

        return Comparer<object>.Default.Compare(first!, last!) > 0;
    }

    private static object? ParseNumber(Type type, string text)
    {
        var culture = CultureInfo.InvariantCulture;
        const NumberStyles whole = NumberStyles.AllowLeadingSign;
        const NumberStyles real = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;

        if (type == typeof(int))
            return int.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(decimal))
            return decimal.TryParse(text, real, culture, out var value) ? value : null;
        if (type == typeof(long))
            return long.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(double))
            return double.TryParse(text, real, culture, out var value) && double.IsFinite(value) ? value : null;
        if (type == typeof(float))
            return float.TryParse(text, real, culture, out var value) && float.IsFinite(value) ? value : null;
        if (type == typeof(short))
            return short.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(byte))
            return byte.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(sbyte))
            return sbyte.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(ushort))
            return ushort.TryParse(text, whole, culture, out var value) ? value : null;
        if (type == typeof(uint))
            return uint.TryParse(text, whole, culture, out var value) ? value : null;

        return ulong.TryParse(text, whole, culture, out var last) ? last : null;
    }

    #endregion

    #endregion
}
