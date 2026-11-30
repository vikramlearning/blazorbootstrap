namespace BlazorBootstrap;

/// <summary>
/// Provides a dependency-free rich-text editing control with a grouped Bootstrap toolbar.
/// </summary>
public partial class RichTextEditor : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private const string disabledToolbarOverlayStyle = "cursor: not-allowed; z-index: 1;";

    private static readonly string[] defaultAllowedImageFileTypes = { "jpg", "jpeg", "png", "gif", "webp" };
    private static readonly HashSet<string> fontFamilies = new(StringComparer.Ordinal) { "Inter", "Arial", "Georgia", "Courier New" };
    private static readonly IReadOnlyDictionary<string, string> fontSizes = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["2"] = "12 px",
        ["3"] = "14 px",
        ["4"] = "16 px",
        ["5"] = "18 px",
        ["6"] = "24 px"
    };
    private static readonly HashSet<string> safeImageFileTypes = new(StringComparer.OrdinalIgnoreCase) { "jpg", "jpeg", "png", "gif", "webp" };
    private FieldIdentifier fieldIdentifier;
    private string? imageUploadError;
    private bool isImageModalMounted;
    private bool isImageUploadInProgress;
    private bool isLinkModalMounted;
    private bool isTableModalMounted;
    private DotNetObjectReference<RichTextEditor>? objRef;
    private RichTextEditorToolbarItem? pendingModalItem;
    private string? pendingToolbarElementId;
    private string? scriptTextsSnapshot;
    private string selectedFontFamily = "Inter";
    private string selectedFontSize = "14 px";
    private CancellationTokenSource uploadCancellationTokenSource = new();

    #endregion

    #region Methods

    #region Protected Override Methods

    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            uploadCancellationTokenSource.Cancel();
            uploadCancellationTokenSource.Dispose();

            if (Id is not null)
                await RichTextEditorJsInterop.DisposeAsync(objRef!, Id);

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            objRef ??= DotNetObjectReference.Create(this);
            var texts = GetScriptTexts();
            scriptTextsSnapshot = GetScriptTextsSnapshot(texts);
            await RichTextEditorJsInterop.InitializeAsync(objRef!, Id!, AllowedLinkDomains, AllowedImageDomains, texts);
        }
        else
        {
            // Send texts again only when a resolved value changed, for example after a culture change.
            var texts = GetScriptTexts();
            var snapshot = GetScriptTextsSnapshot(texts);
            if (snapshot != scriptTextsSnapshot)
            {
                scriptTextsSnapshot = snapshot;
                await RichTextEditorJsInterop.SetTextsAsync(Id!, texts);
            }
        }

        if (pendingModalItem is RichTextEditorToolbarItem item && pendingToolbarElementId is not null)
        {
            var toolbarElementId = pendingToolbarElementId;
            pendingModalItem = null;
            pendingToolbarElementId = null;

            if (IsToolbarItemVisible(item) && IsModalMounted(item))
                await RichTextEditorJsInterop.ExecuteAsync(objRef!, Id!, toolbarElementId, item.ToCommandName()!, string.Empty);
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override void OnInitialized()
    {
        AdditionalAttributes ??= new Dictionary<string, object>();

        if (ValueExpression is not null)
            fieldIdentifier = FieldIdentifier.Create(ValueExpression);

        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (objRef is not null && Id is not null)
        {
            await HideModalIfUnavailableAsync(RichTextEditorToolbarItem.Link, "insert-link-modal");
            await HideModalIfUnavailableAsync(RichTextEditorToolbarItem.Image, "insert-image-modal");
            await HideModalIfUnavailableAsync(RichTextEditorToolbarItem.Table, "insert-table-modal");
        }

        await base.OnParametersSetAsync();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Clears the editor content.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Clears the editor HTML content through the editor module.")]
    public Task ClearAsync() => RichTextEditorJsInterop.ClearAsync(objRef!, Id!);

    /// <summary>
    /// Focuses the editable area.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Moves keyboard focus to the editable area.")]
    public Task FocusAsync() => RichTextEditorJsInterop.FocusAsync(objRef!, Id!);

    /// <summary>
    /// Handles a browser notification after a lazily rendered editor modal has closed.
    /// </summary>
    /// <param name="modalName">The closed modal identifier.</param>
    [AddedVersion("4.0.0")]
    [Description("Handles a browser notification after a lazily rendered editor modal has closed.")]
    [JSInvokable]
    public Task OnEditorModalClosedAsync(string modalName)
    {
        switch (modalName)
        {
            case "link":
                isLinkModalMounted = false;
                break;
            case "image":
                isImageModalMounted = false;
                isImageUploadInProgress = false;
                imageUploadError = null;
                ResetImageUploadCancellation();
                break;
            case "table":
                isTableModalMounted = false;
                break;
        }

        return InvokeAsync(StateHasChanged);
    }



    /// <summary>
    /// Raises the transient editor status callback.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Raises the transient editor status callback.")]
    [JSInvokable]
    public Task OnEditorStatusChangedAsync(string status) => StatusChanged.InvokeAsync(status);

    /// <summary>
    /// Raises the committed editor value callback using the same normalized text and metrics shown in the editor footer.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Raises the committed editor value callback with the normalized text and metrics shown in the editor footer.")]
    [JSInvokable]
    public async Task OnEditorValueChangedAsync(string html, string text, int characterCount, int wordCount)
    {
        imageUploadError = null;
        await ValueChanged.InvokeAsync(new RichTextEditorChange(html, text, characterCount, wordCount));

        if (ValueExpression is not null)
            EditContext?.NotifyFieldChanged(fieldIdentifier);
    }

    /// <summary>
    /// Executes a command requested by a child toolbar button.
    /// </summary>
    /// <param name="toolbarElementId">The invoking toolbar element identifier.</param>
    /// <param name="item">The toolbar item to execute.</param>
    [AddedVersion("4.0.0")]
    [Description("Executes a command requested by a child toolbar button.")]
    public async Task OnToolbarButtonClickAsync(string toolbarElementId, RichTextEditorToolbarItem item)
    {
        if (Disabled)
            return;

        if (IsModalToolbarItem(item))
        {
            if (!IsToolbarItemVisible(item))
                return;

            MountModal(item);
            pendingModalItem = item;
            pendingToolbarElementId = toolbarElementId;
            await InvokeAsync(StateHasChanged);
            return;
        }

        await RichTextEditorJsInterop.ExecuteAsync(objRef!, Id!, toolbarElementId, item.ToCommandName()!, string.Empty);
    }

    #endregion

    #region Internal Methods

    internal bool IsAnyToolbarItemVisible(params RichTextEditorToolbarItem[] items) => ToolbarItems is null || items.Any(IsToolbarItemVisible);

    internal bool IsToolbarItemVisible(RichTextEditorToolbarItem item) => ToolbarItems is null || ToolbarItems.Contains(item);

    /// <summary>
    /// Gets the resolved tooltip and accessible name of a toolbar button.
    /// </summary>
    internal string GetToolbarButtonTitle(RichTextEditorToolbarItem item) => item switch
    {
        RichTextEditorToolbarItem.Print => printButtonTitle,
        RichTextEditorToolbarItem.Undo => undoButtonTitle,
        RichTextEditorToolbarItem.Redo => redoButtonTitle,
        RichTextEditorToolbarItem.Bold => boldButtonTitle,
        RichTextEditorToolbarItem.Italic => italicButtonTitle,
        RichTextEditorToolbarItem.Underline => underlineButtonTitle,
        RichTextEditorToolbarItem.Strikethrough => strikethroughButtonTitle,
        RichTextEditorToolbarItem.Subscript => subscriptButtonTitle,
        RichTextEditorToolbarItem.Superscript => superscriptButtonTitle,
        RichTextEditorToolbarItem.AlignLeft => alignLeftButtonTitle,
        RichTextEditorToolbarItem.AlignCenter => alignCenterButtonTitle,
        RichTextEditorToolbarItem.AlignRight => alignRightButtonTitle,
        RichTextEditorToolbarItem.AlignJustify => alignJustifyButtonTitle,
        RichTextEditorToolbarItem.Indent => indentButtonTitle,
        RichTextEditorToolbarItem.Outdent => outdentButtonTitle,
        RichTextEditorToolbarItem.OrderedList => orderedListButtonTitle,
        RichTextEditorToolbarItem.UnorderedList => unorderedListButtonTitle,
        RichTextEditorToolbarItem.Link => insertLinkButtonTitle,
        RichTextEditorToolbarItem.Image => insertImageButtonTitle,
        RichTextEditorToolbarItem.HorizontalRule => insertHorizontalRuleButtonTitle,
        RichTextEditorToolbarItem.Table => insertTableButtonTitle,
        RichTextEditorToolbarItem.Blockquote => blockquoteButtonTitle,
        RichTextEditorToolbarItem.CodeBlock => codeBlockButtonTitle,
        RichTextEditorToolbarItem.ClearFormatting => clearFormattingButtonTitle,
        RichTextEditorToolbarItem.Fullscreen => fullscreenButtonTitle,
        _ => item.ToIconLabel()
    };

    #endregion

    #region Private Methods

    private static bool HasExpectedImageContentType(string? contentType, string extension) =>
        extension switch
        {
            "jpg" or "jpeg" => string.Equals(contentType, "image/jpeg", StringComparison.OrdinalIgnoreCase),
            "png" => string.Equals(contentType, "image/png", StringComparison.OrdinalIgnoreCase),
            "gif" => string.Equals(contentType, "image/gif", StringComparison.OrdinalIgnoreCase),
            "webp" => string.Equals(contentType, "image/webp", StringComparison.OrdinalIgnoreCase),
            _ => false
        };

    private static async Task<bool> HasExpectedImageSignatureAsync(IBrowserFile file, string extension, CancellationToken cancellationToken)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream(file.Size, cancellationToken);
        var bytesRead = await stream.ReadAsync(header.AsMemory(), cancellationToken);

        return extension switch
        {
            "jpg" or "jpeg" => bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            "png" => bytesRead >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            "gif" => bytesRead >= 6 && header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38 && (header[4] == 0x37 || header[4] == 0x39) && header[5] == 0x61,
            "webp" => bytesRead >= 12 && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }

    /// <summary>
    /// Closes a mounted modal when its associated toolbar item is no longer available.
    /// </summary>
    /// <param name="item">The toolbar item associated with the modal.</param>
    /// <param name="modalId">The editor-scoped modal identifier.</param>
    private async Task HideModalIfUnavailableAsync(RichTextEditorToolbarItem item, string modalId)
    {
        if (IsToolbarItemVisible(item) || !IsModalMounted(item))
            return;

        await RichTextEditorJsInterop.HideModalAsync(Id!, modalId);
    }

    private bool IsAllowedHttpsImageUrl(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || !string.IsNullOrEmpty(uri.UserInfo)
            || string.IsNullOrWhiteSpace(uri.Host))
            return false;

        var configuredDomains = AllowedImageDomains?.Where(domain => !string.IsNullOrWhiteSpace(domain)).ToArray() ?? Array.Empty<string>();
        if (configuredDomains.Length == 0)
            return true;

        var host = uri.Host.TrimEnd('.');
        return configuredDomains
            .Select(NormalizeDomain)
            .Where(domain => domain is not null)
            .Any(domain => host.Equals(domain, StringComparison.OrdinalIgnoreCase) || host.EndsWith($".{domain}", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Determines whether the modal associated with a toolbar item is currently rendered.
    /// </summary>
    /// <param name="item">The toolbar item to evaluate.</param>
    /// <returns><see langword="true" /> when the associated modal is mounted; otherwise, <see langword="false" />.</returns>
    private bool IsModalMounted(RichTextEditorToolbarItem item) => item switch
    {
        RichTextEditorToolbarItem.Link => isLinkModalMounted,
        RichTextEditorToolbarItem.Image => isImageModalMounted,
        RichTextEditorToolbarItem.Table => isTableModalMounted,
        _ => false
    };

    /// <summary>
    /// Determines whether a toolbar item opens a lazily rendered modal.
    /// </summary>
    /// <param name="item">The toolbar item to evaluate.</param>
    /// <returns><see langword="true" /> when the item opens a modal; otherwise, <see langword="false" />.</returns>
    private static bool IsModalToolbarItem(RichTextEditorToolbarItem item) => item is RichTextEditorToolbarItem.Link or RichTextEditorToolbarItem.Image or RichTextEditorToolbarItem.Table;

    /// <summary>
    /// Marks the modal associated with a toolbar item for rendering.
    /// </summary>
    /// <param name="item">The toolbar item whose modal should be mounted.</param>
    private void MountModal(RichTextEditorToolbarItem item)
    {
        switch (item)
        {
            case RichTextEditorToolbarItem.Link:
                isLinkModalMounted = true;
                break;
            case RichTextEditorToolbarItem.Image:
                isImageModalMounted = true;
                break;
            case RichTextEditorToolbarItem.Table:
                isTableModalMounted = true;
                break;
        }
    }

    private static string? NormalizeDomain(string domain)
    {
        var candidate = domain.Trim().TrimEnd('.');
        if (candidate.StartsWith("*.", StringComparison.Ordinal))
            candidate = candidate[2..];
        if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
            candidate = uri.Host;
        return Uri.CheckHostName(candidate) is UriHostNameType.Dns or UriHostNameType.IPv4 or UriHostNameType.IPv6 ? candidate : null;
    }

    private async Task OnFontFamilyClickAsync(string fontFamily)
    {
        if (Disabled || !fontFamilies.Contains(fontFamily))
            return;

        selectedFontFamily = fontFamily;
        await RichTextEditorJsInterop.ExecuteAsync(objRef!, Id!, FontFamilyButtonId, RichTextEditorToolbarItem.FontFamily.ToCommandName()!, fontFamily);
    }

    private async Task OnFontSizeClickAsync(string fontSize)
    {
        if (Disabled || !fontSizes.TryGetValue(fontSize, out var fontSizeLabel))
            return;

        selectedFontSize = fontSizeLabel;
        await RichTextEditorJsInterop.ExecuteAsync(objRef!, Id!, FontSizeButtonId, RichTextEditorToolbarItem.FontSize.ToCommandName()!, fontSize);
    }

    private async Task OnImageFileChangedAsync(InputFileChangeEventArgs e)
    {
        imageUploadError = null;
        var cancellationToken = ResetImageUploadCancellation();
        await SetImageUploadInProgressAsync(true);

        try
        {
            var file = e.File;

            if (ImageUploadHandler is null)
            {
                await SetImageUploadErrorAsync(imageUploadHandlerMissingText);
                return;
            }

            if (MaxImageFileSize <= 0)
            {
                await SetImageUploadErrorAsync(maxImageFileSizeInvalidText);
                return;
            }

            var extension = Path.GetExtension(file.Name).TrimStart('.').ToLowerInvariant();
            if (!NormalizedAllowedImageFileTypes.Contains(extension))
            {
                await SetImageUploadErrorAsync(imageTypeNotAllowedText);
                return;
            }

            if (file.Size == 0 || file.Size > MaxImageFileSize)
            {
                await SetImageUploadErrorAsync(imageTooLargeText);
                return;
            }

            if (!HasExpectedImageContentType(file.ContentType, extension))
            {
                await SetImageUploadErrorAsync(imageContentTypeInvalidText);
                return;
            }

            if (!await HasExpectedImageSignatureAsync(file, extension, cancellationToken))
            {
                await SetImageUploadErrorAsync(imageContentMismatchText);
                return;
            }

            var request = new RichTextEditorImageUploadRequest(file, string.Empty, cancellationToken);
            var result = await ImageUploadHandler.Invoke(request);

            if (cancellationToken.IsCancellationRequested || !isImageModalMounted)
                return;

            if (result is null || !IsAllowedHttpsImageUrl(result.Url))
            {
                await SetImageUploadErrorAsync(imageUploadUrlNotPermittedText);
                return;
            }

            if (cancellationToken.IsCancellationRequested || !isImageModalMounted)
                return;

            if (!await RichTextEditorJsInterop.PrepareUploadedImageAsync(Id!, result.Url))
            {
                await SetImageUploadErrorAsync(uploadedImageLoadFailedText);
                return;
            }

            if (!cancellationToken.IsCancellationRequested && isImageModalMounted)
                await OnEditorStatusChangedAsync(imageUploadedStatusText);
        }
        catch (OperationCanceledException)
        {
            // A newer upload or disposal cancelled this request.
        }
        catch (Exception)
        {
            await SetImageUploadErrorAsync(imageUploadFailedText);
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested && isImageModalMounted)
                await SetImageUploadInProgressAsync(false);
        }
    }
    /// <summary>
    /// Cancels the current image upload and creates a token for the next upload.
    /// </summary>
    /// <returns>A cancellation token for the next image upload.</returns>
    private CancellationToken ResetImageUploadCancellation()
    {
        uploadCancellationTokenSource.Cancel();
        uploadCancellationTokenSource.Dispose();
        uploadCancellationTokenSource = new CancellationTokenSource();
        return uploadCancellationTokenSource.Token;
    }

    private async Task SetImageUploadErrorAsync(string message)
    {
        imageUploadError = message;
        await RichTextEditorJsInterop.ShowImageUploadErrorAsync(Id!, message);
        await OnEditorStatusChangedAsync(message);
    }

    private Task SetImageUploadInProgressAsync(bool value)
    {
        isImageUploadInProgress = value;
        return InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Resolves a one-argument format the script applies. The script replaces only a literal {0}, so a format with
    /// any other brace (such as {0:N0}, {1} or {{) falls back to the app-wide format, then to English.
    /// </summary>
    private string GetScriptFormat(string parameterName, string? parameterValue, Func<BlazorBootstrapTexts, string?> appText)
    {
        var format = GetText(parameterName, parameterValue, appText);

        if (IsScriptFormat(format))
            return format;

        var appFormat = appText(Texts);

        if (!string.IsNullOrWhiteSpace(appFormat) && IsScriptFormat(appFormat!))
            return appFormat!;

        return appText(BlazorBootstrapTexts.Default) ?? string.Empty;
    }

    /// <summary>
    /// Gets the resolved texts the editor script renders, keyed by camel-case parameter name.
    /// </summary>
    private Dictionary<string, string> GetScriptTexts() => new()
    {
        ["paragraphText"] = paragraphText,
        ["heading1Text"] = heading1Text,
        ["heading2Text"] = heading2Text,
        ["heading3Text"] = heading3Text,
        ["heading4Text"] = heading4Text,
        ["heading5Text"] = heading5Text,
        ["heading6Text"] = heading6Text,
        ["blockQuoteText"] = blockQuoteText,
        ["codeBlockText"] = codeBlockText,
        ["listItemText"] = listItemText,
        ["tableCellText"] = tableCellText,
        ["tableHeaderText"] = tableHeaderText,
        ["leftAlignedText"] = leftAlignedText,
        ["centeredText"] = centeredText,
        ["rightAlignedText"] = rightAlignedText,
        ["justifiedText"] = justifiedText,
        ["characterCountTextFormat"] = GetScriptFormat(nameof(CharacterCountTextFormat), CharacterCountTextFormat, t => t.RichTextEditorCharacterCountTextFormat),
        ["wordCountTextFormat"] = GetScriptFormat(nameof(WordCountTextFormat), WordCountTextFormat, t => t.RichTextEditorWordCountTextFormat),
        ["insertLinkDialogTitle"] = insertLinkDialogTitle,
        ["editLinkDialogTitle"] = editLinkDialogTitle,
        ["insertLinkSubmitText"] = insertLinkSubmitText,
        ["saveLinkSubmitText"] = saveLinkSubmitText,
        ["linkTextRequiredText"] = linkTextRequiredText,
        ["linkUrlNotAllowedText"] = linkUrlNotAllowedText,
        ["insertImageDialogTitle"] = insertImageDialogTitle,
        ["editImageDialogTitle"] = editImageDialogTitle,
        ["insertImageSubmitText"] = insertImageSubmitText,
        ["saveImageSubmitText"] = saveImageSubmitText,
        ["uploadedImageLoadFailedText"] = uploadedImageLoadFailedText,
        ["imageUrlLoadFailedText"] = imageUrlLoadFailedText,
        ["imageUrlInvalidText"] = imageUrlInvalidText,
        ["imageUrlNotPermittedText"] = imageUrlNotPermittedText,
        ["previewBeforeInsertText"] = previewBeforeInsertText,
        ["imageInsertPositionLostText"] = imageInsertPositionLostText,
        ["imageSizeInvalidText"] = imageSizeInvalidText,
        ["tableSizeInvalidText"] = tableSizeInvalidText,
        ["tableHeaderCellTextFormat"] = GetScriptFormat(nameof(TableHeaderCellTextFormat), TableHeaderCellTextFormat, t => t.RichTextEditorTableHeaderCellTextFormat),
        ["tableBodyCellTextFormat"] = GetScriptFormat(nameof(TableBodyCellTextFormat), TableBodyCellTextFormat, t => t.RichTextEditorTableBodyCellTextFormat),
    };

    /// <summary>
    /// Joins the texts with the unit separator (U+001F), which no text contains, so moving characters between two texts still counts as a change.
    /// </summary>
    private static string GetScriptTextsSnapshot(Dictionary<string, string> texts) => string.Join("\u001F", texts.Values);

    private static bool IsScriptFormat(string format) =>
        format.Replace("{0}", string.Empty, StringComparison.Ordinal).IndexOfAny(new[] { '{', '}' }) < 0;

    #endregion

    #endregion

    #region Properties, Indexers

    private string Accept => string.Join(',', NormalizedAllowedImageFileTypes.Select(fileType => $".{fileType}"));

    /// <summary>Gets or sets the permitted HTTPS image domains. Subdomains are also permitted.</summary>
    /// <remarks>
    /// Default value is <see langword="null" />.
    /// </remarks>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the HTTPS domains permitted for uploaded-image URLs. Subdomains of configured domains are also permitted.")]
    [Parameter]
    public IEnumerable<string>? AllowedImageDomains { get; set; }

    /// <summary>Gets or sets the permitted image file extensions.</summary>
    /// <remarks>
    /// Default value is <see langword="null" />.
    /// </remarks>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets image file extensions accepted by the upload dialog. Null uses the built-in safe image types.")]
    [Parameter]
    public IEnumerable<string>? AllowedImageFileTypes { get; set; }

    /// <summary>Gets or sets the permitted HTTP(S) link domains. Subdomains are also permitted.</summary>
    /// <remarks>
    /// Default value is <see langword="null" />.
    /// </remarks>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the HTTP(S) domains permitted for inserted links. Subdomains of configured domains are also permitted.")]
    [Parameter]
    public IEnumerable<string>? AllowedLinkDomains { get; set; }

    /// <summary>Gets or sets the accessible label for the editor.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue("Rich text editor")]
    [Description("Gets or sets the accessible name announced for the editor by assistive technologies.")]
    [Parameter]
    public string AriaLabel { get; set; } = "Rich text editor";

    private string ariaLabel => GetText(nameof(AriaLabel), AriaLabel, t => t.RichTextEditorAriaLabel);

    /// <summary>Gets or sets the delay, in milliseconds, before editor changes are raised.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(300)]
    [Description("Gets or sets the debounce delay, in milliseconds, before editor content changes are raised to ValueChanged.")]
    [Parameter]
    public int DebounceInterval { get; set; } = 300;

    /// <summary>Gets or sets whether the editor is disabled.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether editing is disabled. When true, users cannot change content or invoke toolbar commands.")]
    [Parameter]
    public bool Disabled { get; set; }

    [CascadingParameter]
    private EditContext? EditContext { get; set; }

    private string EditorId => $"{Id}-editor";

    private string FontFamilyButtonId => $"{Id}-font-family";

    private string FontSizeButtonId => $"{Id}-font-size";

    private string ImageInputId => $"{Id}-image-upload-file";

    /// <summary>Gets or sets the image upload handler.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the delegate that uploads a validated image and returns its HTTPS URL for insertion.")]
    [Parameter]
    public RichTextEditorImageUploadDelegate? ImageUploadHandler { get; set; }

    private string InsertTableButtonId => $"{Id}-insert-table";

    /// <summary>Gets or sets the maximum allowed image size in bytes.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(5242880)]
    [Description("Gets or sets the maximum accepted image-upload size in bytes. Larger files are rejected before upload.")]
    [Parameter]
    public long MaxImageFileSize { get; set; } = 5 * 1024 * 1024;

    /// <summary>Gets or sets the maximum plain-text character count.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the maximum plain-text character count. Null does not impose a character limit.")]
    [Parameter]
    public int? MaxLength { get; set; }

    private HashSet<string> NormalizedAllowedImageFileTypes =>
        (AllowedImageFileTypes ?? defaultAllowedImageFileTypes)
            .Select(fileType => fileType.Trim().TrimStart('.').ToLowerInvariant())
            .Where(fileType => safeImageFileTypes.Contains(fileType))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets or sets the placeholder text.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets placeholder text displayed when the editor has no content.")]
    [Parameter]
    public string? Placeholder { get; set; }

    [Inject]
    private RichTextEditorJsInterop RichTextEditorJsInterop { get; set; } = default!;

    /// <summary>Gets or sets whether the editor footer is displayed.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(true)]
    [Description("Gets or sets whether the footer displaying editor metrics is rendered.")]
    [Parameter]
    public bool ShowFooter { get; set; } = true;

    private bool ShouldRenderToolbar => ToolbarItems is null || ToolbarItems.Length > 0;


    /// <summary>Fires for transient editor activity and error status.</summary>
    [AddedVersion("4.0.0")]
    [Description("Fires for transient editor activity and error status, such as image-upload progress or validation failures.")]
    [Parameter]
    public EventCallback<string> StatusChanged { get; set; }

    /// <summary>
    /// Gets or sets the toolbar items.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the toolbar commands available to users. Null displays the complete built-in toolbar.")]
    [Parameter]
    public RichTextEditorToolbarItem[]? ToolbarItems { get; set; }

    /// <summary>Gets or sets the HTML value.</summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the editor HTML content bound to the component.")]
    [Parameter]
    public string Value { get; set; } = string.Empty;

    /// <summary>Fires after the editor commits a content change.</summary>
    [AddedVersion("4.0.0")]
    [Description("Fires after debounced editor content changes and supplies HTML, normalized text, and character metrics.")]
    [Parameter]
    public EventCallback<RichTextEditorChange> ValueChanged { get; set; }

    /// <summary>Gets or sets the expression that identifies the bound value.</summary>
    /// <remarks>
    /// Default value is <see langword="null" />.
    /// </remarks>
    [AddedVersion("4.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the expression that identifies the bound value for validation and EditContext notifications.")]
    [Parameter]
    public Expression<Func<string>>? ValueExpression { get; set; }

    // Built-in texts (rules.md: Localizable user-facing text)

    /// <summary>
    /// Gets or sets the table menu item that adds a column to the left.
    /// <para>
    /// Default value is 'Add column to the left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add column to the left")]
    [Description("Gets or sets the table menu item that adds a column to the left.")]
    [Parameter]
    public string AddColumnLeftText { get; set; } = "Add column to the left";

    private string addColumnLeftText => GetText(nameof(AddColumnLeftText), AddColumnLeftText, t => t.RichTextEditorAddColumnLeftText);

    /// <summary>
    /// Gets or sets the table menu item that adds a column to the right.
    /// <para>
    /// Default value is 'Add column to the right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add column to the right")]
    [Description("Gets or sets the table menu item that adds a column to the right.")]
    [Parameter]
    public string AddColumnRightText { get; set; } = "Add column to the right";

    private string addColumnRightText => GetText(nameof(AddColumnRightText), AddColumnRightText, t => t.RichTextEditorAddColumnRightText);

    /// <summary>
    /// Gets or sets the table menu item that adds a row above.
    /// <para>
    /// Default value is 'Add row above'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add row above")]
    [Description("Gets or sets the table menu item that adds a row above.")]
    [Parameter]
    public string AddRowAboveText { get; set; } = "Add row above";

    private string addRowAboveText => GetText(nameof(AddRowAboveText), AddRowAboveText, t => t.RichTextEditorAddRowAboveText);

    /// <summary>
    /// Gets or sets the table menu item that adds a row below.
    /// <para>
    /// Default value is 'Add row below'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add row below")]
    [Description("Gets or sets the table menu item that adds a row below.")]
    [Parameter]
    public string AddRowBelowText { get; set; } = "Add row below";

    private string addRowBelowText => GetText(nameof(AddRowBelowText), AddRowBelowText, t => t.RichTextEditorAddRowBelowText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Align center toolbar button.
    /// <para>
    /// Default value is 'Align center'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align center")]
    [Description("Gets or sets the tooltip and accessible name of the Align center toolbar button.")]
    [Parameter]
    public string AlignCenterButtonTitle { get; set; } = "Align center";

    private string alignCenterButtonTitle => GetText(nameof(AlignCenterButtonTitle), AlignCenterButtonTitle, t => t.RichTextEditorAlignCenterButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Align justify toolbar button.
    /// <para>
    /// Default value is 'Align justify'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align justify")]
    [Description("Gets or sets the tooltip and accessible name of the Align justify toolbar button.")]
    [Parameter]
    public string AlignJustifyButtonTitle { get; set; } = "Align justify";

    private string alignJustifyButtonTitle => GetText(nameof(AlignJustifyButtonTitle), AlignJustifyButtonTitle, t => t.RichTextEditorAlignJustifyButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Align left toolbar button.
    /// <para>
    /// Default value is 'Align left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align left")]
    [Description("Gets or sets the tooltip and accessible name of the Align left toolbar button.")]
    [Parameter]
    public string AlignLeftButtonTitle { get; set; } = "Align left";

    private string alignLeftButtonTitle => GetText(nameof(AlignLeftButtonTitle), AlignLeftButtonTitle, t => t.RichTextEditorAlignLeftButtonTitle);

    /// <summary>
    /// Gets or sets the accessible name of the alignment toolbar group.
    /// <para>
    /// Default value is 'Alignment'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alignment")]
    [Description("Gets or sets the accessible name of the alignment toolbar group.")]
    [Parameter]
    public string AlignmentGroupAriaLabel { get; set; } = "Alignment";

    private string alignmentGroupAriaLabel => GetText(nameof(AlignmentGroupAriaLabel), AlignmentGroupAriaLabel, t => t.RichTextEditorAlignmentGroupAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Align right toolbar button.
    /// <para>
    /// Default value is 'Align right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align right")]
    [Description("Gets or sets the tooltip and accessible name of the Align right toolbar button.")]
    [Parameter]
    public string AlignRightButtonTitle { get; set; } = "Align right";

    private string alignRightButtonTitle => GetText(nameof(AlignRightButtonTitle), AlignRightButtonTitle, t => t.RichTextEditorAlignRightButtonTitle);

    /// <summary>
    /// Gets or sets the validation message of the image alternative text field.
    /// <para>
    /// Default value is 'Provide alternative text or mark this image as decorative.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Provide alternative text or mark this image as decorative.")]
    [Description("Gets or sets the validation message of the image alternative text field.")]
    [Parameter]
    public string AlternativeTextInvalidText { get; set; } = "Provide alternative text or mark this image as decorative.";

    private string alternativeTextInvalidText => GetText(nameof(AlternativeTextInvalidText), AlternativeTextInvalidText, t => t.RichTextEditorAlternativeTextInvalidText);

    /// <summary>
    /// Gets or sets the label of the image alternative text field.
    /// <para>
    /// Default value is 'Alternative text'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alternative text")]
    [Description("Gets or sets the label of the image alternative text field.")]
    [Parameter]
    public string AlternativeTextLabelText { get; set; } = "Alternative text";

    private string alternativeTextLabelText => GetText(nameof(AlternativeTextLabelText), AlternativeTextLabelText, t => t.RichTextEditorAlternativeTextLabelText);

    /// <summary>
    /// Gets or sets the accessible name of the apply highlight color button.
    /// <para>
    /// Default value is 'Apply highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply highlight color")]
    [Description("Gets or sets the accessible name of the apply highlight color button.")]
    [Parameter]
    public string ApplyHighlightColorAriaLabel { get; set; } = "Apply highlight color";

    private string applyHighlightColorAriaLabel => GetText(nameof(ApplyHighlightColorAriaLabel), ApplyHighlightColorAriaLabel, t => t.RichTextEditorApplyHighlightColorAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip of the apply highlight color button.
    /// <para>
    /// Default value is 'Apply selected highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply selected highlight color")]
    [Description("Gets or sets the tooltip of the apply highlight color button.")]
    [Parameter]
    public string ApplyHighlightColorTitle { get; set; } = "Apply selected highlight color";

    private string applyHighlightColorTitle => GetText(nameof(ApplyHighlightColorTitle), ApplyHighlightColorTitle, t => t.RichTextEditorApplyHighlightColorTitle);

    /// <summary>
    /// Gets or sets the accessible name of the apply text color button.
    /// <para>
    /// Default value is 'Apply text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply text color")]
    [Description("Gets or sets the accessible name of the apply text color button.")]
    [Parameter]
    public string ApplyTextColorAriaLabel { get; set; } = "Apply text color";

    private string applyTextColorAriaLabel => GetText(nameof(ApplyTextColorAriaLabel), ApplyTextColorAriaLabel, t => t.RichTextEditorApplyTextColorAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip of the apply text color button.
    /// <para>
    /// Default value is 'Apply selected text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply selected text color")]
    [Description("Gets or sets the tooltip of the apply text color button.")]
    [Parameter]
    public string ApplyTextColorTitle { get; set; } = "Apply selected text color";

    private string applyTextColorTitle => GetText(nameof(ApplyTextColorTitle), ApplyTextColorTitle, t => t.RichTextEditorApplyTextColorTitle);

    /// <summary>
    /// Gets or sets the name of the automatic text color.
    /// <para>
    /// Default value is 'Automatic'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Automatic")]
    [Description("Gets or sets the name of the automatic text color.")]
    [Parameter]
    public string AutomaticColorText { get; set; } = "Automatic";

    private string automaticColorText => GetText(nameof(AutomaticColorText), AutomaticColorText, t => t.RichTextEditorAutomaticColorText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Blockquote toolbar button.
    /// <para>
    /// Default value is 'Blockquote'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blockquote")]
    [Description("Gets or sets the tooltip and accessible name of the Blockquote toolbar button.")]
    [Parameter]
    public string BlockquoteButtonTitle { get; set; } = "Blockquote";

    private string blockquoteButtonTitle => GetText(nameof(BlockquoteButtonTitle), BlockquoteButtonTitle, t => t.RichTextEditorBlockquoteButtonTitle);

    /// <summary>
    /// Gets or sets the footer name of a block quote.
    /// <para>
    /// Default value is 'Block quote'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Block quote")]
    [Description("Gets or sets the footer name of a block quote.")]
    [Parameter]
    public string BlockQuoteText { get; set; } = "Block quote";

    private string blockQuoteText => GetText(nameof(BlockQuoteText), BlockQuoteText, t => t.RichTextEditorBlockQuoteText);

    /// <summary>
    /// Gets or sets the accessible name of the blocks and view toolbar group.
    /// <para>
    /// Default value is 'Blocks and view'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blocks and view")]
    [Description("Gets or sets the accessible name of the blocks and view toolbar group.")]
    [Parameter]
    public string BlocksGroupAriaLabel { get; set; } = "Blocks and view";

    private string blocksGroupAriaLabel => GetText(nameof(BlocksGroupAriaLabel), BlocksGroupAriaLabel, t => t.RichTextEditorBlocksGroupAriaLabel);

    /// <summary>
    /// Gets or sets the name of the blue color.
    /// <para>
    /// Default value is 'Blue'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blue")]
    [Description("Gets or sets the name of the blue color.")]
    [Parameter]
    public string BlueColorText { get; set; } = "Blue";

    private string blueColorText => GetText(nameof(BlueColorText), BlueColorText, t => t.RichTextEditorBlueColorText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Bold toolbar button.
    /// <para>
    /// Default value is 'Bold'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Bold")]
    [Description("Gets or sets the tooltip and accessible name of the Bold toolbar button.")]
    [Parameter]
    public string BoldButtonTitle { get; set; } = "Bold";

    private string boldButtonTitle => GetText(nameof(BoldButtonTitle), BoldButtonTitle, t => t.RichTextEditorBoldButtonTitle);

    /// <summary>
    /// Gets or sets the text of the dialog cancel buttons.
    /// <para>
    /// Default value is 'Cancel'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Cancel")]
    [Description("Gets or sets the text of the dialog cancel buttons.")]
    [Parameter]
    public string CancelButtonText { get; set; } = "Cancel";

    private string cancelButtonText => GetText(nameof(CancelButtonText), CancelButtonText, t => t.RichTextEditorCancelButtonText);

    /// <summary>
    /// Gets or sets the label of the image caption field.
    /// <para>
    /// Default value is 'Caption (optional)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Caption (optional)")]
    [Description("Gets or sets the label of the image caption field.")]
    [Parameter]
    public string CaptionLabelText { get; set; } = "Caption (optional)";

    private string captionLabelText => GetText(nameof(CaptionLabelText), CaptionLabelText, t => t.RichTextEditorCaptionLabelText);

    /// <summary>
    /// Gets or sets the name of the caption block style.
    /// <para>
    /// Default value is 'Caption'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Caption")]
    [Description("Gets or sets the name of the caption block style.")]
    [Parameter]
    public string CaptionText { get; set; } = "Caption";

    private string captionText => GetText(nameof(CaptionText), CaptionText, t => t.RichTextEditorCaptionText);

    /// <summary>
    /// Gets or sets the name of centered alignment, in the footer and the image alignment list.
    /// <para>
    /// Default value is 'Centered'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Centered")]
    [Description("Gets or sets the name of centered alignment, in the footer and the image alignment list.")]
    [Parameter]
    public string CenteredText { get; set; } = "Centered";

    private string centeredText => GetText(nameof(CenteredText), CenteredText, t => t.RichTextEditorCenteredText);

    /// <summary>
    /// Gets or sets the footer character count format; {0} is the count. Only {0} is supported, without a format specifier.
    /// <para>
    /// Default value is '{0} characters'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} characters")]
    [Description("Gets or sets the footer character count format; {0} is the count. Only {0} is supported, without a format specifier.")]
    [Parameter]
    public string CharacterCountTextFormat { get; set; } = "{0} characters";

    /// <summary>
    /// Gets or sets the name and tooltip of the highlight color menu button.
    /// <para>
    /// Default value is 'Choose highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose highlight color")]
    [Description("Gets or sets the name and tooltip of the highlight color menu button.")]
    [Parameter]
    public string ChooseHighlightColorText { get; set; } = "Choose highlight color";

    private string chooseHighlightColorText => GetText(nameof(ChooseHighlightColorText), ChooseHighlightColorText, t => t.RichTextEditorChooseHighlightColorText);

    /// <summary>
    /// Gets or sets the name and tooltip of the text color menu button.
    /// <para>
    /// Default value is 'Choose text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose text color")]
    [Description("Gets or sets the name and tooltip of the text color menu button.")]
    [Parameter]
    public string ChooseTextColorText { get; set; } = "Choose text color";

    private string chooseTextColorText => GetText(nameof(ChooseTextColorText), ChooseTextColorText, t => t.RichTextEditorChooseTextColorText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Clear formatting toolbar button.
    /// <para>
    /// Default value is 'Clear formatting'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Clear formatting")]
    [Description("Gets or sets the tooltip and accessible name of the Clear formatting toolbar button.")]
    [Parameter]
    public string ClearFormattingButtonTitle { get; set; } = "Clear formatting";

    private string clearFormattingButtonTitle => GetText(nameof(ClearFormattingButtonTitle), ClearFormattingButtonTitle, t => t.RichTextEditorClearFormattingButtonTitle);

    /// <summary>
    /// Gets or sets the accessible name of the dialog close buttons.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Gets or sets the accessible name of the dialog close buttons.")]
    [Parameter]
    public string CloseButtonAriaLabel { get; set; } = "Close";

    private string closeButtonAriaLabel => GetText(nameof(CloseButtonAriaLabel), CloseButtonAriaLabel, t => t.RichTextEditorCloseButtonAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Code block toolbar button.
    /// <para>
    /// Default value is 'Code block'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Code block")]
    [Description("Gets or sets the tooltip and accessible name of the Code block toolbar button.")]
    [Parameter]
    public string CodeBlockButtonTitle { get; set; } = "Code block";

    private string codeBlockButtonTitle => GetText(nameof(CodeBlockButtonTitle), CodeBlockButtonTitle, t => t.RichTextEditorCodeBlockButtonTitle);

    /// <summary>
    /// Gets or sets the footer name of a code block.
    /// <para>
    /// Default value is 'Code block'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Code block")]
    [Description("Gets or sets the footer name of a code block.")]
    [Parameter]
    public string CodeBlockText { get; set; } = "Code block";

    private string codeBlockText => GetText(nameof(CodeBlockText), CodeBlockText, t => t.RichTextEditorCodeBlockText);

    /// <summary>
    /// Gets or sets the label of the table columns field.
    /// <para>
    /// Default value is 'Columns'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Columns")]
    [Description("Gets or sets the label of the table columns field.")]
    [Parameter]
    public string ColumnsLabelText { get; set; } = "Columns";

    private string columnsLabelText => GetText(nameof(ColumnsLabelText), ColumnsLabelText, t => t.RichTextEditorColumnsLabelText);

    /// <summary>
    /// Gets or sets the label of the decorative image checkbox.
    /// <para>
    /// Default value is 'Decorative image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Decorative image")]
    [Description("Gets or sets the label of the decorative image checkbox.")]
    [Parameter]
    public string DecorativeImageText { get; set; } = "Decorative image";

    private string decorativeImageText => GetText(nameof(DecorativeImageText), DecorativeImageText, t => t.RichTextEditorDecorativeImageText);

    /// <summary>
    /// Gets or sets the table menu item that deletes the column.
    /// <para>
    /// Default value is 'Delete column'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete column")]
    [Description("Gets or sets the table menu item that deletes the column.")]
    [Parameter]
    public string DeleteColumnText { get; set; } = "Delete column";

    private string deleteColumnText => GetText(nameof(DeleteColumnText), DeleteColumnText, t => t.RichTextEditorDeleteColumnText);

    /// <summary>
    /// Gets or sets the table menu item that deletes the row.
    /// <para>
    /// Default value is 'Delete row'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete row")]
    [Description("Gets or sets the table menu item that deletes the row.")]
    [Parameter]
    public string DeleteRowText { get; set; } = "Delete row";

    private string deleteRowText => GetText(nameof(DeleteRowText), DeleteRowText, t => t.RichTextEditorDeleteRowText);

    /// <summary>
    /// Gets or sets the table menu item that deletes the table.
    /// <para>
    /// Default value is 'Delete table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete table")]
    [Description("Gets or sets the table menu item that deletes the table.")]
    [Parameter]
    public string DeleteTableText { get; set; } = "Delete table";

    private string deleteTableText => GetText(nameof(DeleteTableText), DeleteTableText, t => t.RichTextEditorDeleteTableText);

    /// <summary>
    /// Gets or sets the tooltip shown over the toolbar while the editor is disabled.
    /// <para>
    /// Default value is 'Editing is disabled'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Editing is disabled")]
    [Description("Gets or sets the tooltip shown over the toolbar while the editor is disabled.")]
    [Parameter]
    public string DisabledToolbarTooltipText { get; set; } = "Editing is disabled";

    private string disabledToolbarTooltipText => GetText(nameof(DisabledToolbarTooltipText), DisabledToolbarTooltipText, t => t.RichTextEditorDisabledToolbarTooltipText);

    /// <summary>
    /// Gets or sets the title of the image dialog when editing.
    /// <para>
    /// Default value is 'Edit image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Edit image")]
    [Description("Gets or sets the title of the image dialog when editing.")]
    [Parameter]
    public string EditImageDialogTitle { get; set; } = "Edit image";

    private string editImageDialogTitle => GetText(nameof(EditImageDialogTitle), EditImageDialogTitle, t => t.RichTextEditorEditImageDialogTitle);

    /// <summary>
    /// Gets or sets the title of the link dialog when editing.
    /// <para>
    /// Default value is 'Edit link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Edit link")]
    [Description("Gets or sets the title of the link dialog when editing.")]
    [Parameter]
    public string EditLinkDialogTitle { get; set; } = "Edit link";

    private string editLinkDialogTitle => GetText(nameof(EditLinkDialogTitle), EditLinkDialogTitle, t => t.RichTextEditorEditLinkDialogTitle);

    /// <summary>
    /// Gets or sets the name of the figure render option.
    /// <para>
    /// Default value is 'Figure with optional caption'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Figure with optional caption")]
    [Description("Gets or sets the name of the figure render option.")]
    [Parameter]
    public string FigureOptionText { get; set; } = "Figure with optional caption";

    private string figureOptionText => GetText(nameof(FigureOptionText), FigureOptionText, t => t.RichTextEditorFigureOptionText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Fullscreen toolbar button.
    /// <para>
    /// Default value is 'Fullscreen'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Fullscreen")]
    [Description("Gets or sets the tooltip and accessible name of the Fullscreen toolbar button.")]
    [Parameter]
    public string FullscreenButtonTitle { get; set; } = "Fullscreen";

    private string fullscreenButtonTitle => GetText(nameof(FullscreenButtonTitle), FullscreenButtonTitle, t => t.RichTextEditorFullscreenButtonTitle);

    /// <summary>
    /// Gets or sets the name of the green color.
    /// <para>
    /// Default value is 'Green'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Green")]
    [Description("Gets or sets the name of the green color.")]
    [Parameter]
    public string GreenColorText { get; set; } = "Green";

    private string greenColorText => GetText(nameof(GreenColorText), GreenColorText, t => t.RichTextEditorGreenColorText);

    /// <summary>
    /// Gets or sets the name of the Heading 1 block style.
    /// <para>
    /// Default value is 'Heading 1'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 1")]
    [Description("Gets or sets the name of the Heading 1 block style.")]
    [Parameter]
    public string Heading1Text { get; set; } = "Heading 1";

    private string heading1Text => GetText(nameof(Heading1Text), Heading1Text, t => t.RichTextEditorHeading1Text);

    /// <summary>
    /// Gets or sets the name of the Heading 2 block style.
    /// <para>
    /// Default value is 'Heading 2'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 2")]
    [Description("Gets or sets the name of the Heading 2 block style.")]
    [Parameter]
    public string Heading2Text { get; set; } = "Heading 2";

    private string heading2Text => GetText(nameof(Heading2Text), Heading2Text, t => t.RichTextEditorHeading2Text);

    /// <summary>
    /// Gets or sets the name of the Heading 3 block style.
    /// <para>
    /// Default value is 'Heading 3'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 3")]
    [Description("Gets or sets the name of the Heading 3 block style.")]
    [Parameter]
    public string Heading3Text { get; set; } = "Heading 3";

    private string heading3Text => GetText(nameof(Heading3Text), Heading3Text, t => t.RichTextEditorHeading3Text);

    /// <summary>
    /// Gets or sets the name of the Heading 4 block style.
    /// <para>
    /// Default value is 'Heading 4'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 4")]
    [Description("Gets or sets the name of the Heading 4 block style.")]
    [Parameter]
    public string Heading4Text { get; set; } = "Heading 4";

    private string heading4Text => GetText(nameof(Heading4Text), Heading4Text, t => t.RichTextEditorHeading4Text);

    /// <summary>
    /// Gets or sets the name of the Heading 5 block style.
    /// <para>
    /// Default value is 'Heading 5'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 5")]
    [Description("Gets or sets the name of the Heading 5 block style.")]
    [Parameter]
    public string Heading5Text { get; set; } = "Heading 5";

    private string heading5Text => GetText(nameof(Heading5Text), Heading5Text, t => t.RichTextEditorHeading5Text);

    /// <summary>
    /// Gets or sets the name of the Heading 6 block style.
    /// <para>
    /// Default value is 'Heading 6'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 6")]
    [Description("Gets or sets the name of the Heading 6 block style.")]
    [Parameter]
    public string Heading6Text { get; set; } = "Heading 6";

    private string heading6Text => GetText(nameof(Heading6Text), Heading6Text, t => t.RichTextEditorHeading6Text);

    /// <summary>
    /// Gets or sets the label of the image height field.
    /// <para>
    /// Default value is 'Height (px)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Height (px)")]
    [Description("Gets or sets the label of the image height field.")]
    [Parameter]
    public string HeightLabelText { get; set; } = "Height (px)";

    private string heightLabelText => GetText(nameof(HeightLabelText), HeightLabelText, t => t.RichTextEditorHeightLabelText);

    /// <summary>
    /// Gets or sets the accessible name of the highlight color toolbar group.
    /// <para>
    /// Default value is 'Highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Highlight color")]
    [Description("Gets or sets the accessible name of the highlight color toolbar group.")]
    [Parameter]
    public string HighlightColorGroupAriaLabel { get; set; } = "Highlight color";

    private string highlightColorGroupAriaLabel => GetText(nameof(HighlightColorGroupAriaLabel), HighlightColorGroupAriaLabel, t => t.RichTextEditorHighlightColorGroupAriaLabel);

    /// <summary>
    /// Gets or sets the accessible name of the history toolbar group.
    /// <para>
    /// Default value is 'History'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("History")]
    [Description("Gets or sets the accessible name of the history toolbar group.")]
    [Parameter]
    public string HistoryGroupAriaLabel { get; set; } = "History";

    private string historyGroupAriaLabel => GetText(nameof(HistoryGroupAriaLabel), HistoryGroupAriaLabel, t => t.RichTextEditorHistoryGroupAriaLabel);

    /// <summary>
    /// Gets or sets the label of the image alignment list.
    /// <para>
    /// Default value is 'Alignment'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alignment")]
    [Description("Gets or sets the label of the image alignment list.")]
    [Parameter]
    public string ImageAlignmentLabelText { get; set; } = "Alignment";

    private string imageAlignmentLabelText => GetText(nameof(ImageAlignmentLabelText), ImageAlignmentLabelText, t => t.RichTextEditorImageAlignmentLabelText);

    /// <summary>
    /// Gets or sets the message shown when the file content does not match its image type.
    /// <para>
    /// Default value is 'The selected file content does not match its image type.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected file content does not match its image type.")]
    [Description("Gets or sets the message shown when the file content does not match its image type.")]
    [Parameter]
    public string ImageContentMismatchText { get; set; } = "The selected file content does not match its image type.";

    private string imageContentMismatchText => GetText(nameof(ImageContentMismatchText), ImageContentMismatchText, t => t.RichTextEditorImageContentMismatchText);

    /// <summary>
    /// Gets or sets the message shown when the selected file has an unexpected content type.
    /// <para>
    /// Default value is 'The selected file does not have the expected image content type.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected file does not have the expected image content type.")]
    [Description("Gets or sets the message shown when the selected file has an unexpected content type.")]
    [Parameter]
    public string ImageContentTypeInvalidText { get; set; } = "The selected file does not have the expected image content type.";

    private string imageContentTypeInvalidText => GetText(nameof(ImageContentTypeInvalidText), ImageContentTypeInvalidText, t => t.RichTextEditorImageContentTypeInvalidText);

    /// <summary>
    /// Gets or sets the label of the image file field.
    /// <para>
    /// Default value is 'Image file'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image file")]
    [Description("Gets or sets the label of the image file field.")]
    [Parameter]
    public string ImageFileLabelText { get; set; } = "Image file";

    private string imageFileLabelText => GetText(nameof(ImageFileLabelText), ImageFileLabelText, t => t.RichTextEditorImageFileLabelText);

    /// <summary>
    /// Gets or sets the message shown when the insert position is lost.
    /// <para>
    /// Default value is 'Close this dialog, place the cursor where the image belongs, then open Image again.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close this dialog, place the cursor where the image belongs, then open Image again.")]
    [Description("Gets or sets the message shown when the insert position is lost.")]
    [Parameter]
    public string ImageInsertPositionLostText { get; set; } = "Close this dialog, place the cursor where the image belongs, then open Image again.";

    private string imageInsertPositionLostText => GetText(nameof(ImageInsertPositionLostText), ImageInsertPositionLostText, t => t.RichTextEditorImageInsertPositionLostText);

    /// <summary>
    /// Gets or sets the alternative text of the image preview.
    /// <para>
    /// Default value is 'Image preview'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image preview")]
    [Description("Gets or sets the alternative text of the image preview.")]
    [Parameter]
    public string ImagePreviewAltText { get; set; } = "Image preview";

    private string imagePreviewAltText => GetText(nameof(ImagePreviewAltText), ImagePreviewAltText, t => t.RichTextEditorImagePreviewAltText);

    /// <summary>
    /// Gets or sets the accessible name of the scrollable image settings area.
    /// <para>
    /// Default value is 'Scrollable image settings'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Scrollable image settings")]
    [Description("Gets or sets the accessible name of the scrollable image settings area.")]
    [Parameter]
    public string ImageSettingsAriaLabel { get; set; } = "Scrollable image settings";

    private string imageSettingsAriaLabel => GetText(nameof(ImageSettingsAriaLabel), ImageSettingsAriaLabel, t => t.RichTextEditorImageSettingsAriaLabel);

    /// <summary>
    /// Gets or sets the message shown for an invalid image size.
    /// <para>
    /// Default value is 'Enter whole-number width and height values greater than zero.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter whole-number width and height values greater than zero.")]
    [Description("Gets or sets the message shown for an invalid image size.")]
    [Parameter]
    public string ImageSizeInvalidText { get; set; } = "Enter whole-number width and height values greater than zero.";

    private string imageSizeInvalidText => GetText(nameof(ImageSizeInvalidText), ImageSizeInvalidText, t => t.RichTextEditorImageSizeInvalidText);

    /// <summary>
    /// Gets or sets the label of the image title field.
    /// <para>
    /// Default value is 'Image title (optional)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image title (optional)")]
    [Description("Gets or sets the label of the image title field.")]
    [Parameter]
    public string ImageTitleLabelText { get; set; } = "Image title (optional)";

    private string imageTitleLabelText => GetText(nameof(ImageTitleLabelText), ImageTitleLabelText, t => t.RichTextEditorImageTitleLabelText);

    /// <summary>
    /// Gets or sets the message shown when the selected image is too large.
    /// <para>
    /// Default value is 'The selected image exceeds the maximum allowed size.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected image exceeds the maximum allowed size.")]
    [Description("Gets or sets the message shown when the selected image is too large.")]
    [Parameter]
    public string ImageTooLargeText { get; set; } = "The selected image exceeds the maximum allowed size.";

    private string imageTooLargeText => GetText(nameof(ImageTooLargeText), ImageTooLargeText, t => t.RichTextEditorImageTooLargeText);

    /// <summary>
    /// Gets or sets the message shown when the selected image type is not allowed.
    /// <para>
    /// Default value is 'The selected image type is not allowed.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected image type is not allowed.")]
    [Description("Gets or sets the message shown when the selected image type is not allowed.")]
    [Parameter]
    public string ImageTypeNotAllowedText { get; set; } = "The selected image type is not allowed.";

    private string imageTypeNotAllowedText => GetText(nameof(ImageTypeNotAllowedText), ImageTypeNotAllowedText, t => t.RichTextEditorImageTypeNotAllowedText);

    /// <summary>
    /// Gets or sets the status announced after an image uploads.
    /// <para>
    /// Default value is 'Image uploaded. Review its accessibility options, then insert it.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image uploaded. Review its accessibility options, then insert it.")]
    [Description("Gets or sets the status announced after an image uploads.")]
    [Parameter]
    public string ImageUploadedStatusText { get; set; } = "Image uploaded. Review its accessibility options, then insert it.";

    private string imageUploadedStatusText => GetText(nameof(ImageUploadedStatusText), ImageUploadedStatusText, t => t.RichTextEditorImageUploadedStatusText);

    /// <summary>
    /// Gets or sets the message shown when the image upload fails.
    /// <para>
    /// Default value is 'The image could not be uploaded.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The image could not be uploaded.")]
    [Description("Gets or sets the message shown when the image upload fails.")]
    [Parameter]
    public string ImageUploadFailedText { get; set; } = "The image could not be uploaded.";

    private string imageUploadFailedText => GetText(nameof(ImageUploadFailedText), ImageUploadFailedText, t => t.RichTextEditorImageUploadFailedText);

    /// <summary>
    /// Gets or sets the message shown when no image upload handler is configured.
    /// <para>
    /// Default value is 'An image upload handler is not configured.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("An image upload handler is not configured.")]
    [Description("Gets or sets the message shown when no image upload handler is configured.")]
    [Parameter]
    public string ImageUploadHandlerMissingText { get; set; } = "An image upload handler is not configured.";

    private string imageUploadHandlerMissingText => GetText(nameof(ImageUploadHandlerMissingText), ImageUploadHandlerMissingText, t => t.RichTextEditorImageUploadHandlerMissingText);

    /// <summary>
    /// Gets or sets the help text format of the image file field; {0} is the allowed types and {1} the maximum size in MB.
    /// <para>
    /// Default value is 'Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.")]
    [Description("Gets or sets the help text format of the image file field; {0} is the allowed types and {1} the maximum size in MB.")]
    [Parameter]
    public string ImageUploadHelpTextFormat { get; set; } = "Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.";

    /// <summary>
    /// Gets or sets the accessible name of the image upload progress bar.
    /// <para>
    /// Default value is 'Image upload in progress'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image upload in progress")]
    [Description("Gets or sets the accessible name of the image upload progress bar.")]
    [Parameter]
    public string ImageUploadProgressAriaLabel { get; set; } = "Image upload in progress";

    private string imageUploadProgressAriaLabel => GetText(nameof(ImageUploadProgressAriaLabel), ImageUploadProgressAriaLabel, t => t.RichTextEditorImageUploadProgressAriaLabel);

    /// <summary>
    /// Gets or sets the message shown when the upload returns a URL that is not permitted.
    /// <para>
    /// Default value is 'The upload did not return a permitted HTTPS image URL.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The upload did not return a permitted HTTPS image URL.")]
    [Description("Gets or sets the message shown when the upload returns a URL that is not permitted.")]
    [Parameter]
    public string ImageUploadUrlNotPermittedText { get; set; } = "The upload did not return a permitted HTTPS image URL.";

    private string imageUploadUrlNotPermittedText => GetText(nameof(ImageUploadUrlNotPermittedText), ImageUploadUrlNotPermittedText, t => t.RichTextEditorImageUploadUrlNotPermittedText);

    /// <summary>
    /// Gets or sets the help text of the image URL field.
    /// <para>
    /// Default value is 'Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.")]
    [Description("Gets or sets the help text of the image URL field.")]
    [Parameter]
    public string ImageUrlHelpText { get; set; } = "Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.";

    private string imageUrlHelpText => GetText(nameof(ImageUrlHelpText), ImageUrlHelpText, t => t.RichTextEditorImageUrlHelpText);

    /// <summary>
    /// Gets or sets the message shown for an invalid image URL.
    /// <para>
    /// Default value is 'Enter a valid permitted HTTPS image URL with an allowed extension.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid permitted HTTPS image URL with an allowed extension.")]
    [Description("Gets or sets the message shown for an invalid image URL.")]
    [Parameter]
    public string ImageUrlInvalidText { get; set; } = "Enter a valid permitted HTTPS image URL with an allowed extension.";

    private string imageUrlInvalidText => GetText(nameof(ImageUrlInvalidText), ImageUrlInvalidText, t => t.RichTextEditorImageUrlInvalidText);

    /// <summary>
    /// Gets or sets the label of the image URL field.
    /// <para>
    /// Default value is 'HTTPS image URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("HTTPS image URL")]
    [Description("Gets or sets the label of the image URL field.")]
    [Parameter]
    public string ImageUrlLabelText { get; set; } = "HTTPS image URL";

    private string imageUrlLabelText => GetText(nameof(ImageUrlLabelText), ImageUrlLabelText, t => t.RichTextEditorImageUrlLabelText);

    /// <summary>
    /// Gets or sets the message shown when an image URL cannot be loaded.
    /// <para>
    /// Default value is 'The image could not be loaded from this URL.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The image could not be loaded from this URL.")]
    [Description("Gets or sets the message shown when an image URL cannot be loaded.")]
    [Parameter]
    public string ImageUrlLoadFailedText { get; set; } = "The image could not be loaded from this URL.";

    private string imageUrlLoadFailedText => GetText(nameof(ImageUrlLoadFailedText), ImageUrlLoadFailedText, t => t.RichTextEditorImageUrlLoadFailedText);

    /// <summary>
    /// Gets or sets the message shown for an image URL the security policy blocks.
    /// <para>
    /// Default value is 'This image URL is not permitted by the current security policy.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("This image URL is not permitted by the current security policy.")]
    [Description("Gets or sets the message shown for an image URL the security policy blocks.")]
    [Parameter]
    public string ImageUrlNotPermittedText { get; set; } = "This image URL is not permitted by the current security policy.";

    private string imageUrlNotPermittedText => GetText(nameof(ImageUrlNotPermittedText), ImageUrlNotPermittedText, t => t.RichTextEditorImageUrlNotPermittedText);

    /// <summary>
    /// Gets or sets the text of the image URL tab.
    /// <para>
    /// Default value is 'Image URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image URL")]
    [Description("Gets or sets the text of the image URL tab.")]
    [Parameter]
    public string ImageUrlTabText { get; set; } = "Image URL";

    private string imageUrlTabText => GetText(nameof(ImageUrlTabText), ImageUrlTabText, t => t.RichTextEditorImageUrlTabText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Indent toolbar button.
    /// <para>
    /// Default value is 'Indent'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Indent")]
    [Description("Gets or sets the tooltip and accessible name of the Indent toolbar button.")]
    [Parameter]
    public string IndentButtonTitle { get; set; } = "Indent";

    private string indentButtonTitle => GetText(nameof(IndentButtonTitle), IndentButtonTitle, t => t.RichTextEditorIndentButtonTitle);

    /// <summary>
    /// Gets or sets the name of inline image alignment.
    /// <para>
    /// Default value is 'Inline'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Inline")]
    [Description("Gets or sets the name of inline image alignment.")]
    [Parameter]
    public string InlineText { get; set; } = "Inline";

    private string inlineText => GetText(nameof(InlineText), InlineText, t => t.RichTextEditorInlineText);

    /// <summary>
    /// Gets or sets the accessible name of the insert content toolbar group.
    /// <para>
    /// Default value is 'Insert content'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert content")]
    [Description("Gets or sets the accessible name of the insert content toolbar group.")]
    [Parameter]
    public string InsertGroupAriaLabel { get; set; } = "Insert content";

    private string insertGroupAriaLabel => GetText(nameof(InsertGroupAriaLabel), InsertGroupAriaLabel, t => t.RichTextEditorInsertGroupAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Insert horizontal rule toolbar button.
    /// <para>
    /// Default value is 'Insert horizontal rule'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert horizontal rule")]
    [Description("Gets or sets the tooltip and accessible name of the Insert horizontal rule toolbar button.")]
    [Parameter]
    public string InsertHorizontalRuleButtonTitle { get; set; } = "Insert horizontal rule";

    private string insertHorizontalRuleButtonTitle => GetText(nameof(InsertHorizontalRuleButtonTitle), InsertHorizontalRuleButtonTitle, t => t.RichTextEditorInsertHorizontalRuleButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Insert image toolbar button.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Gets or sets the tooltip and accessible name of the Insert image toolbar button.")]
    [Parameter]
    public string InsertImageButtonTitle { get; set; } = "Insert image";

    private string insertImageButtonTitle => GetText(nameof(InsertImageButtonTitle), InsertImageButtonTitle, t => t.RichTextEditorInsertImageButtonTitle);

    /// <summary>
    /// Gets or sets the title of the image dialog when inserting.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Gets or sets the title of the image dialog when inserting.")]
    [Parameter]
    public string InsertImageDialogTitle { get; set; } = "Insert image";

    private string insertImageDialogTitle => GetText(nameof(InsertImageDialogTitle), InsertImageDialogTitle, t => t.RichTextEditorInsertImageDialogTitle);

    /// <summary>
    /// Gets or sets the submit button text of the image dialog when inserting.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Gets or sets the submit button text of the image dialog when inserting.")]
    [Parameter]
    public string InsertImageSubmitText { get; set; } = "Insert image";

    private string insertImageSubmitText => GetText(nameof(InsertImageSubmitText), InsertImageSubmitText, t => t.RichTextEditorInsertImageSubmitText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Insert link toolbar button.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Gets or sets the tooltip and accessible name of the Insert link toolbar button.")]
    [Parameter]
    public string InsertLinkButtonTitle { get; set; } = "Insert link";

    private string insertLinkButtonTitle => GetText(nameof(InsertLinkButtonTitle), InsertLinkButtonTitle, t => t.RichTextEditorInsertLinkButtonTitle);

    /// <summary>
    /// Gets or sets the title of the link dialog when inserting.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Gets or sets the title of the link dialog when inserting.")]
    [Parameter]
    public string InsertLinkDialogTitle { get; set; } = "Insert link";

    private string insertLinkDialogTitle => GetText(nameof(InsertLinkDialogTitle), InsertLinkDialogTitle, t => t.RichTextEditorInsertLinkDialogTitle);

    /// <summary>
    /// Gets or sets the submit button text of the link dialog when inserting.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Gets or sets the submit button text of the link dialog when inserting.")]
    [Parameter]
    public string InsertLinkSubmitText { get; set; } = "Insert link";

    private string insertLinkSubmitText => GetText(nameof(InsertLinkSubmitText), InsertLinkSubmitText, t => t.RichTextEditorInsertLinkSubmitText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Insert table toolbar button and table menu.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Gets or sets the tooltip and accessible name of the Insert table toolbar button and table menu.")]
    [Parameter]
    public string InsertTableButtonTitle { get; set; } = "Insert table";

    private string insertTableButtonTitle => GetText(nameof(InsertTableButtonTitle), InsertTableButtonTitle, t => t.RichTextEditorInsertTableButtonTitle);

    /// <summary>
    /// Gets or sets the title of the table dialog.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Gets or sets the title of the table dialog.")]
    [Parameter]
    public string InsertTableDialogTitle { get; set; } = "Insert table";

    private string insertTableDialogTitle => GetText(nameof(InsertTableDialogTitle), InsertTableDialogTitle, t => t.RichTextEditorInsertTableDialogTitle);

    /// <summary>
    /// Gets or sets the submit button text of the table dialog.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Gets or sets the submit button text of the table dialog.")]
    [Parameter]
    public string InsertTableSubmitText { get; set; } = "Insert table";

    private string insertTableSubmitText => GetText(nameof(InsertTableSubmitText), InsertTableSubmitText, t => t.RichTextEditorInsertTableSubmitText);

    /// <summary>
    /// Gets or sets the heading of the insert section of the table menu.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Gets or sets the heading of the insert section of the table menu.")]
    [Parameter]
    public string InsertTableText { get; set; } = "Insert table";

    private string insertTableText => GetText(nameof(InsertTableText), InsertTableText, t => t.RichTextEditorInsertTableText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Italic toolbar button.
    /// <para>
    /// Default value is 'Italic'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Italic")]
    [Description("Gets or sets the tooltip and accessible name of the Italic toolbar button.")]
    [Parameter]
    public string ItalicButtonTitle { get; set; } = "Italic";

    private string italicButtonTitle => GetText(nameof(ItalicButtonTitle), ItalicButtonTitle, t => t.RichTextEditorItalicButtonTitle);

    /// <summary>
    /// Gets or sets the footer name of justified alignment.
    /// <para>
    /// Default value is 'Justified'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Justified")]
    [Description("Gets or sets the footer name of justified alignment.")]
    [Parameter]
    public string JustifiedText { get; set; } = "Justified";

    private string justifiedText => GetText(nameof(JustifiedText), JustifiedText, t => t.RichTextEditorJustifiedText);

    /// <summary>
    /// Gets or sets the footer name of left alignment.
    /// <para>
    /// Default value is 'Left aligned'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Left aligned")]
    [Description("Gets or sets the footer name of left alignment.")]
    [Parameter]
    public string LeftAlignedText { get; set; } = "Left aligned";

    private string leftAlignedText => GetText(nameof(LeftAlignedText), LeftAlignedText, t => t.RichTextEditorLeftAlignedText);

    /// <summary>
    /// Gets or sets the name of left image alignment.
    /// <para>
    /// Default value is 'Left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Left")]
    [Description("Gets or sets the name of left image alignment.")]
    [Parameter]
    public string LeftText { get; set; } = "Left";

    private string leftText => GetText(nameof(LeftText), LeftText, t => t.RichTextEditorLeftText);

    /// <summary>
    /// Gets or sets the validation message of the link text field.
    /// <para>
    /// Default value is 'Enter the text to display for this link.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter the text to display for this link.")]
    [Description("Gets or sets the validation message of the link text field.")]
    [Parameter]
    public string LinkTextInvalidText { get; set; } = "Enter the text to display for this link.";

    private string linkTextInvalidText => GetText(nameof(LinkTextInvalidText), LinkTextInvalidText, t => t.RichTextEditorLinkTextInvalidText);

    /// <summary>
    /// Gets or sets the label of the link text field.
    /// <para>
    /// Default value is 'Link text'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Link text")]
    [Description("Gets or sets the label of the link text field.")]
    [Parameter]
    public string LinkTextLabelText { get; set; } = "Link text";

    private string linkTextLabelText => GetText(nameof(LinkTextLabelText), LinkTextLabelText, t => t.RichTextEditorLinkTextLabelText);

    /// <summary>
    /// Gets or sets the browser validation message of an empty link text field.
    /// <para>
    /// Default value is 'Link text is required.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Link text is required.")]
    [Description("Gets or sets the browser validation message of an empty link text field.")]
    [Parameter]
    public string LinkTextRequiredText { get; set; } = "Link text is required.";

    private string linkTextRequiredText => GetText(nameof(LinkTextRequiredText), LinkTextRequiredText, t => t.RichTextEditorLinkTextRequiredText);

    /// <summary>
    /// Gets or sets the validation message of the link URL field.
    /// <para>
    /// Default value is 'Enter a valid URL permitted by this editor.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid URL permitted by this editor.")]
    [Description("Gets or sets the validation message of the link URL field.")]
    [Parameter]
    public string LinkUrlInvalidText { get; set; } = "Enter a valid URL permitted by this editor.";

    private string linkUrlInvalidText => GetText(nameof(LinkUrlInvalidText), LinkUrlInvalidText, t => t.RichTextEditorLinkUrlInvalidText);

    /// <summary>
    /// Gets or sets the label of the link URL field.
    /// <para>
    /// Default value is 'URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("URL")]
    [Description("Gets or sets the label of the link URL field.")]
    [Parameter]
    public string LinkUrlLabelText { get; set; } = "URL";

    private string linkUrlLabelText => GetText(nameof(LinkUrlLabelText), LinkUrlLabelText, t => t.RichTextEditorLinkUrlLabelText);

    /// <summary>
    /// Gets or sets the browser validation message of a link URL outside the allowed domains.
    /// <para>
    /// Default value is 'Enter a valid URL from an allowed domain.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid URL from an allowed domain.")]
    [Description("Gets or sets the browser validation message of a link URL outside the allowed domains.")]
    [Parameter]
    public string LinkUrlNotAllowedText { get; set; } = "Enter a valid URL from an allowed domain.";

    private string linkUrlNotAllowedText => GetText(nameof(LinkUrlNotAllowedText), LinkUrlNotAllowedText, t => t.RichTextEditorLinkUrlNotAllowedText);

    /// <summary>
    /// Gets or sets the footer name of a list item.
    /// <para>
    /// Default value is 'List item'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("List item")]
    [Description("Gets or sets the footer name of a list item.")]
    [Parameter]
    public string ListItemText { get; set; } = "List item";

    private string listItemText => GetText(nameof(ListItemText), ListItemText, t => t.RichTextEditorListItemText);

    /// <summary>
    /// Gets or sets the accessible name of the lists and indentation toolbar group.
    /// <para>
    /// Default value is 'Lists and indentation'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Lists and indentation")]
    [Description("Gets or sets the accessible name of the lists and indentation toolbar group.")]
    [Parameter]
    public string ListsGroupAriaLabel { get; set; } = "Lists and indentation";

    private string listsGroupAriaLabel => GetText(nameof(ListsGroupAriaLabel), ListsGroupAriaLabel, t => t.RichTextEditorListsGroupAriaLabel);

    /// <summary>
    /// Gets or sets the label of the lock aspect ratio checkbox.
    /// <para>
    /// Default value is 'Lock aspect ratio'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Lock aspect ratio")]
    [Description("Gets or sets the label of the lock aspect ratio checkbox.")]
    [Parameter]
    public string LockAspectRatioText { get; set; } = "Lock aspect ratio";

    private string lockAspectRatioText => GetText(nameof(LockAspectRatioText), LockAspectRatioText, t => t.RichTextEditorLockAspectRatioText);

    /// <summary>
    /// Gets or sets the message shown when the maximum image size is not positive.
    /// <para>
    /// Default value is 'The maximum image size must be greater than zero.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The maximum image size must be greater than zero.")]
    [Description("Gets or sets the message shown when the maximum image size is not positive.")]
    [Parameter]
    public string MaxImageFileSizeInvalidText { get; set; } = "The maximum image size must be greater than zero.";

    private string maxImageFileSizeInvalidText => GetText(nameof(MaxImageFileSizeInvalidText), MaxImageFileSizeInvalidText, t => t.RichTextEditorMaxImageFileSizeInvalidText);

    /// <summary>
    /// Gets or sets the name of the no highlight choice.
    /// <para>
    /// Default value is 'No highlight'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No highlight")]
    [Description("Gets or sets the name of the no highlight choice.")]
    [Parameter]
    public string NoHighlightText { get; set; } = "No highlight";

    private string noHighlightText => GetText(nameof(NoHighlightText), NoHighlightText, t => t.RichTextEditorNoHighlightText);

    /// <summary>
    /// Gets or sets the label of the open in a new tab checkbox.
    /// <para>
    /// Default value is 'Open link in a new tab'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Open link in a new tab")]
    [Description("Gets or sets the label of the open in a new tab checkbox.")]
    [Parameter]
    public string OpenInNewTabText { get; set; } = "Open link in a new tab";

    private string openInNewTabText => GetText(nameof(OpenInNewTabText), OpenInNewTabText, t => t.RichTextEditorOpenInNewTabText);

    /// <summary>
    /// Gets or sets the name of the orange color.
    /// <para>
    /// Default value is 'Orange'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Orange")]
    [Description("Gets or sets the name of the orange color.")]
    [Parameter]
    public string OrangeColorText { get; set; } = "Orange";

    private string orangeColorText => GetText(nameof(OrangeColorText), OrangeColorText, t => t.RichTextEditorOrangeColorText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Numbered list toolbar button.
    /// <para>
    /// Default value is 'Numbered list'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Numbered list")]
    [Description("Gets or sets the tooltip and accessible name of the Numbered list toolbar button.")]
    [Parameter]
    public string OrderedListButtonTitle { get; set; } = "Numbered list";

    private string orderedListButtonTitle => GetText(nameof(OrderedListButtonTitle), OrderedListButtonTitle, t => t.RichTextEditorOrderedListButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Outdent toolbar button.
    /// <para>
    /// Default value is 'Outdent'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Outdent")]
    [Description("Gets or sets the tooltip and accessible name of the Outdent toolbar button.")]
    [Parameter]
    public string OutdentButtonTitle { get; set; } = "Outdent";

    private string outdentButtonTitle => GetText(nameof(OutdentButtonTitle), OutdentButtonTitle, t => t.RichTextEditorOutdentButtonTitle);

    /// <summary>
    /// Gets or sets the name of the paragraph block style, in the block menu and the footer.
    /// <para>
    /// Default value is 'Paragraph'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Paragraph")]
    [Description("Gets or sets the name of the paragraph block style, in the block menu and the footer.")]
    [Parameter]
    public string ParagraphText { get; set; } = "Paragraph";

    private string paragraphText => GetText(nameof(ParagraphText), ParagraphText, t => t.RichTextEditorParagraphText);

    /// <summary>
    /// Gets or sets the name of the pink color.
    /// <para>
    /// Default value is 'Pink'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Pink")]
    [Description("Gets or sets the name of the pink color.")]
    [Parameter]
    public string PinkColorText { get; set; } = "Pink";

    private string pinkColorText => GetText(nameof(PinkColorText), PinkColorText, t => t.RichTextEditorPinkColorText);

    /// <summary>
    /// Gets or sets the message shown when inserting before previewing.
    /// <para>
    /// Default value is 'Preview an image before inserting it.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Preview an image before inserting it.")]
    [Description("Gets or sets the message shown when inserting before previewing.")]
    [Parameter]
    public string PreviewBeforeInsertText { get; set; } = "Preview an image before inserting it.";

    private string previewBeforeInsertText => GetText(nameof(PreviewBeforeInsertText), PreviewBeforeInsertText, t => t.RichTextEditorPreviewBeforeInsertText);

    /// <summary>
    /// Gets or sets the text of the image preview button.
    /// <para>
    /// Default value is 'Preview'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Preview")]
    [Description("Gets or sets the text of the image preview button.")]
    [Parameter]
    public string PreviewButtonText { get; set; } = "Preview";

    private string previewButtonText => GetText(nameof(PreviewButtonText), PreviewButtonText, t => t.RichTextEditorPreviewButtonText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Print toolbar button.
    /// <para>
    /// Default value is 'Print'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Print")]
    [Description("Gets or sets the tooltip and accessible name of the Print toolbar button.")]
    [Parameter]
    public string PrintButtonTitle { get; set; } = "Print";

    private string printButtonTitle => GetText(nameof(PrintButtonTitle), PrintButtonTitle, t => t.RichTextEditorPrintButtonTitle);

    /// <summary>
    /// Gets or sets the name of the red color.
    /// <para>
    /// Default value is 'Red'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Red")]
    [Description("Gets or sets the name of the red color.")]
    [Parameter]
    public string RedColorText { get; set; } = "Red";

    private string redColorText => GetText(nameof(RedColorText), RedColorText, t => t.RichTextEditorRedColorText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Redo toolbar button.
    /// <para>
    /// Default value is 'Redo'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Redo")]
    [Description("Gets or sets the tooltip and accessible name of the Redo toolbar button.")]
    [Parameter]
    public string RedoButtonTitle { get; set; } = "Redo";

    private string redoButtonTitle => GetText(nameof(RedoButtonTitle), RedoButtonTitle, t => t.RichTextEditorRedoButtonTitle);

    /// <summary>
    /// Gets or sets the label of the image render-as list.
    /// <para>
    /// Default value is 'Render as'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Render as")]
    [Description("Gets or sets the label of the image render-as list.")]
    [Parameter]
    public string RenderAsLabelText { get; set; } = "Render as";

    private string renderAsLabelText => GetText(nameof(RenderAsLabelText), RenderAsLabelText, t => t.RichTextEditorRenderAsLabelText);

    /// <summary>
    /// Gets or sets the label of the responsive image checkbox.
    /// <para>
    /// Default value is 'Responsive image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Responsive image")]
    [Description("Gets or sets the label of the responsive image checkbox.")]
    [Parameter]
    public string ResponsiveImageText { get; set; } = "Responsive image";

    private string responsiveImageText => GetText(nameof(ResponsiveImageText), ResponsiveImageText, t => t.RichTextEditorResponsiveImageText);

    /// <summary>
    /// Gets or sets the footer name of right alignment.
    /// <para>
    /// Default value is 'Right aligned'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Right aligned")]
    [Description("Gets or sets the footer name of right alignment.")]
    [Parameter]
    public string RightAlignedText { get; set; } = "Right aligned";

    private string rightAlignedText => GetText(nameof(RightAlignedText), RightAlignedText, t => t.RichTextEditorRightAlignedText);

    /// <summary>
    /// Gets or sets the name of right image alignment.
    /// <para>
    /// Default value is 'Right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Right")]
    [Description("Gets or sets the name of right image alignment.")]
    [Parameter]
    public string RightText { get; set; } = "Right";

    private string rightText => GetText(nameof(RightText), RightText, t => t.RichTextEditorRightText);

    /// <summary>
    /// Gets or sets the table menu item that opens the table dialog.
    /// <para>
    /// Default value is 'Rows and columns…'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rows and columns…")]
    [Description("Gets or sets the table menu item that opens the table dialog.")]
    [Parameter]
    public string RowsAndColumnsText { get; set; } = "Rows and columns…";

    private string rowsAndColumnsText => GetText(nameof(RowsAndColumnsText), RowsAndColumnsText, t => t.RichTextEditorRowsAndColumnsText);

    /// <summary>
    /// Gets or sets the label of the table rows field.
    /// <para>
    /// Default value is 'Rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rows")]
    [Description("Gets or sets the label of the table rows field.")]
    [Parameter]
    public string RowsLabelText { get; set; } = "Rows";

    private string rowsLabelText => GetText(nameof(RowsLabelText), RowsLabelText, t => t.RichTextEditorRowsLabelText);

    /// <summary>
    /// Gets or sets the submit button text of the image dialog when editing.
    /// <para>
    /// Default value is 'Save image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Save image")]
    [Description("Gets or sets the submit button text of the image dialog when editing.")]
    [Parameter]
    public string SaveImageSubmitText { get; set; } = "Save image";

    private string saveImageSubmitText => GetText(nameof(SaveImageSubmitText), SaveImageSubmitText, t => t.RichTextEditorSaveImageSubmitText);

    /// <summary>
    /// Gets or sets the submit button text of the link dialog when editing.
    /// <para>
    /// Default value is 'Save link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Save link")]
    [Description("Gets or sets the submit button text of the link dialog when editing.")]
    [Parameter]
    public string SaveLinkSubmitText { get; set; } = "Save link";

    private string saveLinkSubmitText => GetText(nameof(SaveLinkSubmitText), SaveLinkSubmitText, t => t.RichTextEditorSaveLinkSubmitText);

    /// <summary>
    /// Gets or sets the name of the standalone image render option.
    /// <para>
    /// Default value is 'Standalone image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Standalone image")]
    [Description("Gets or sets the name of the standalone image render option.")]
    [Parameter]
    public string StandaloneImageOptionText { get; set; } = "Standalone image";

    private string standaloneImageOptionText => GetText(nameof(StandaloneImageOptionText), StandaloneImageOptionText, t => t.RichTextEditorStandaloneImageOptionText);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Strikethrough toolbar button.
    /// <para>
    /// Default value is 'Strikethrough'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Strikethrough")]
    [Description("Gets or sets the tooltip and accessible name of the Strikethrough toolbar button.")]
    [Parameter]
    public string StrikethroughButtonTitle { get; set; } = "Strikethrough";

    private string strikethroughButtonTitle => GetText(nameof(StrikethroughButtonTitle), StrikethroughButtonTitle, t => t.RichTextEditorStrikethroughButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Subscript toolbar button.
    /// <para>
    /// Default value is 'Subscript'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Subscript")]
    [Description("Gets or sets the tooltip and accessible name of the Subscript toolbar button.")]
    [Parameter]
    public string SubscriptButtonTitle { get; set; } = "Subscript";

    private string subscriptButtonTitle => GetText(nameof(SubscriptButtonTitle), SubscriptButtonTitle, t => t.RichTextEditorSubscriptButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Superscript toolbar button.
    /// <para>
    /// Default value is 'Superscript'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Superscript")]
    [Description("Gets or sets the tooltip and accessible name of the Superscript toolbar button.")]
    [Parameter]
    public string SuperscriptButtonTitle { get; set; } = "Superscript";

    private string superscriptButtonTitle => GetText(nameof(SuperscriptButtonTitle), SuperscriptButtonTitle, t => t.RichTextEditorSuperscriptButtonTitle);

    /// <summary>
    /// Gets or sets the heading of the table actions section of the table menu.
    /// <para>
    /// Default value is 'Table actions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table actions")]
    [Description("Gets or sets the heading of the table actions section of the table menu.")]
    [Parameter]
    public string TableActionsText { get; set; } = "Table actions";

    private string tableActionsText => GetText(nameof(TableActionsText), TableActionsText, t => t.RichTextEditorTableActionsText);

    /// <summary>
    /// Gets or sets the heading of the table appearance section of the table menu.
    /// <para>
    /// Default value is 'Table appearance'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table appearance")]
    [Description("Gets or sets the heading of the table appearance section of the table menu.")]
    [Parameter]
    public string TableAppearanceText { get; set; } = "Table appearance";

    private string tableAppearanceText => GetText(nameof(TableAppearanceText), TableAppearanceText, t => t.RichTextEditorTableAppearanceText);

    /// <summary>
    /// Gets or sets the placeholder text format of an inserted table's body cells; {0} is the column number. Only {0} is supported, without a format specifier.
    /// <para>
    /// Default value is 'Cell {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Cell {0}")]
    [Description("Gets or sets the placeholder text format of an inserted table's body cells; {0} is the column number. Only {0} is supported, without a format specifier.")]
    [Parameter]
    public string TableBodyCellTextFormat { get; set; } = "Cell {0}";

    /// <summary>
    /// Gets or sets the footer name of a table cell.
    /// <para>
    /// Default value is 'Table cell'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table cell")]
    [Description("Gets or sets the footer name of a table cell.")]
    [Parameter]
    public string TableCellText { get; set; } = "Table cell";

    private string tableCellText => GetText(nameof(TableCellText), TableCellText, t => t.RichTextEditorTableCellText);

    /// <summary>
    /// Gets or sets the placeholder text format of an inserted table's header cells; {0} is the column number. Only {0} is supported, without a format specifier.
    /// <para>
    /// Default value is 'Header {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Header {0}")]
    [Description("Gets or sets the placeholder text format of an inserted table's header cells; {0} is the column number. Only {0} is supported, without a format specifier.")]
    [Parameter]
    public string TableHeaderCellTextFormat { get; set; } = "Header {0}";

    /// <summary>
    /// Gets or sets the footer name of a table header cell.
    /// <para>
    /// Default value is 'Table header'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table header")]
    [Description("Gets or sets the footer name of a table header cell.")]
    [Parameter]
    public string TableHeaderText { get; set; } = "Table header";

    private string tableHeaderText => GetText(nameof(TableHeaderText), TableHeaderText, t => t.RichTextEditorTableHeaderText);

    /// <summary>
    /// Gets or sets the validation message of the table rows and columns fields.
    /// <para>
    /// Default value is 'Enter a whole number from 1 to 20.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a whole number from 1 to 20.")]
    [Description("Gets or sets the validation message of the table rows and columns fields.")]
    [Parameter]
    public string TableSizeInvalidText { get; set; } = "Enter a whole number from 1 to 20.";

    private string tableSizeInvalidText => GetText(nameof(TableSizeInvalidText), TableSizeInvalidText, t => t.RichTextEditorTableSizeInvalidText);

    /// <summary>
    /// Gets or sets the table menu size item format; {0} is the column count and {1} the row count.
    /// <para>
    /// Default value is '{0} × {1} table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} × {1} table")]
    [Description("Gets or sets the table menu size item format; {0} is the column count and {1} the row count.")]
    [Parameter]
    public string TableSizeTextFormat { get; set; } = "{0} × {1} table";

    /// <summary>
    /// Gets or sets the accessible name of the text color toolbar group.
    /// <para>
    /// Default value is 'Text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Text color")]
    [Description("Gets or sets the accessible name of the text color toolbar group.")]
    [Parameter]
    public string TextColorGroupAriaLabel { get; set; } = "Text color";

    private string textColorGroupAriaLabel => GetText(nameof(TextColorGroupAriaLabel), TextColorGroupAriaLabel, t => t.RichTextEditorTextColorGroupAriaLabel);

    /// <summary>
    /// Gets or sets the accessible name of the text emphasis toolbar group.
    /// <para>
    /// Default value is 'Text emphasis'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Text emphasis")]
    [Description("Gets or sets the accessible name of the text emphasis toolbar group.")]
    [Parameter]
    public string TextEmphasisGroupAriaLabel { get; set; } = "Text emphasis";

    private string textEmphasisGroupAriaLabel => GetText(nameof(TextEmphasisGroupAriaLabel), TextEmphasisGroupAriaLabel, t => t.RichTextEditorTextEmphasisGroupAriaLabel);

    /// <summary>
    /// Gets or sets the table menu item that toggles borders.
    /// <para>
    /// Default value is 'Toggle borders'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle borders")]
    [Description("Gets or sets the table menu item that toggles borders.")]
    [Parameter]
    public string ToggleBordersText { get; set; } = "Toggle borders";

    private string toggleBordersText => GetText(nameof(ToggleBordersText), ToggleBordersText, t => t.RichTextEditorToggleBordersText);

    /// <summary>
    /// Gets or sets the table menu item that toggles compact spacing.
    /// <para>
    /// Default value is 'Toggle compact spacing'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle compact spacing")]
    [Description("Gets or sets the table menu item that toggles compact spacing.")]
    [Parameter]
    public string ToggleCompactSpacingText { get; set; } = "Toggle compact spacing";

    private string toggleCompactSpacingText => GetText(nameof(ToggleCompactSpacingText), ToggleCompactSpacingText, t => t.RichTextEditorToggleCompactSpacingText);

    /// <summary>
    /// Gets or sets the table menu item that toggles the header row.
    /// <para>
    /// Default value is 'Toggle header row'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle header row")]
    [Description("Gets or sets the table menu item that toggles the header row.")]
    [Parameter]
    public string ToggleHeaderRowText { get; set; } = "Toggle header row";

    private string toggleHeaderRowText => GetText(nameof(ToggleHeaderRowText), ToggleHeaderRowText, t => t.RichTextEditorToggleHeaderRowText);

    /// <summary>
    /// Gets or sets the table menu item that toggles hover rows.
    /// <para>
    /// Default value is 'Toggle hover rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle hover rows")]
    [Description("Gets or sets the table menu item that toggles hover rows.")]
    [Parameter]
    public string ToggleHoverRowsText { get; set; } = "Toggle hover rows";

    private string toggleHoverRowsText => GetText(nameof(ToggleHoverRowsText), ToggleHoverRowsText, t => t.RichTextEditorToggleHoverRowsText);

    /// <summary>
    /// Gets or sets the table menu item that toggles striped rows.
    /// <para>
    /// Default value is 'Toggle striped rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle striped rows")]
    [Description("Gets or sets the table menu item that toggles striped rows.")]
    [Parameter]
    public string ToggleStripedRowsText { get; set; } = "Toggle striped rows";

    private string toggleStripedRowsText => GetText(nameof(ToggleStripedRowsText), ToggleStripedRowsText, t => t.RichTextEditorToggleStripedRowsText);

    /// <summary>
    /// Gets or sets the accessible name of the formatting toolbar.
    /// <para>
    /// Default value is 'Rich text formatting toolbar'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rich text formatting toolbar")]
    [Description("Gets or sets the accessible name of the formatting toolbar.")]
    [Parameter]
    public string ToolbarAriaLabel { get; set; } = "Rich text formatting toolbar";

    private string toolbarAriaLabel => GetText(nameof(ToolbarAriaLabel), ToolbarAriaLabel, t => t.RichTextEditorToolbarAriaLabel);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Underline toolbar button.
    /// <para>
    /// Default value is 'Underline'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Underline")]
    [Description("Gets or sets the tooltip and accessible name of the Underline toolbar button.")]
    [Parameter]
    public string UnderlineButtonTitle { get; set; } = "Underline";

    private string underlineButtonTitle => GetText(nameof(UnderlineButtonTitle), UnderlineButtonTitle, t => t.RichTextEditorUnderlineButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Undo toolbar button.
    /// <para>
    /// Default value is 'Undo'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Undo")]
    [Description("Gets or sets the tooltip and accessible name of the Undo toolbar button.")]
    [Parameter]
    public string UndoButtonTitle { get; set; } = "Undo";

    private string undoButtonTitle => GetText(nameof(UndoButtonTitle), UndoButtonTitle, t => t.RichTextEditorUndoButtonTitle);

    /// <summary>
    /// Gets or sets the tooltip and accessible name of the Bulleted list toolbar button.
    /// <para>
    /// Default value is 'Bulleted list'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Bulleted list")]
    [Description("Gets or sets the tooltip and accessible name of the Bulleted list toolbar button.")]
    [Parameter]
    public string UnorderedListButtonTitle { get; set; } = "Bulleted list";

    private string unorderedListButtonTitle => GetText(nameof(UnorderedListButtonTitle), UnorderedListButtonTitle, t => t.RichTextEditorUnorderedListButtonTitle);

    /// <summary>
    /// Gets or sets the message shown when the uploaded image cannot be loaded.
    /// <para>
    /// Default value is 'The uploaded image could not be loaded.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The uploaded image could not be loaded.")]
    [Description("Gets or sets the message shown when the uploaded image cannot be loaded.")]
    [Parameter]
    public string UploadedImageLoadFailedText { get; set; } = "The uploaded image could not be loaded.";

    private string uploadedImageLoadFailedText => GetText(nameof(UploadedImageLoadFailedText), UploadedImageLoadFailedText, t => t.RichTextEditorUploadedImageLoadFailedText);

    /// <summary>
    /// Gets or sets the text of the upload image tab.
    /// <para>
    /// Default value is 'Upload image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Upload image")]
    [Description("Gets or sets the text of the upload image tab.")]
    [Parameter]
    public string UploadImageTabText { get; set; } = "Upload image";

    private string uploadImageTabText => GetText(nameof(UploadImageTabText), UploadImageTabText, t => t.RichTextEditorUploadImageTabText);

    /// <summary>
    /// Gets or sets the text of the image upload progress bar.
    /// <para>
    /// Default value is 'Uploading'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Uploading")]
    [Description("Gets or sets the text of the image upload progress bar.")]
    [Parameter]
    public string UploadingText { get; set; } = "Uploading";

    private string uploadingText => GetText(nameof(UploadingText), UploadingText, t => t.RichTextEditorUploadingText);

    /// <summary>
    /// Gets or sets the label of the image width field.
    /// <para>
    /// Default value is 'Width (px)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Width (px)")]
    [Description("Gets or sets the label of the image width field.")]
    [Parameter]
    public string WidthLabelText { get; set; } = "Width (px)";

    private string widthLabelText => GetText(nameof(WidthLabelText), WidthLabelText, t => t.RichTextEditorWidthLabelText);

    /// <summary>
    /// Gets or sets the footer word count format; {0} is the count. Only {0} is supported, without a format specifier.
    /// <para>
    /// Default value is '{0} words'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} words")]
    [Description("Gets or sets the footer word count format; {0} is the count. Only {0} is supported, without a format specifier.")]
    [Parameter]
    public string WordCountTextFormat { get; set; } = "{0} words";

    /// <summary>
    /// Gets or sets the name of the yellow color.
    /// <para>
    /// Default value is 'Yellow'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Yellow")]
    [Description("Gets or sets the name of the yellow color.")]
    [Parameter]
    public string YellowColorText { get; set; } = "Yellow";

    private string yellowColorText => GetText(nameof(YellowColorText), YellowColorText, t => t.RichTextEditorYellowColorText);

    #endregion
}
