namespace BlazorBootstrap.IconPicker.CatalogGenerator;

/// <summary>
/// Generates the IconPicker metadata from a local checkout of the Bootstrap Icons source repository.
/// </summary>
public static class Program
{
    #region Constants

    private const string ToolName = "BlazorBootstrap.IconPicker.CatalogGenerator";
    private const string Usage = $"Usage: {ToolName} <twbs/icons source directory> [--output <TSV file>].";

    #endregion

    #region Methods

    #region Public Methods

    public static int Main(string[] args)
    {
        if (args is ["--help"] or ["-h"])
        {
            Console.WriteLine(Usage);
            return 0;
        }

        try
        {
            var (source, output) = args switch
            {
                [var folder] when !folder.StartsWith('-') => (folder, GetDefaultOutput()),
                [var folder, "--output", var path] when !folder.StartsWith('-') => (folder, path),
                ["--output", var path, var folder] when !folder.StartsWith('-') => (folder, path),
                _ => throw new ArgumentException(Usage)
            };

            var (version, iconCount, categoryCount) = CatalogGenerator.Generate(Path.GetFullPath(source), Path.GetFullPath(output));
            Console.WriteLine($"{ToolName}: generated {iconCount} icons across {categoryCount} categories (Bootstrap Icons {version}).");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"error ICON001: {ex.Message}");
            return 1;
        }
    }

    #endregion

    #region Private Methods

    private static string GetDefaultOutput()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "blazorbootstrap.sln")))
                return Path.Combine(directory.FullName, "blazorbootstrap", "Components", "Form", "IconPicker", "BootstrapIconsMetadata.tsv");
        }

        throw new ArgumentException("The Blazor Bootstrap solution was not found. Specify --output <TSV file>.");
    }

    #endregion

    #endregion
}
