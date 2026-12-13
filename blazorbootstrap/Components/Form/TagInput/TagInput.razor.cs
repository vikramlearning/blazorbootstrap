namespace BlazorBootstrap;

/// <summary>
/// Represents a Blazor component that lets users enter several values as removable tags.
/// </summary>
/// <remarks>
/// Typed text stays in the browser until a tag is committed (Enter, a separator, paste, or leaving the field),
/// so typing never waits for the server.
/// </remarks>
[AddedVersion("4.2.0")]
public partial class TagInput : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private const int DuplicateHighlightMilliseconds = 1500;

    /// <summary>
    /// The most <see cref="DataProvider" /> lookups one commit may make for values that are not among the listed suggestions,
    /// so a single message cannot cause unbounded calls.
    /// </summary>
    private const int MaxSuggestionLookupsPerCommit = 25;

    private const char Quote = '"';

    /// <summary>
    /// Pasted lists are split on line breaks and tabs as well as on <see cref="Separators" />.
    /// </summary>
    private static readonly string[] lineAndTabSeparators = { "\r\n", "\n", "\r", "\t" };

    private string? announcement;

    private bool announcementToggle;

    /// <summary>
    /// Runs commits and removals one at a time, so each one starts from the tags the previous one left.
    /// </summary>
    private readonly SemaphoreSlim changeLock = new(1, 1);

    private string countId = default!;

    private CancellationTokenSource? duplicateHighlightCancellationTokenSource;

    private int duplicateTagIndex = -1;

    private string feedbackId = default!;

    private FieldIdentifier fieldIdentifier;

    private ElementReference inputElement;

    /// <summary>
    /// Set first in <see cref="DisposeAsyncCore" />, so a script call that arrives during or after disposal does nothing.
    /// </summary>
    private bool isDisposed;

    private bool isLastTagSelected;

    private bool isLoadingSuggestions;

    private bool isRefused;

    private bool isScriptAttached;

    private bool isSuggestionListOpen;

    /// <summary>
    /// Cancelled on disposal; its token goes to <see cref="DataProvider" /> lookups made during a commit.
    /// </summary>
    private readonly CancellationTokenSource lifetimeCancellationTokenSource = new();

    private string? message;

    private DotNetObjectReference<TagInput>? objRef;

    private CancellationTokenSource? searchCancellationTokenSource;

    private string separatorsJson = "[]";

    /// <summary>
    /// The form whose validation changes re-render the field, so <c>aria-invalid</c> follows the field's messages.
    /// </summary>
    private EditContext? subscribedEditContext;

    private string suggestionListId = default!;

    /// <summary>
    /// <see cref="DataProvider" /> lookups the current commit has made, by value ignoring case. Commits run one at a time.
    /// </summary>
    private readonly Dictionary<string, string?> suggestionLookupResults = new(StringComparer.OrdinalIgnoreCase);

    private List<string> suggestions = new();

    #endregion

    #region Methods

    #region Protected Override Methods

    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            isDisposed = true;

            // The sources are cancelled and dropped, not disposed: they hold no timer, and work still awaiting their tokens
            // must never meet a disposed source.
            lifetimeCancellationTokenSource.Cancel();
            duplicateHighlightCancellationTokenSource?.Cancel();
            duplicateHighlightCancellationTokenSource = null;
            searchCancellationTokenSource?.Cancel();
            searchCancellationTokenSource = null;

            if (subscribedEditContext is not null)
                subscribedEditContext.OnValidationStateChanged -= OnValidationStateChanged;

            if (IsRenderComplete && isScriptAttached)
                await SafeInvokeVoidAsync("window.blazorBootstrap.tagInput.dispose", Element);

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // The script owns the text box, so it is attached whenever a text box is rendered and detached in ReadOnly mode,
        // where read-only tags must stay selectable for copying.
        if (!ReadOnly && !isScriptAttached)
        {
            isScriptAttached = true;
            await SafeInvokeVoidAsync("window.blazorBootstrap.tagInput.initialize", Element, inputElement, objRef);
        }
        else if (ReadOnly && isScriptAttached)
        {
            isScriptAttached = false;
            await SafeInvokeVoidAsync("window.blazorBootstrap.tagInput.dispose", Element);
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        objRef ??= DotNetObjectReference.Create(this);

        if (ValueExpression is not null)
            fieldIdentifier = FieldIdentifier.Create(ValueExpression);
    }

    protected override void OnParametersSet()
    {
        if (MaxTags is < 1)
            throw new InvalidOperationException($"The {nameof(MaxTags)} parameter value must be greater than or equal to 1.");

        if (MaxLength is < 1)
            throw new InvalidOperationException($"The {nameof(MaxLength)} parameter value must be greater than or equal to 1.");

        if (DebounceInterval < 0)
            throw new InvalidOperationException($"The {nameof(DebounceInterval)} parameter value must be greater than or equal to 0.");

        countId = $"{Id}-count";
        feedbackId = $"{Id}-feedback";
        suggestionListId = $"{Id}-suggestions";
        separatorsJson = System.Text.Json.JsonSerializer.Serialize(GetSeparators());

        if (!ReferenceEquals(EditContext, subscribedEditContext))
        {
            if (subscribedEditContext is not null)
                subscribedEditContext.OnValidationStateChanged -= OnValidationStateChanged;

            subscribedEditContext = EditContext;

            if (subscribedEditContext is not null)
                subscribedEditContext.OnValidationStateChanged += OnValidationStateChanged;
        }

        base.OnParametersSet();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Clears the Backspace highlight and the refusal state after the user edits the text or presses Escape. Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Clears the Backspace highlight and the refusal state after the user edits the text or presses Escape. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public async Task bbTagInputClearTransientState()
    {
        if (isDisposed || (!isLastTagSelected && !isRefused && message is null))
            return;

        isLastTagSelected = false;
        isRefused = false;
        message = null;

        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Closes the suggestion list and cancels a pending search, for Escape or an emptied text box. Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Closes the suggestion list and cancels a pending search, for Escape or an emptied text box. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public async Task bbTagInputCloseSuggestions()
    {
        if (isDisposed || !CloseSuggestions())
            return;

        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Adds the committed text as tags and returns the text to put back in the text box when the only value is refused. Called by the component's script.
    /// </summary>
    /// <param name="text">The committed text, which may hold several values.</param>
    /// <returns>The text to put back in the text box, or an empty string.</returns>
    [AddedVersion("4.2.0")]
    [Description("Adds the committed text as tags and returns the text to put back in the text box when the only value is refused. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task<string> bbTagInputCommit(string text) =>
        RunFromScriptAsync(() => CommitPartsAsync(SplitParts(text ?? string.Empty)), string.Empty);

    /// <summary>
    /// Asks <see cref="DataProvider" /> for suggestions after a typing pause of <see cref="DebounceInterval" />. Called by the component's script.
    /// </summary>
    /// <param name="text">The text in the text box.</param>
    [AddedVersion("4.2.0")]
    [Description("Asks DataProvider for suggestions after a typing pause of DebounceInterval. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbTagInputSearch(string text) =>
        RunFromScriptAsync(async () =>
        {
            await SearchAsync(text ?? string.Empty);
            return true;
        }, false);

    /// <summary>
    /// Handles Backspace in an empty text box: highlights the last tag, or removes it when it is already highlighted. Called by the component's script.
    /// </summary>
    /// <returns><see langword="true" /> when the last tag is now highlighted.</returns>
    [AddedVersion("4.2.0")]
    [Description("Handles Backspace in an empty text box: highlights the last tag, or removes it when it is already highlighted. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task<bool> bbTagInputSelectOrRemoveLastTag() =>
        RunFromScriptAsync(async () =>
        {
            if (!CanEdit || Tags.Count == 0)
                return false;

            if (isLastTagSelected)
            {
                await RemoveTagAsync(Tags.Count - 1);
                await InvokeAsync(StateHasChanged);

                return false;
            }

            isLastTagSelected = true;
            Announce(FormatText(nameof(TagSelectedTextFormat), TagSelectedTextFormat, t => t.TagInputTagSelectedTextFormat, Tags[^1]));
            await InvokeAsync(StateHasChanged);

            return true;
        }, false);

    /// <summary>
    /// Adds the chosen suggestion as one tag and returns it when it is refused, so it can be put back in the text box. Called by the component's script.
    /// </summary>
    /// <param name="value">The chosen suggestion.</param>
    /// <returns>The value to put back in the text box, or an empty string.</returns>
    [AddedVersion("4.2.0")]
    [Description("Adds the chosen suggestion as one tag and returns it when it is refused, so it can be put back in the text box. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task<string> bbTagInputSelectSuggestion(string value)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        var parts = trimmed.Length > 0 ? new List<(string Raw, string Value)> { (trimmed, trimmed) } : new List<(string Raw, string Value)>();

        // The value comes from the browser, so it is checked like a typed value: with custom values off it is accepted only
        // when it is one of the suggestions the server returned.
        return RunFromScriptAsync(() => CommitPartsAsync(parts), string.Empty);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sets the live region text. Identical consecutive texts alternate a trailing no-break space so screen readers announce them again.
    /// </summary>
    private void Announce(params string?[] texts)
    {
        var text = string.Join(" ", texts.Where(t => !string.IsNullOrWhiteSpace(t)));

        if (text.Length == 0)
            return;

        announcementToggle = !announcementToggle;
        announcement = announcementToggle ? text : text + " ";
    }

    /// <summary>
    /// Closes the suggestion list and cancels a pending search.
    /// </summary>
    /// <returns><see langword="true" /> when the list was open.</returns>
    private bool CloseSuggestions()
    {
        searchCancellationTokenSource?.Cancel();

        var wasOpen = isSuggestionListOpen;
        isSuggestionListOpen = false;
        isLoadingSuggestions = false;
        suggestions = new List<string>();

        return wasOpen;
    }

    private async Task<string> CommitPartsAsync(List<(string Raw, string Value)> parts)
    {
        if (!CanEdit || parts.Count == 0)
            return string.Empty;

        await changeLock.WaitAsync();

        try
        {
            if (isDisposed || !CanEdit)
                return string.Empty;

            return await CommitPartsCoreAsync(parts);
        }
        finally
        {
            changeLock.Release();
        }
    }

    private async Task<string> CommitPartsCoreAsync(List<(string Raw, string Value)> parts)
    {
        var currentSuggestions = suggestions;
        CloseSuggestions();
        isLastTagSelected = false;
        isRefused = false;
        message = null;

        suggestionLookupResults.Clear();
        var tags = new List<string>(Tags);
        var added = new List<string>();
        var refusals = new List<(string Part, string Reason, bool IsDuplicate)>();
        var duplicateIndex = -1;

        foreach (var part in parts)
        {
            var (refusal, value, existingIndex) = await GetRefusalAsync(part.Value, tags, currentSuggestions);

            if (refusal is null)
            {
                tags.Add(value);
                added.Add(value);
                continue;
            }

            refusals.Add((part.Value, refusal, existingIndex >= 0));

            if (duplicateIndex < 0)
                duplicateIndex = existingIndex;
        }

        if (isDisposed)
            return string.Empty;

        var isSingleRefusal = parts.Count == 1 && refusals.Count == 1;

        if (isSingleRefusal)
        {
            message = refusals[0].Reason;
            isRefused = true;
        }
        else if (refusals.Count > 0)
        {
            // Each refused part is named once with its reason; a duplicate's reason already names the value.
            var notAdded = refusals.Select(r => r.IsDuplicate ? r.Reason : $"{r.Part} ({r.Reason})").Distinct();
            message = FormatText(nameof(ValuesNotAddedTextFormat), ValuesNotAddedTextFormat, t => t.TagInputValuesNotAddedTextFormat, string.Join("; ", notAdded));
        }

        Announce(added.Count > 0 ? FormatText(nameof(TagAddedTextFormat), TagAddedTextFormat, t => t.TagInputTagAddedTextFormat, string.Join(", ", added)) : null, message);

        if (added.Count > 0)
            await UpdateValueAsync(tags);

        foreach (var tag in added)
            await OnTagAdded.InvokeAsync(tag);

        await InvokeAsync(StateHasChanged);

        if (duplicateIndex >= 0)
            _ = HighlightDuplicateAsync(duplicateIndex);

        return isSingleRefusal ? parts[0].Raw : string.Empty;
    }

    /// <summary>
    /// Finds the suggestion equal to <paramref name="value" />, ignoring case: first among the listed suggestions, then by asking <see cref="DataProvider" />.
    /// </summary>
    /// <remarks>
    /// One commit makes at most <see cref="MaxSuggestionLookupsPerCommit" /> lookups, each value once, with a token cancelled on disposal.
    /// A value past that limit is treated as not a suggestion.
    /// </remarks>
    private async Task<string?> FindSuggestionAsync(string value, List<string> listedSuggestions)
    {
        var match = listedSuggestions.Find(s => string.Equals(s, value, StringComparison.OrdinalIgnoreCase));

        if (match is not null || DataProvider is null)
            return match;

        if (suggestionLookupResults.TryGetValue(value, out var known))
            return known;

        if (suggestionLookupResults.Count >= MaxSuggestionLookupsPerCommit)
            return null;

        var result = await DataProvider(new TagInputDataProviderRequest { Text = value, CancellationToken = lifetimeCancellationTokenSource.Token });
        var found = result?.Data?.FirstOrDefault(s => string.Equals(s?.Trim(), value, StringComparison.OrdinalIgnoreCase))?.Trim();
        suggestionLookupResults[value] = found;

        return found;
    }

    private async Task FocusInputAsync()
    {
        if (!ReadOnly && !Disabled)
            await SafeInvokeVoidAsync("window.blazorBootstrap.tagInput.focusInput", inputElement);
    }

    private string? GetDescribedBy()
    {
        var ids = new List<string>();

        if (AdditionalAttributes?.TryGetValue("aria-describedby", out var appIds) == true && appIds is not null)
            ids.Add(appIds.ToString()!);

        if (message is not null)
            ids.Add(feedbackId);

        if (IsTagLimitReached)
            ids.Add(countId);

        return ids.Count > 0 ? string.Join(" ", ids) : null;
    }

    /// <summary>
    /// Checks one value in the documented order: duplicate, tag limit, length, custom value, then <see cref="ValidateTag" />.
    /// With custom values off, a value is replaced by the suggestion it matches, ignoring case.
    /// </summary>
    /// <returns>The refusal message, or <see langword="null" />; the value to add; and the index of an existing duplicate, or -1.</returns>
    private async Task<(string? Refusal, string Value, int DuplicateIndex)> GetRefusalAsync(string value, List<string> tags, List<string> listedSuggestions)
    {
        if (!AllowDuplicates)
        {
            var duplicateIndex = tags.FindIndex(t => string.Equals(t.Trim(), value, StringComparison.OrdinalIgnoreCase));

            if (duplicateIndex >= 0)
                return (FormatText(nameof(DuplicateTagTextFormat), DuplicateTagTextFormat, t => t.TagInputDuplicateTagTextFormat, value), value, duplicateIndex);
        }

        if (MaxTags.HasValue && tags.Count >= MaxTags.Value)
            return (FormatText(nameof(MaxTagsTextFormat), MaxTagsTextFormat, t => t.TagInputMaxTagsTextFormat, MaxTags.Value), value, -1);

        if (MaxLength.HasValue && value.Length > MaxLength.Value)
            return (FormatText(nameof(MaxLengthTextFormat), MaxLengthTextFormat, t => t.TagInputMaxLengthTextFormat, MaxLength.Value), value, -1);

        if (!AllowCustomValues)
        {
            var match = await FindSuggestionAsync(value, listedSuggestions);

            if (match is null)
                return (GetText(nameof(CustomValueNotAllowedText), CustomValueNotAllowedText, t => t.TagInputCustomValueNotAllowedText), value, -1);

            value = match;
        }

        var validationMessage = ValidateTag?.Invoke(value);

        return (string.IsNullOrWhiteSpace(validationMessage) ? null : validationMessage, value, -1);
    }

    private string GetRemoveTagAriaLabel(string tag) =>
        FormatText(nameof(RemoveTagAriaLabelFormat), RemoveTagAriaLabelFormat, t => t.TagInputRemoveTagAriaLabelFormat, tag);

    private string[] GetSeparators() =>
        Separators?.Where(s => !string.IsNullOrEmpty(s) && !s.Contains(Quote)).Distinct().OrderByDescending(s => s.Length).ToArray() ?? Array.Empty<string>();

    private string GetTagClassNames(int index) =>
        BuildClassNames(
            ("badge", true),
            ("rounded-pill", true),
            (Color.ToTagInputColorClass(), true),
            ("bb-tag-input-tag", true),
            ("bb-tag-input-tag-selected", isLastTagSelected && index == Tags.Count - 1),
            ("bb-tag-input-tag-duplicate", index == duplicateTagIndex));

    private string GetTagCountText() =>
        FormatText(nameof(TagCountTextFormat), TagCountTextFormat, t => t.TagInputTagCountTextFormat, Tags.Count, MaxTags);

    private async Task HighlightDuplicateAsync(int index)
    {
        if (isDisposed)
            return;

        duplicateHighlightCancellationTokenSource?.Cancel();
        duplicateHighlightCancellationTokenSource = new CancellationTokenSource();

        var token = duplicateHighlightCancellationTokenSource.Token;

        duplicateTagIndex = index;
        await InvokeAsync(StateHasChanged);

        try
        {
            await Task.Delay(DuplicateHighlightMilliseconds, token);
        }
        catch (OperationCanceledException)
        {
            // A newer duplicate, a removal or disposal replaced this highlight.
            return;
        }

        if (isDisposed)
            return;

        duplicateTagIndex = -1;
        await InvokeAsync(StateHasChanged);
    }

    private async Task OnRemoveButtonClickAsync(int index)
    {
        await RemoveTagAsync(index);
        await FocusInputAsync();
    }

    /// <summary>
    /// Re-renders after the form validates, so the field's invalid state and <c>aria-invalid</c> match its messages.
    /// </summary>
    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e)
    {
        if (!isDisposed)
            _ = InvokeAsync(StateHasChanged);
    }

    private async Task RemoveTagAsync(int index)
    {
        await changeLock.WaitAsync();

        try
        {
            if (isDisposed || !CanEdit || index < 0 || index >= Tags.Count)
                return;

            var tag = Tags[index];
            var tags = new List<string>(Tags);
            tags.RemoveAt(index);

            isLastTagSelected = false;
            duplicateHighlightCancellationTokenSource?.Cancel();
            duplicateTagIndex = -1;
            Announce(FormatText(nameof(TagRemovedTextFormat), TagRemovedTextFormat, t => t.TagInputTagRemovedTextFormat, tag));

            await UpdateValueAsync(tags);
            await OnTagRemoved.InvokeAsync(tag);
        }
        finally
        {
            changeLock.Release();
        }
    }

    /// <summary>
    /// Runs work started by the component's script. An exception from app code (<see cref="DataProvider" />, <see cref="ValidateTag" />
    /// or an event handler) is handed to the renderer, so it surfaces like an exception in an event handler instead of being lost
    /// in the script call.
    /// </summary>
    /// <remarks>
    /// The component's own cancellations, which happen only on disposal here, end quietly. Any other
    /// <see cref="OperationCanceledException" />, such as a provider's own timeout, is an app exception and is dispatched.
    /// </remarks>
    private async Task<T> RunFromScriptAsync<T>(Func<Task<T>> work, T fallback)
    {
        if (isDisposed)
            return fallback;

        try
        {
            return await work();
        }
        catch (Exception exception)
        {
            if (!isDisposed)
                await DispatchExceptionAsync(exception);

            return fallback;
        }
    }

    private async Task SearchAsync(string text)
    {
        if (isDisposed || DataProvider is null || !CanEdit)
            return;

        var trimmed = text.Trim();

        if (trimmed.Length == 0)
        {
            if (CloseSuggestions())
                await InvokeAsync(StateHasChanged);

            return;
        }

        searchCancellationTokenSource?.Cancel();
        searchCancellationTokenSource = new CancellationTokenSource();

        var token = searchCancellationTokenSource.Token;

        isSuggestionListOpen = true;
        isLoadingSuggestions = true;
        await InvokeAsync(StateHasChanged);

        TagInputDataProviderResult? result;

        try
        {
            result = await DataProvider(new TagInputDataProviderRequest { Text = trimmed, CancellationToken = token });
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // A newer search, a commit, Escape or disposal cancelled this one.
            return;
        }
        catch when (!token.IsCancellationRequested)
        {
            // The provider failed on its own: close the list instead of leaving it loading, then let the exception surface.
            CloseSuggestions();
            await InvokeAsync(StateHasChanged);

            throw;
        }

        if (token.IsCancellationRequested)
            return;

        suggestions = (result?.Data ?? Enumerable.Empty<string>())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Where(s => !Tags.Any(t => string.Equals(t.Trim(), s, StringComparison.OrdinalIgnoreCase)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        isLoadingSuggestions = false;

        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Splits text on <see cref="Separators" />, line breaks and tabs. A separator inside double quotes does not split,
    /// and the quotes are removed, so <c>"Smith, John"</c> is one value. An unclosed quote keeps separators to the end of the
    /// text and is dropped. Each value is trimmed; empty values are left out.
    /// </summary>
    /// <returns>Each part's raw text, trimmed, and its value.</returns>
    private List<(string Raw, string Value)> SplitParts(string text)
    {
        var separators = GetSeparators().Concat(lineAndTabSeparators).ToArray();
        var parts = new List<(string Raw, string Value)>();
        var isInQuote = false;
        var start = 0;
        var i = 0;

        while (i < text.Length)
        {
            if (text[i] == Quote)
            {
                isInQuote = !isInQuote;
                i++;
                continue;
            }

            var separator = isInQuote ? null : Array.Find(separators, s => text.AsSpan(i).StartsWith(s, StringComparison.Ordinal));

            if (separator is null)
            {
                i++;
                continue;
            }

            AddPart(text[start..i]);
            i += separator.Length;
            start = i;
        }

        AddPart(text[start..]);

        return parts;

        void AddPart(string raw)
        {
            var value = raw.Replace(Quote.ToString(), string.Empty).Trim();

            if (value.Length > 0)
                parts.Add((raw.Trim(), value));
        }
    }

    /// <summary>
    /// Hands the parent a new list, so the bound list is never changed in place, then notifies the <see cref="EditContext" />.
    /// </summary>
    private async Task UpdateValueAsync(List<string> tags)
    {
        Value = tags;

        await ValueChanged.InvokeAsync(tags);

        if (fieldIdentifier.FieldName is not null)
            EditContext?.NotifyFieldChanged(fieldIdentifier);
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets whether values that are not suggestions can be added. When <see langword="false" />, a typed value is added only
    /// when it matches a suggestion from <see cref="DataProvider" />, ignoring case. This limits what can be entered;
    /// it is not an authorization check, so validate saved values on the server.
    /// <para>
    /// Default value is <see langword="true" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(true)]
    [Description("Gets or sets whether values that are not suggestions can be added. When false, a typed value is added only when it matches a suggestion from DataProvider, ignoring case. This limits what can be entered; it is not an authorization check, so validate saved values on the server.")]
    [Parameter]
    public bool AllowCustomValues { get; set; } = true;

    /// <summary>
    /// Gets or sets whether a value equal to an existing tag, ignoring case, can be added.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether a value equal to an existing tag, compared ignoring case after trimming, can be added.")]
    [Parameter]
    public bool AllowDuplicates { get; set; }

    private bool CanEdit => !Disabled && !ReadOnly;

    protected override string? ClassNames =>
        BuildClassNames(Class,
            ("bb-tag-input", true),
            ("form-control", true),
            (Size.ToTagInputSizeClass(), true),
            ("bb-tag-input-disabled", Disabled),
            ("bb-tag-input-readonly", ReadOnly),
            ("is-invalid", isRefused),
            (fieldCssClasses, true));

    /// <summary>
    /// Gets or sets the color of the tags.
    /// <para>
    /// Default value is <see cref="TagInputColor.Secondary" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(TagInputColor.Secondary)]
    [Description("Gets or sets the color of the tags.")]
    [Parameter]
    public TagInputColor Color { get; set; } = TagInputColor.Secondary;

    /// <summary>
    /// Gets or sets the message shown when a value is not one of the suggestions and <see cref="AllowCustomValues" /> is <see langword="false" />.
    /// <para>
    /// Default value is 'Choose a value from the suggestions.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose a value from the suggestions.")]
    [Description("Gets or sets the message shown when a value is not one of the suggestions and AllowCustomValues is false.")]
    [Parameter]
    public string CustomValueNotAllowedText { get; set; } = "Choose a value from the suggestions.";

    /// <summary>
    /// Gets or sets the method that returns suggestions for the typed text. Values already added as tags are left out of the list.
    /// <para>
    /// Default value is <see langword="null" /> (no suggestions).
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the method that returns suggestions for the typed text. Values already added as tags are left out of the list.")]
    [Parameter]
    public TagInputDataProviderDelegate? DataProvider { get; set; }

    /// <summary>
    /// Gets or sets the typing pause, in milliseconds, before <see cref="DataProvider" /> is asked for suggestions. A newer keystroke cancels the pending request.
    /// <para>
    /// Default value is 1000.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(1000)]
    [Description("Gets or sets the typing pause, in milliseconds, before DataProvider is asked for suggestions. A newer keystroke cancels the pending request.")]
    [Parameter]
    public int DebounceInterval { get; set; } = 1000;

    /// <summary>
    /// Gets or sets the disabled state.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether the tag input is disabled. When true, the field is greyed, tags have no remove buttons, and the field is not in the tab order.")]
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the format of the message shown when a value is already a tag. Placeholder {0} is the value.
    /// <para>
    /// Default value is '“{0}” is already added.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("“{0}” is already added.")]
    [Description("Gets or sets the format of the message shown when a value is already a tag. Placeholder {0} is the value.")]
    [Parameter]
    public string DuplicateTagTextFormat { get; set; } = "“{0}” is already added.";

    [CascadingParameter] private EditContext EditContext { get; set; } = default!;

    /// <summary>
    /// Gets or sets the text shown when <see cref="DataProvider" /> returns no suggestion.
    /// <para>
    /// Default value is 'No suggestions found.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No suggestions found.")]
    [Description("Gets or sets the text shown when DataProvider returns no suggestion.")]
    [Parameter]
    public string EmptyText { get; set; } = "No suggestions found.";

    private string fieldCssClasses =>
        EditContext is not null && fieldIdentifier.FieldName is not null
            ? EditContext.FieldCssClass(fieldIdentifier)
            : "";

    private bool HasDataProvider => DataProvider is not null;

    /// <summary>
    /// Whether the form holds a validation message for the bound value.
    /// </summary>
    private bool HasValidationMessages =>
        EditContext is not null && fieldIdentifier.FieldName is not null && EditContext.GetValidationMessages(fieldIdentifier).Any();

    private bool IsTagLimitReached => MaxTags.HasValue && Tags.Count >= MaxTags.Value;

    /// <summary>
    /// Gets or sets the text shown while <see cref="DataProvider" /> loads suggestions.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Gets or sets the text shown while DataProvider loads suggestions.")]
    [Parameter]
    public string LoadingText { get; set; } = "Loading...";

    /// <summary>
    /// Gets or sets the maximum length of each tag in characters, after trimming.
    /// <para>
    /// Default value is <see langword="null" /> (no limit).
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the maximum length of each tag in characters, after trimming. Must be greater than or equal to 1; null means no limit.")]
    [Parameter]
    public int? MaxLength { get; set; }

    /// <summary>
    /// Gets or sets the format of the message shown when a value is too long. Placeholder {0} is <see cref="MaxLength" />.
    /// <para>
    /// Default value is 'A tag can be up to {0} characters.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("A tag can be up to {0} characters.")]
    [Description("Gets or sets the format of the message shown when a value is too long. Placeholder {0} is the maximum length.")]
    [Parameter]
    public string MaxLengthTextFormat { get; set; } = "A tag can be up to {0} characters.";

    /// <summary>
    /// Gets or sets the maximum number of tags users can add. A starting list over the limit is shown as given.
    /// <para>
    /// Default value is <see langword="null" /> (no limit).
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the maximum number of tags users can add. Must be greater than or equal to 1; null means no limit. A starting list over the limit is shown as given.")]
    [Parameter]
    public int? MaxTags { get; set; }

    /// <summary>
    /// Gets or sets the format of the message shown when the tag limit is reached. Placeholder {0} is <see cref="MaxTags" />.
    /// <para>
    /// Default value is 'You can add up to {0} tags.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("You can add up to {0} tags.")]
    [Description("Gets or sets the format of the message shown when the tag limit is reached. Placeholder {0} is the maximum number of tags.")]
    [Parameter]
    public string MaxTagsTextFormat { get; set; } = "You can add up to {0} tags.";

    /// <summary>
    /// This event fires once for each tag added, including each value of a paste. It does not fire for a refused value.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Fires once for each tag added, including each value of a paste. It does not fire for a refused value.")]
    [Parameter]
    public EventCallback<string> OnTagAdded { get; set; }

    /// <summary>
    /// This event fires once for each tag removed with its remove button or Backspace.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Fires once for each tag removed with its remove button or Backspace.")]
    [Parameter]
    public EventCallback<string> OnTagRemoved { get; set; }

    /// <summary>
    /// Gets or sets the placeholder shown in the empty text box.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the placeholder shown in the empty text box.")]
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>
    /// Gets or sets the read-only state.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether the tag input is read-only. When true, tags are shown without remove buttons or a text box, and the list stays focusable and copyable.")]
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>
    /// Gets or sets the format of the accessible name of each tag's remove button. Placeholder {0} is the tag.
    /// <para>
    /// Default value is 'Remove tag: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove tag: {0}")]
    [Description("Gets or sets the format of the accessible name of each tag's remove button. Placeholder {0} is the tag.")]
    [Parameter]
    public string RemoveTagAriaLabelFormat { get; set; } = "Remove tag: {0}";

    /// <summary>
    /// Gets or sets the texts that add a tag when typed. Pasted text is also split on line breaks and tabs.
    /// A separator inside double quotes does not split. Separators that contain a double quote are ignored.
    /// <para>
    /// Default value is a comma.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(new string[] { "," })]
    [Description("Gets or sets the texts that add a tag when typed. Pasted text is also split on line breaks and tabs. A separator inside double quotes does not split.")]
    [Parameter]
    public string[] Separators { get; set; } = { "," };

    /// <summary>
    /// Gets or sets the size of the field.
    /// <para>
    /// Default value is <see cref="TagInputSize.Default" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(TagInputSize.Default)]
    [Description("Gets or sets the size of the field.")]
    [Parameter]
    public TagInputSize Size { get; set; } = TagInputSize.Default;

    /// <summary>
    /// Gets or sets the accessible name of the suggestion list.
    /// <para>
    /// Default value is 'Suggestions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Suggestions")]
    [Description("Gets or sets the accessible name of the suggestion list.")]
    [Parameter]
    public string SuggestionListAriaLabel { get; set; } = "Suggestions";

    /// <summary>
    /// Gets or sets the format of the screen-reader announcement when tags are added. Placeholder {0} is the added tags.
    /// <para>
    /// Default value is '{0} added'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} added")]
    [Description("Gets or sets the format of the screen-reader announcement when tags are added. Placeholder {0} is the added tags.")]
    [Parameter]
    public string TagAddedTextFormat { get; set; } = "{0} added";

    /// <summary>
    /// Gets or sets the format of the count shown once <see cref="MaxTags" /> is reached. Placeholder {0} is the number of tags and {1} is <see cref="MaxTags" />.
    /// <para>
    /// Default value is '{0} of {1} tags'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} of {1} tags")]
    [Description("Gets or sets the format of the count shown once the tag limit is reached. Placeholder {0} is the number of tags and {1} is the maximum.")]
    [Parameter]
    public string TagCountTextFormat { get; set; } = "{0} of {1} tags";

    /// <summary>
    /// Gets or sets the format of the screen-reader announcement when a tag is removed. Placeholder {0} is the tag.
    /// <para>
    /// Default value is '{0} removed'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} removed")]
    [Description("Gets or sets the format of the screen-reader announcement when a tag is removed. Placeholder {0} is the tag.")]
    [Parameter]
    public string TagRemovedTextFormat { get; set; } = "{0} removed";

    private IReadOnlyList<string> Tags => Value ?? (IReadOnlyList<string>)Array.Empty<string>();

    /// <summary>
    /// Gets or sets the format of the screen-reader announcement when Backspace highlights the last tag. Placeholder {0} is the tag.
    /// <para>
    /// Default value is '{0} selected, press Backspace again to remove it'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} selected, press Backspace again to remove it")]
    [Description("Gets or sets the format of the screen-reader announcement when Backspace highlights the last tag. Placeholder {0} is the tag.")]
    [Parameter]
    public string TagSelectedTextFormat { get; set; } = "{0} selected, press Backspace again to remove it";

    /// <summary>
    /// Gets or sets a callback that checks each value before it is added. Return a message to refuse the value, or <see langword="null" /> to accept it.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a callback that checks each value before it is added. Return a message to refuse the value, or null to accept it.")]
    [Parameter]
    public Func<string, string?>? ValidateTag { get; set; }

    /// <summary>
    /// Gets or sets the tags. A <see langword="null" /> list shows as empty, and a starting list is shown as given.
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the tags. A null list shows as empty, and a starting list is shown as given. Each change hands ValueChanged a new list.")]
    [Parameter]
    public List<string>? Value { get; set; }

    /// <summary>
    /// This event fires with a new list whenever tags are added or removed.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Fires with a new list whenever tags are added or removed. The bound list is never changed in place.")]
    [Parameter]
    public EventCallback<List<string>> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets an expression that identifies the bound value.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the expression that identifies the bound value for validation and EditContext notifications.")]
    [Parameter]
    public Expression<Func<List<string>?>>? ValueExpression { get; set; }

    /// <summary>
    /// Gets or sets the format of the message listing the pasted values that were not added. Placeholder {0} is each value that was not added, with its reason.
    /// <para>
    /// Default value is 'Not added: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Not added: {0}")]
    [Description("Gets or sets the format of the message listing the pasted values that were not added. Placeholder {0} is each value that was not added, with its reason.")]
    [Parameter]
    public string ValuesNotAddedTextFormat { get; set; } = "Not added: {0}";

    #endregion
}
