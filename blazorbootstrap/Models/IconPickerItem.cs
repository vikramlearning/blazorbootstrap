namespace BlazorBootstrap;

/// <summary>Describes an icon and its optional display and search metadata.</summary>
public sealed class IconPickerItem
{
    private static readonly Regex enumWordBoundary = new("(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])");

    /// <summary>Creates an item from a selectable Bootstrap icon.</summary>
    public IconPickerItem(IconName iconName, string? text = null, string? category = null, string? keywords = null)
    {
        var name = BootstrapIconUtility.ToIconName(iconName);
        if (string.IsNullOrEmpty(name))
            throw new ArgumentOutOfRangeException(nameof(iconName), iconName, "The value must represent a selectable Bootstrap icon.");

        IconName = iconName;
        Category = GetOptionalText(category);
        Keywords = GetOptionalText(keywords);
        CssClasses = $"{BootstrapIconUtility.Icon()} {BootstrapIconUtility.Icon(iconName)}";
        CssKey = CssClasses;
        Text = GetOptionalText(text) ?? enumWordBoundary.Replace(iconName.ToString(), " ");
    }

    /// <summary>Creates an item from the CSS classes used to render an icon.</summary>
    public IconPickerItem(string customIconName, string? text = null, string? category = null, string? keywords = null)
    {
        if (string.IsNullOrWhiteSpace(customIconName))
            throw new ArgumentException("At least one icon CSS class is required.", nameof(customIconName));

        CustomIconName = customIconName;
        Category = GetOptionalText(category);
        Keywords = GetOptionalText(keywords);
        CssClasses = customIconName;
        CssKey = GetCssKey(customIconName);

        var name = GetCssTokens(customIconName)[^1];
        if (name.StartsWith("bi-", StringComparison.Ordinal) || name.StartsWith("fa-", StringComparison.Ordinal))
            name = name[3..];

        Text = GetOptionalText(text) ?? FormatName(name);
    }

    /// <summary>Gets the Bootstrap icon, when the item was created from <see cref="BlazorBootstrap.IconName" />.</summary>
    public IconName? IconName { get; }

    /// <summary>Gets the CSS classes, when the item was created from CSS classes.</summary>
    public string? CustomIconName { get; }

    /// <summary>Gets the visible and accessible name of the icon.</summary>
    public string Text { get; }

    /// <summary>Gets the optional category.</summary>
    public string? Category { get; }

    /// <summary>Gets the optional search keywords.</summary>
    public string? Keywords { get; }

    internal string CssClasses { get; }

    internal string CssKey { get; }

    internal string[] AdditionalCategories { get; init; } = Array.Empty<string>();

    internal bool Matches(string term, CompareInfo comparer)
    {
        return Contains(Text) || Contains(Keywords) || Contains(CssClasses) || Contains(IconName?.ToString());

        bool Contains(string? value) =>
            value is not null && comparer.IndexOf(value, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    }

    internal static string GetCssKey(string value) =>
        string.Join(" ", GetCssTokens(value).Distinct(StringComparer.Ordinal).OrderBy(token => token, StringComparer.Ordinal));

    private static string[] GetCssTokens(string value) => value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    private static string FormatName(string name) =>
        CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('-', ' ').Replace('_', ' '));

    private static string? GetOptionalText(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
