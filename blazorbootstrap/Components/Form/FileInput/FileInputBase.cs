namespace BlazorBootstrap;

public abstract class FileInputBase : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private const string AllowedFileTypesToken = "{AllowedFileTypes}";
    private const string DefaultInvalidFileTypeErrorMessage = "{FileName}: the file extension is not allowed.";
    private const string DefaultMaxFileCountErrorMessage = "{FileName}: the maximum number of files has been reached.";
    private const string DefaultMaxFileSizeErrorMessage = "{FileName}: the file exceeds the maximum allowed size.";
    private const string DefaultSingleFileErrorMessage = "Only one file can be selected.";
    private const string FileNameToken = "{FileName}";
    private const string MaxFileCountToken = "{MaxFileCount}";
    private const string MaxFileSizeToken = "{MaxFileSize}";

    protected readonly List<IBrowserFile> files = new();

    protected readonly List<string> validationErrors = new();

    #endregion

    #region Methods

    #region Protected Methods

    protected string GetFileValidationError(IBrowserFile file)
    {
        if (MaxFileSize.HasValue && file.Size > MaxFileSize.Value)
            return FormatValidationMessage(maxFileSizeErrorMessage,
                (FileNameToken, file.Name),
                (MaxFileSizeToken, MaxFileSize.Value.ToString()));

        if (NormalizedAllowedFileTypes.Count > 0 && !NormalizedAllowedFileTypes.Contains(NormalizeExtension(Path.GetExtension(file.Name))))
            return FormatValidationMessage(invalidFileTypeErrorMessage,
                (AllowedFileTypesToken, Accept),
                (FileNameToken, file.Name));

        return string.Empty;
    }

    private protected string GetRemoveFileAriaLabel(IBrowserFile file) =>
        FormatText(nameof(RemoveFileAriaLabelFormat), RemoveFileAriaLabelFormat, t => t.FileInputRemoveFileAriaLabelFormat, file.Name);

    protected async Task OnInputFileChangedAsync(InputFileChangeEventArgs e)
    {
        validationErrors.Clear();

        var selectedFiles = Multiple ? e.GetMultipleFiles(int.MaxValue) : new List<IBrowserFile> { e.File };
        var hasChanged = false;

        if (!Multiple)
        {
            files.Clear();
            hasChanged = true;

            if (e.FileCount > 1)
                validationErrors.Add(singleFileErrorMessage);
        }

        foreach (var selectedFile in selectedFiles)
        {
            if (MaxFileCount.HasValue && files.Count >= MaxFileCount.Value)
            {
                validationErrors.Add(FormatValidationMessage(maxFileCountErrorMessage,
                    (FileNameToken, selectedFile.Name),
                    (MaxFileCountToken, MaxFileCount.Value.ToString())));
                continue;
            }

            var validationError = GetFileValidationError(selectedFile);
            if (!string.IsNullOrEmpty(validationError))
            {
                validationErrors.Add(validationError);
                continue;
            }

            files.Add(selectedFile);
            hasChanged = true;
        }

        if (hasChanged)
            await FilesChanged.InvokeAsync(files.AsReadOnly());
    }

    protected string NormalizeExtension(string? extension) => extension?.Trim().TrimStart('.').ToUpperInvariant() ?? string.Empty;

    protected async Task RemoveFileAsync(IBrowserFile file)
    {
        if (!files.Remove(file))
            return;

        await FilesChanged.InvokeAsync(files.AsReadOnly());
    }

    #endregion

    #region Private Methods

    private static string FormatValidationMessage(string template, params (string Token, string Value)[] tokens)
    {
        foreach (var token in tokens)
            template = template.Replace(token.Token, token.Value, StringComparison.Ordinal);

        return template;
    }

    #endregion

    #endregion

    #region Properties, Indexers

    protected string Accept => string.Join(',', NormalizedAllowedFileTypes.Select(fileType => $".{fileType.ToLowerInvariant()}"));

    protected HashSet<string> NormalizedAllowedFileTypes =>
        AllowedFileTypes?
            .Select(NormalizeExtension)
            .Where(fileType => !string.IsNullOrWhiteSpace(fileType))
            .ToHashSet(StringComparer.OrdinalIgnoreCase)
        ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets or sets the allowed file extensions.
    /// <para>An empty collection allows all extensions. Values may include a leading dot and are matched without regard to case.</para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the file extensions accepted by the picker. Null or an empty collection permits every extension.")]
    [Parameter]
    public IEnumerable<string>? AllowedFileTypes { get; set; }

    /// <summary>
    /// Gets or sets the accessible label for the file selection area.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue("Select files")]
    [Description("Gets or sets the accessible label for the file selection area.")]
    [Parameter]
    public string AriaLabel { get; set; } = "Select files";

    private protected string ariaLabel => GetText(nameof(AriaLabel), AriaLabel, t => t.FileInputAriaLabel);

    /// <summary>
    /// This event fires when the selected files change.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Fires after accepted files are added or removed and supplies the current read-only file list.")]
    [Parameter]
    public EventCallback<IReadOnlyList<IBrowserFile>> FilesChanged { get; set; }

    /// <summary>
    /// Gets or sets the hint text displayed below the component.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets supplementary text displayed below the file selection area.")]
    [Parameter]
    public string? HintText { get; set; }

    /// <summary>
    /// Gets or sets the invalid file type validation message template.
    /// <para>Supported tokens: {FileName} and {AllowedFileTypes}.</para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(DefaultInvalidFileTypeErrorMessage)]
    [Description("Gets or sets the message template used when a selected file extension is not allowed. Supports {FileName} and {AllowedFileTypes} tokens.")]
    [Parameter]
    public string InvalidFileTypeErrorMessage { get; set; } = DefaultInvalidFileTypeErrorMessage;

    private string invalidFileTypeErrorMessage => GetText(nameof(InvalidFileTypeErrorMessage), InvalidFileTypeErrorMessage, t => t.FileInputInvalidFileTypeErrorMessage);

    /// <summary>
    /// Gets or sets the maximum number of selected files.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the maximum number of accepted files. Null does not impose a file-count limit.")]
    [Parameter]
    public int? MaxFileCount { get; set; }

    /// <summary>
    /// Gets or sets the maximum file count validation message template.
    /// <para>Supported tokens: {FileName} and {MaxFileCount}.</para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(DefaultMaxFileCountErrorMessage)]
    [Description("Gets or sets the message template used when a file exceeds the configured file-count limit. Supports {FileName} and {MaxFileCount} tokens.")]
    [Parameter]
    public string MaxFileCountErrorMessage { get; set; } = DefaultMaxFileCountErrorMessage;

    private string maxFileCountErrorMessage => GetText(nameof(MaxFileCountErrorMessage), MaxFileCountErrorMessage, t => t.FileInputMaxFileCountErrorMessage);

    /// <summary>
    /// Gets or sets the maximum allowed file size in bytes.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the maximum accepted file size in bytes. Null does not impose a size limit.")]
    [Parameter]
    public long? MaxFileSize { get; set; }

    /// <summary>
    /// Gets or sets the maximum file size validation message template.
    /// <para>Supported tokens: {FileName} and {MaxFileSize}.</para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(DefaultMaxFileSizeErrorMessage)]
    [Description("Gets or sets the message template used when a file exceeds the configured size limit. Supports {FileName} and {MaxFileSize} tokens.")]
    [Parameter]
    public string MaxFileSizeErrorMessage { get; set; } = DefaultMaxFileSizeErrorMessage;

    private string maxFileSizeErrorMessage => GetText(nameof(MaxFileSizeErrorMessage), MaxFileSizeErrorMessage, t => t.FileInputMaxFileSizeErrorMessage);

    /// <summary>
    /// Gets or sets whether multiple files can be selected.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether users can select multiple files. When false, selecting a file replaces the current selection.")]
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>
    /// Gets or sets the accessible-name format of the button that removes a selected file. {0} is the file name (the validation messages use {FileName} instead).
    /// <para>
    /// Default value is 'Remove {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove {0}")]
    [Description("Gets or sets the accessible-name format of the button that removes a selected file. {0} is the file name (the validation messages use {FileName} instead).")]
    [Parameter]
    public string RemoveFileAriaLabelFormat { get; set; } = "Remove {0}";

    /// <summary>
    /// Gets the currently selected files.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Gets a read-only list of files currently accepted by the component.")]
    public IReadOnlyList<IBrowserFile> SelectedFiles => files.AsReadOnly();

    /// <summary>
    /// Gets or sets the accessible name of the list of selected files.
    /// <para>
    /// Default value is 'Selected files'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Selected files")]
    [Description("Gets or sets the accessible name of the list of selected files.")]
    [Parameter]
    public string SelectedFilesAriaLabel { get; set; } = "Selected files";

    private protected string selectedFilesAriaLabel => GetText(nameof(SelectedFilesAriaLabel), SelectedFilesAriaLabel, t => t.FileInputSelectedFilesAriaLabel);

    /// <summary>
    /// Gets or sets the single-file selection validation message template.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(DefaultSingleFileErrorMessage)]
    [Description("Gets or sets the message shown when users select multiple files while Multiple is false.")]
    [Parameter]
    public string SingleFileErrorMessage { get; set; } = DefaultSingleFileErrorMessage;

    private string singleFileErrorMessage => GetText(nameof(SingleFileErrorMessage), SingleFileErrorMessage, t => t.FileInputSingleFileErrorMessage);

    #endregion
}
