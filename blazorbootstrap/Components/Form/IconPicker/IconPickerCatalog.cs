namespace BlazorBootstrap;

internal static class IconPickerCatalog
{
    private static readonly IconPickerItem[] allItems = CreateDefaultItems();

    private static readonly Dictionary<IconName, IconPickerItem> itemsByName = allItems
        .ToDictionary(item => item.IconName!.Value);

    private static readonly ILookup<string, IconPickerItem> itemsByCss = allItems
        .ToLookup(item => item.CssKey, StringComparer.Ordinal);

    internal static readonly IconPickerItem[] DefaultCssItems = itemsByCss.Select(CreateDisplayItem).ToArray();

    private static IconPickerItem CreateDisplayItem(IGrouping<string, IconPickerItem> group)
    {
        var item = group.First();
        var aliases = group.Skip(1).Select(alias => $"{alias.Text}, {alias.IconName}").ToArray();
        if (aliases.Length == 0)
            return item;

        var keywords = string.Join(", ", aliases.Prepend(item.Keywords).Where(text => !string.IsNullOrWhiteSpace(text)));
        return new IconPickerItem(item.IconName!.Value, item.Text, item.Category, keywords)
        {
            AdditionalCategories = item.AdditionalCategories
        };
    }

    private static IconPickerItem[] CreateDefaultItems()
    {
        var metadata = LoadMetadata();
        return Enum.GetValues<IconName>()
            .Select(name => (Name: name, CssName: BootstrapIconUtility.ToIconName(name)))
            .Where(icon => !string.IsNullOrEmpty(icon.CssName))
            .Select(icon =>
            {
                if (!metadata.TryGetValue(icon.CssName, out var entry))
                    return new IconPickerItem(icon.Name);

                return new IconPickerItem(icon.Name, category: entry.Categories.FirstOrDefault(), keywords: entry.Keywords)
                {
                    AdditionalCategories = entry.Categories.Length > 1 ? entry.Categories[1..] : Array.Empty<string>()
                };
            })
            .OrderBy(item => item.Category is null)
            .ThenBy(item => item.Category, StringComparer.Ordinal)
            .ToArray();
    }

    private static Dictionary<string, (string[] Categories, string Keywords)> LoadMetadata()
    {
        using var stream = typeof(IconPickerCatalog).Assembly.GetManifestResourceStream("BlazorBootstrap.BootstrapIconsMetadata.tsv")
            ?? throw new InvalidOperationException("The Bootstrap Icons metadata resource is missing.");
        using var reader = new StreamReader(stream);
        var metadata = new Dictionary<string, (string[] Categories, string Keywords)>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } line)
        {
            if (line.Length == 0 || line[0] == '#')
                continue;

            var columns = line.Split('\t', 3);
            var categories = columns.Length > 1 ? columns[1].Split('|', StringSplitOptions.RemoveEmptyEntries) : Array.Empty<string>();
            var keywords = columns.Length > 2 ? columns[2] : string.Empty;
            metadata.Add(columns[0], (categories, keywords));
        }
        return metadata;
    }

    internal static IconPickerItem? Find(IconName name) => itemsByName.GetValueOrDefault(name);

    internal static IconPickerItem? Find(string cssKey) => itemsByCss[cssKey].FirstOrDefault();

    internal static IconName? GetIconName(IconPickerItem item)
    {
        if (item.IconName is { } name)
            return name;

        var matches = itemsByCss[item.CssKey];
        return matches.Count() == 1 ? matches.First().IconName : null;
    }
}
