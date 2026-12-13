using System.Text;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace BlazorBootstrap.IconPicker.CatalogGenerator;

internal static class CatalogGenerator
{
    #region Constants

    private const string ToolPath = "tools/BlazorBootstrap.IconPicker.CatalogGenerator";

    #endregion

    #region Methods

    #region Internal Methods

    internal static (string Version, int IconCount, int CategoryCount) Generate(string source, string output)
    {
        var version = ReadVersion(Path.Combine(source, "hugo.yml"));
        var pages = Path.Combine(source, "docs", "content", "icons");
        var names = Directory.EnumerateFiles(Path.Combine(source, "icons"), "*.svg")
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .Order(StringComparer.Ordinal)
            .ToArray();

        if (names.Length == 0)
            throw new InvalidDataException($"{source}: no Bootstrap Icons SVG files.");

        var icons = names.Select(name => ReadMetadata(name, Path.Combine(pages, $"{name}.md"))).ToArray();
        var categories = GetCanonicalCategories(icons);
        var license = File.ReadAllLines(Path.Combine(source, "LICENSE"));
        var catalog = BuildCatalog(version, icons, categories, license);

        File.WriteAllText(output, catalog, new UTF8Encoding(false));
        return (version, icons.Length, categories.Count);
    }

    #endregion

    #region Private Methods

    private static string ReadVersion(string path)
    {
        using var reader = File.OpenText(path);
        var settings = ReadMapping(path, reader);

        if (settings.Children.TryGetValue(new YamlScalarNode("params"), out var parameters)
            && parameters is YamlMappingNode mapping
            && mapping.Children.TryGetValue(new YamlScalarNode("version"), out var node)
            && node is YamlScalarNode { Value: string version }
            && version.Length > 0
            && !version.Any(char.IsWhiteSpace))
            return version;

        throw new InvalidDataException($"{path}: expected a version in params.version.");
    }

    private static IconMetadata ReadMetadata(string name, string path)
    {
        var lines = File.ReadAllLines(path);
        if (lines.Length == 0 || lines[0] != "---")
            throw new InvalidDataException($"{path}: missing YAML front matter.");

        var end = Array.IndexOf(lines, "---", 1);
        if (end == -1)
            throw new InvalidDataException($"{path}: unterminated YAML front matter.");

        using var reader = new StringReader(string.Join('\n', lines[1..end]));
        var metadata = ReadMapping(path, reader);
        return new IconMetadata(name, ReadList(metadata, "categories", path), ReadList(metadata, "tags", path));
    }

    private static YamlMappingNode ReadMapping(string path, TextReader reader)
    {
        var stream = new YamlStream();

        try
        {
            stream.Load(reader);
        }
        catch (YamlException ex)
        {
            throw new InvalidDataException($"{path}: {ex.Message}", ex);
        }

        if (stream.Documents.Count == 1 && stream.Documents[0].RootNode is YamlMappingNode mapping)
            return mapping;

        throw new InvalidDataException($"{path}: expected a YAML mapping.");
    }

    private static string[] ReadList(YamlMappingNode mapping, string key, string path)
    {
        if (!mapping.Children.TryGetValue(new YamlScalarNode(key), out var node) || node is YamlScalarNode { Value: null or "" })
            return [];

        if (node is not YamlSequenceNode sequence)
            throw new InvalidDataException($"{path}: {key} must be a list of strings.");

        return sequence.Children.Select(entry =>
        {
            // Read scalar text directly so unquoted tags such as "no" and "on" stay strings.
            if (entry is not YamlScalarNode { Value: string text } || string.IsNullOrWhiteSpace(text) || text.IndexOfAny(['\t', '\r', '\n', '|']) >= 0)
                throw new InvalidDataException($"{path}: invalid entry in {key}.");

            return text;
        }).ToArray();
    }

    private static Dictionary<string, string> GetCanonicalCategories(IEnumerable<IconMetadata> icons) =>
        icons.SelectMany(icon => icon.Categories)
            .GroupBy(category => category, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                // Prefer the most frequent upstream spelling, breaking ties ordinally.
                group => group.GroupBy(category => category, StringComparer.Ordinal)
                    .OrderByDescending(spelling => spelling.Count())
                    .ThenBy(spelling => spelling.Key, StringComparer.Ordinal)
                    .First().Key,
                StringComparer.OrdinalIgnoreCase);

    private static string BuildCatalog(string version, IEnumerable<IconMetadata> icons, IReadOnlyDictionary<string, string> categories, IEnumerable<string> license)
    {
        var text = new StringBuilder();
        text.Append($"# Generated by {ToolPath} from twbs/icons v{version}.\n");
        text.Append($"# https://github.com/twbs/icons/tree/v{version}\n");
        text.Append("# Columns: icon name, categories separated by | (primary first), keywords.\n");
        text.Append("# Empty trailing columns are omitted.\n#\n");

        foreach (var line in license)
            text.Append(line.Length == 0 ? "#" : $"# {line}").Append('\n');
        text.Append("#\n");

        foreach (var icon in icons)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var labels = icon.Categories.Select(category => categories[category]).Where(seen.Add);
            var row = string.Join('\t', icon.Name, string.Join('|', labels), string.Join(", ", icon.Tags));
            text.Append(row.TrimEnd('\t')).Append('\n');
        }

        return text.ToString();
    }

    #endregion

    #endregion

    private sealed record IconMetadata(string Name, string[] Categories, string[] Tags);
}
