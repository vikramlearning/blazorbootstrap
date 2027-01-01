namespace BlazorBootstrap;

/// <summary>
/// Turns an advanced filter into an expression that gives the same rows on a list and in a database.
/// </summary>
internal static class AdvancedFilterExpressionBuilder
{
    #region Fields and Constants

    private static readonly PropertyInfo holderValueProperty = typeof(ValueHolder).GetProperty(nameof(ValueHolder.Value))!;

    private static readonly MethodInfo stringContains = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

    private static readonly MethodInfo stringContainsIgnoreCase = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string), typeof(StringComparison) })!;

    private static readonly MethodInfo stringEndsWith = typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!;

    private static readonly MethodInfo stringEndsWithIgnoreCase = typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string), typeof(StringComparison) })!;

    private static readonly MethodInfo stringEqualsIgnoreCase = typeof(string).GetMethod(nameof(string.Equals), new[] { typeof(string), typeof(string), typeof(StringComparison) })!;

    private static readonly MethodInfo stringStartsWith = typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!;

    private static readonly MethodInfo stringStartsWithIgnoreCase = typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string), typeof(StringComparison) })!;

    #endregion

    #region Methods

    #region Internal Methods

    /// <summary>
    /// Builds the expression, or returns <see langword="null" /> when the filter has no condition and so matches every row.
    /// </summary>
    /// <typeparam name="TItem">The type of the rows.</typeparam>
    /// <param name="filter">The filter.</param>
    /// <param name="properties">The properties the filter may use.</param>
    /// <param name="ignoreCase">
    /// Whether text is compared without regard to letter case. Databases do not support that comparison; there the collation decides.
    /// </param>
    internal static Expression<Func<TItem, bool>>? Build<TItem>(AdvancedFilterGroup filter, Expression<Func<TItem, object?>>[] properties, bool ignoreCase)
    {
        if (properties is null || properties.Length == 0)
            throw new ArgumentException("List the properties the filter may use, such as o => o.Status.", nameof(properties));

        var row = Expression.Parameter(typeof(TItem), "row");
        var allowed = new Dictionary<string, Expression>(StringComparer.Ordinal);

        foreach (var property in properties)
        {
            var (name, body) = GetProperty(property, row);

            if (AdvancedFilterValueUtility.GetKind(body.Type) is null)
                throw new ArgumentException($"An advanced filter does not support '{name}', because its type is {body.Type.Name}.", nameof(properties));

            allowed[name] = body;
        }

        var expression = BuildGroup(filter, string.Empty, allowed, ignoreCase);

        return expression is null ? null : Expression.Lambda<Func<TItem, bool>>(expression, row);
    }

    /// <summary>
    /// Gets whether a row can have no value for the property: it, or a property on the way to it, can be <see langword="null" />.
    /// </summary>
    internal static bool CanBeMissing(Expression body) => GetHasValue(body) is not null;

    /// <summary>
    /// Reads a property selector, such as <c>o => o.Customer.City</c>, as its name, <c>Customer.City</c>, and its value on <paramref name="row" />.
    /// </summary>
    /// <exception cref="ArgumentException">The selector is not a property of the row or of a property of the row.</exception>
    internal static (string Name, Expression Body) GetProperty(LambdaExpression? selector, ParameterExpression row)
    {
        var body = selector?.Body;

        // The compiler boxes a value type to fit the object the selector returns.
        if (body is UnaryExpression { NodeType: ExpressionType.Convert } convert && convert.Type == typeof(object))
            body = convert.Operand;

        var path = new Stack<PropertyInfo>();

        while (body is MemberExpression { Member: PropertyInfo property, Expression: not null } member)
        {
            path.Push(property);
            body = member.Expression;
        }

        if (selector is null || path.Count == 0 || body != selector.Parameters[0])
            throw new ArgumentException($"'{selector}' is not a property an advanced filter can use. Write a property of the row, such as o => o.Status or o => o.Customer.City.");

        var name = string.Join(".", path.Select(property => property.Name));

        return (name, path.Aggregate((Expression)row, Expression.Property));
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Builds "after the value", or "after or at the value" with <paramref name="inclusive" />. After a whole day means after its end.
    /// It is a comparison of its own and not "not before", because a number that is not a number (NaN) is neither.
    /// </summary>
    private static Expression BuildAfter(Expression property, string value, bool inclusive)
    {
        var parsed = Parse(property.Type, value);

        if (!inclusive && parsed is DateTime day && AdvancedFilterValueUtility.IsWholeDay(value))
        {
            // No time lies after the last possible day.
            return day == DateTime.MaxValue.Date
                ? Expression.Constant(false)
                : Expression.GreaterThanOrEqual(property, ToParameter(day.AddDays(1), property.Type));
        }

        var parameter = ToParameter(parsed, property.Type);

        return inclusive ? Expression.GreaterThanOrEqual(property, parameter) : Expression.GreaterThan(property, parameter);
    }

    /// <summary>
    /// Builds "before the value", or "before or at the value" with <paramref name="inclusive" />. At a whole day means until its end.
    /// </summary>
    private static Expression BuildBefore(Expression property, string value, bool inclusive)
    {
        var parsed = Parse(property.Type, value);

        if (inclusive && parsed is DateTime day && AdvancedFilterValueUtility.IsWholeDay(value))
        {
            // The last possible day has no next day, and no time lies after it.
            return day == DateTime.MaxValue.Date
                ? Expression.Constant(true)
                : Expression.LessThan(property, ToParameter(day.AddDays(1), property.Type));
        }

        var parameter = ToParameter(parsed, property.Type);

        return inclusive ? Expression.LessThanOrEqual(property, parameter) : Expression.LessThan(property, parameter);
    }

    private static Expression BuildCondition(AdvancedFilterCondition condition, string position, Dictionary<string, Expression> allowed, bool ignoreCase)
    {
        if (!allowed.TryGetValue(condition.PropertyName, out var property))
            throw NotApplicable("the property is not one the page allows");

        switch (AdvancedFilterValueUtility.GetProblem(property.Type, condition.Operator, condition.Values, out var invalidValue))
        {
            case AdvancedFilterProblem.InvalidOperator:
                throw NotApplicable("the operator does not suit the property");
            case AdvancedFilterProblem.InvalidValue:
                throw NotApplicable($"the value '{invalidValue}' does not fit");
            case AdvancedFilterProblem.ValueRequired:
            case AdvancedFilterProblem.ChoiceRequired:
            case AdvancedFilterProblem.RangeRequired:
                throw NotApplicable("a value is missing");
            case AdvancedFilterProblem.RangeOrder:
                throw NotApplicable("the first value of the range is larger than the second");
        }

        // The check for a value comes first, so a missing parent or value matches only "is empty", and None gives the same rows
        // on a list and in a database, where a comparison with a missing value is neither true nor false.
        var hasValue = GetHasValue(property);

        Expression WithValue(Expression expression) => hasValue is null ? expression : Expression.AndAlso(hasValue, expression);

        Expression IsMissing() => hasValue is null ? Expression.Constant(false) : Expression.Not(hasValue);

        Expression Any() => Join(condition.Values.Select(value => BuildEquals(property, value, ignoreCase)).ToList(), Expression.OrElse);

        return condition.Operator switch
        {
            FilterOperator.IsNull => IsMissing(),
            FilterOperator.IsNotNull => hasValue ?? Expression.Constant(true),
            FilterOperator.IsEmpty => Expression.OrElse(IsMissing(), WithValue(Expression.Equal(property, Expression.Constant(string.Empty)))),
            FilterOperator.IsNotEmpty => WithValue(Expression.NotEqual(property, Expression.Constant(string.Empty))),
            FilterOperator.Equals or FilterOperator.In => WithValue(Any()),
            FilterOperator.NotEquals or FilterOperator.NotIn => WithValue(Expression.Not(Any())),
            FilterOperator.Contains => WithValue(CallText(property, condition.Values[0], stringContains, stringContainsIgnoreCase, ignoreCase)),
            FilterOperator.DoesNotContain => WithValue(Expression.Not(CallText(property, condition.Values[0], stringContains, stringContainsIgnoreCase, ignoreCase))),
            FilterOperator.StartsWith => WithValue(CallText(property, condition.Values[0], stringStartsWith, stringStartsWithIgnoreCase, ignoreCase)),
            FilterOperator.EndsWith => WithValue(CallText(property, condition.Values[0], stringEndsWith, stringEndsWithIgnoreCase, ignoreCase)),
            FilterOperator.LessThan => WithValue(BuildBefore(property, condition.Values[0], false)),
            FilterOperator.LessThanOrEquals => WithValue(BuildBefore(property, condition.Values[0], true)),
            FilterOperator.GreaterThan => WithValue(BuildAfter(property, condition.Values[0], false)),
            FilterOperator.GreaterThanOrEquals => WithValue(BuildAfter(property, condition.Values[0], true)),
            FilterOperator.Between => WithValue(Expression.AndAlso(BuildAfter(property, condition.Values[0], true), BuildBefore(property, condition.Values[1], true))),
            _ => throw NotApplicable("the operator does not suit the property")
        };

        InvalidOperationException NotApplicable(string reason) =>
            new($"Condition {position} of the filter, on '{condition.PropertyName}' with the operator '{condition.OperatorName}', cannot be applied: {reason}.");
    }

    private static Expression BuildEquals(Expression property, string value, bool ignoreCase)
    {
        var parsed = Parse(property.Type, value);

        if (parsed is DateTime && AdvancedFilterValueUtility.IsWholeDay(value))
            return Expression.AndAlso(BuildAfter(property, value, true), BuildBefore(property, value, true));

        var parameter = ToParameter(parsed, property.Type);

        return ignoreCase && parsed is string
            ? Expression.Call(stringEqualsIgnoreCase, property, parameter, Expression.Constant(StringComparison.OrdinalIgnoreCase))
            : Expression.Equal(property, parameter);
    }

    /// <summary>
    /// Builds a group, or returns <see langword="null" /> when it holds no condition, so an empty group is ignored.
    /// </summary>
    private static Expression? BuildGroup(AdvancedFilterGroup group, string position, Dictionary<string, Expression> allowed, bool ignoreCase)
    {
        var expressions = new List<Expression>(group.Rules.Count);

        for (var i = 0; i < group.Rules.Count; i++)
        {
            var childPosition = position.Length == 0 ? $"{i + 1}" : $"{position}.{i + 1}";

            var expression = group.Rules[i] switch
            {
                AdvancedFilterCondition condition => BuildCondition(condition, childPosition, allowed, ignoreCase),
                AdvancedFilterGroup child => BuildGroup(child, childPosition, allowed, ignoreCase),
                _ => throw new InvalidOperationException($"Rule {childPosition} of the filter is neither a condition nor a group.")
            };

            if (expression is not null)
                expressions.Add(expression);
        }

        if (expressions.Count == 0)
            return null;

        return group.Match switch
        {
            AdvancedFilterMatch.All => Join(expressions, Expression.AndAlso),
            AdvancedFilterMatch.Any => Join(expressions, Expression.OrElse),
            _ => Expression.Not(Join(expressions, Expression.OrElse))
        };
    }

    private static Expression CallText(Expression property, string value, MethodInfo method, MethodInfo ignoreCaseMethod, bool ignoreCase) =>
        ignoreCase
            ? Expression.Call(property, ignoreCaseMethod, ToParameter(value, typeof(string)), Expression.Constant(StringComparison.OrdinalIgnoreCase))
            : Expression.Call(property, method, ToParameter(value, typeof(string)));

    /// <summary>
    /// Builds the check that the property and every property on the way to it have a value, or returns <see langword="null" /> when none
    /// of them can be missing.
    /// </summary>
    private static Expression? GetHasValue(Expression property)
    {
        Expression? hasValue = null;

        for (var current = property; current is MemberExpression member; current = member.Expression!)
        {
            if (current.Type.IsValueType && Nullable.GetUnderlyingType(current.Type) is null)
                continue;

            var check = Expression.NotEqual(current, Expression.Constant(null, current.Type));
            hasValue = hasValue is null ? check : Expression.AndAlso(check, hasValue);
        }

        return hasValue;
    }

    /// <summary>
    /// Joins the conditions as a balanced tree, because a long chain could overflow the stack when the expression is read.
    /// </summary>
    private static Expression Join(List<Expression> expressions, Func<Expression, Expression, Expression> join)
    {
        while (expressions.Count > 1)
        {
            var joined = new List<Expression>((expressions.Count + 1) / 2);

            for (var i = 0; i < expressions.Count; i += 2)
                joined.Add(i + 1 < expressions.Count ? join(expressions[i], expressions[i + 1]) : expressions[i]);

            expressions = joined;
        }

        return expressions[0];
    }

    private static object Parse(Type type, string value) =>
        AdvancedFilterValueUtility.TryParse(type, value, out var parsed) ? parsed : throw new InvalidOperationException($"The value '{value}' does not fit.");

    /// <summary>
    /// Wraps the value so that a database provider sends it as a parameter and never writes it into the query text.
    /// </summary>
    private static Expression ToParameter(object value, Type type) =>
        Expression.Convert(Expression.Property(Expression.Constant(new ValueHolder(value)), holderValueProperty), type);

    #endregion

    #endregion

    #region Nested Types

    private sealed class ValueHolder
    {
        #region Constructors and Finalizers

        public ValueHolder(object value) => Value = value;

        #endregion

        #region Properties, Indexers

        public object Value { get; }

        #endregion
    }

    #endregion
}
