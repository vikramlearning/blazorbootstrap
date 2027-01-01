using System.Text.Json;

namespace BlazorBootstrap;

/// <summary>
/// Reads and writes an advanced filter as plain JSON. The JSON names never depend on the serializer's options or the culture, only the
/// filter types are ever created, and anything that is not part of a filter is an error instead of being skipped.
/// It is public only because source-generated JSON contexts must be able to create it.
/// </summary>
/// <typeparam name="TRule">The filter type the converter is for.</typeparam>
[AddedVersion("4.2.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class AdvancedFilterJsonConverter<TRule> : JsonConverter<TRule> where TRule : AdvancedFilterRule
{
    #region Methods

    #region Public Methods

    /// <inheritdoc />
    [AddedVersion("4.2.0")]
    [Description("Reads a filter from JSON.")]
    public override TRule Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        ReadRule(ref reader, 1) as TRule ?? throw new JsonException($"The JSON does not hold an {typeof(TRule).Name}.");

    /// <inheritdoc />
    [AddedVersion("4.2.0")]
    [Description("Writes a filter as JSON.")]
    public override void Write(Utf8JsonWriter writer, TRule value, JsonSerializerOptions options) => WriteRule(writer, value);

    #endregion

    #region Private Methods

    private static bool IsNamed(string name, string expected) => string.Equals(name, expected, StringComparison.OrdinalIgnoreCase);

    private static AdvancedFilterMatch ReadMatch(ref Utf8JsonReader reader) =>
        ReadText(ref reader) switch
        {
            nameof(AdvancedFilterMatch.All) => AdvancedFilterMatch.All,
            nameof(AdvancedFilterMatch.Any) => AdvancedFilterMatch.Any,
            nameof(AdvancedFilterMatch.None) => AdvancedFilterMatch.None,
            _ => throw new JsonException("A filter's Match must be All, Any, or None.")
        };

    /// <summary>
    /// Reads one condition or group. The property names tell which it is, in any order, because a database may reorder them.
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <param name="level">How many rules lie inside one another here, this one included.</param>
    private static AdvancedFilterRule ReadRule(ref Utf8JsonReader reader, int level)
    {
        // Checked before reading on: very deep JSON would overflow the stack, which ends the process. The last level is for conditions.
        if (level > AdvancedFilterGroup.MaxLevels + 1)
            throw new JsonException($"A filter can have at most {AdvancedFilterGroup.MaxLevels} groups inside one another.");

        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("A filter rule must be a JSON object.");

        AdvancedFilterMatch? match = null;
        List<AdvancedFilterRule>? rules = null;
        string? propertyName = null, operatorName = null;
        List<string>? values = null;

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var name = reader.GetString()!;
            reader.Read();

            if (IsNamed(name, nameof(AdvancedFilterGroup.Match)) && match is null)
            {
                match = ReadMatch(ref reader);
            }
            else if (IsNamed(name, nameof(AdvancedFilterGroup.Rules)) && rules is null)
            {
                rules = new List<AdvancedFilterRule>();
                StartList(ref reader);

                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                    rules.Add(ReadRule(ref reader, level + 1));
            }
            else if (IsNamed(name, nameof(AdvancedFilterCondition.PropertyName)) && propertyName is null)
            {
                propertyName = ReadText(ref reader);
            }
            else if (IsNamed(name, nameof(AdvancedFilterCondition.Operator)) && operatorName is null)
            {
                operatorName = ReadText(ref reader);
            }
            else if (IsNamed(name, nameof(AdvancedFilterCondition.Values)) && values is null)
            {
                values = new List<string>();
                StartList(ref reader);

                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                    values.Add(ReadText(ref reader));
            }
            else
            {
                // Skipping it could widen the result: the rest of the filter may match more rows than its author meant.
                throw new JsonException($"A filter rule cannot hold '{name}' here.");
            }
        }

        var isCondition = propertyName is not null || operatorName is not null || values is not null;

        if (match is { } groupMatch && rules is not null && !isCondition)
        {
            if (level > AdvancedFilterGroup.MaxLevels)
                throw new JsonException($"A filter can have at most {AdvancedFilterGroup.MaxLevels} groups inside one another.");

            return new AdvancedFilterGroup(groupMatch, rules);
        }

        if (propertyName is not null && operatorName is not null && match is null && rules is null)
            return new AdvancedFilterCondition(propertyName, ToOperator(operatorName), operatorName, values ?? new List<string>());

        throw new JsonException("A filter rule must hold either Match and Rules, or PropertyName and Operator.");
    }

    private static string ReadText(ref Utf8JsonReader reader) =>
        reader.TokenType == JsonTokenType.String ? reader.GetString()! : throw new JsonException("A filter's names and values must be JSON strings.");

    private static void StartList(ref Utf8JsonReader reader)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("A filter's Rules and Values must be JSON arrays.");
    }

    /// <summary>
    /// Finds the operator by its exact name. Numbers and combined names, which <see cref="Enum.Parse(Type, string)" /> accepts, are unknown.
    /// </summary>
    private static FilterOperator ToOperator(string name)
    {
        foreach (var value in Enum.GetValues<FilterOperator>())
        {
            if (value.ToString() == name)
                return value;
        }

        return FilterOperator.None;
    }

    private static void WriteRule(Utf8JsonWriter writer, AdvancedFilterRule rule)
    {
        writer.WriteStartObject();

        if (rule is AdvancedFilterGroup group)
        {
            writer.WriteString(nameof(AdvancedFilterGroup.Match), group.Match.ToString());
            writer.WriteStartArray(nameof(AdvancedFilterGroup.Rules));

            foreach (var child in group.Rules)
                WriteRule(writer, child);

            writer.WriteEndArray();
        }
        else if (rule is AdvancedFilterCondition condition)
        {
            writer.WriteString(nameof(AdvancedFilterCondition.PropertyName), condition.PropertyName);
            writer.WriteString(nameof(AdvancedFilterCondition.Operator), condition.OperatorName);

            if (condition.Values.Count > 0)
            {
                writer.WriteStartArray(nameof(AdvancedFilterCondition.Values));

                foreach (var value in condition.Values)
                    writer.WriteStringValue(value);

                writer.WriteEndArray();
            }
        }

        writer.WriteEndObject();
    }

    #endregion

    #endregion
}
