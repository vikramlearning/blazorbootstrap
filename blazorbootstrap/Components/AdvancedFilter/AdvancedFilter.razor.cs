using System.Text;

namespace BlazorBootstrap;

/// <summary>
/// A filter bar for any table, grid, list, or page: one box that shows each filter as a token. It never touches the data. It hands the
/// page an <see cref="AdvancedFilterGroup" />, and the page applies it to a list or a database query, or stores it as JSON.
/// Declare the fields as <see cref="AdvancedFilterField{TItem}" /> children.
/// </summary>
/// <typeparam name="TItem">The type of the rows the filter is for.</typeparam>
[AddedVersion("4.2.0")]
public partial class AdvancedFilter<TItem> : BlazorBootstrapComponentBase, IHandleEvent
{
    #region Fields and Constants

    /// <summary>
    /// Stands for the first part of a formatted text while the text is split; each further part uses the next character.
    /// They lie in Unicode's private use area, so no text holds them.
    /// </summary>
    private const char FirstPartMark = '\uE000';

    /// <summary>
    /// The longest list of fields shown without a search box.
    /// </summary>
    private const int MaxFieldsWithoutSearch = 10;

    private const int MaxSuggestions = 10;

    private const int MaxUndoSteps = 30;

    private string? announcement;

    private bool announcementToggle;

    /// <summary>
    /// The component that builds the bar. A field that changes outside the filter's own render renders only this component.
    /// </summary>
    private TableDefer? barDefer;

    /// <summary>
    /// The filter as it is being changed in the builder. It outlives the panel, so unapplied changes are still there when the builder is
    /// opened again, and it is dropped when the filter changes in another way.
    /// </summary>
    private GroupDraft? builder;

    /// <summary>
    /// The place of the token that opened the builder, or -1 for the menu.
    /// </summary>
    private int builderToken = -1;

    /// <summary>
    /// The condition being typed in the menu or changed in the editor.
    /// </summary>
    private FilterDraft? draft;

    private readonly List<AdvancedFilterField<TItem>> fields = new();

    /// <summary>
    /// The text in the search box of the field list.
    /// </summary>
    private string fieldSearch = string.Empty;

    /// <summary>
    /// The filter the bar shows. It is ahead of <see cref="Value" /> until the page has taken over a change.
    /// </summary>
    private AdvancedFilterGroup filter = new();

    /// <summary>
    /// The element the script focuses after the next render, after a number that makes every request a new one.
    /// </summary>
    private string? focusRequest;

    private int focusRequestNumber;

    /// <summary>
    /// <see langword="true" /> from the start of the filter's render until <see cref="TableDefer" /> builds the bar.
    /// A field change in that window is picked up by the same pass, so it needs no extra render.
    /// </summary>
    private bool isBarRenderPending;

    /// <summary>
    /// Set first in <see cref="DisposeAsyncCore" />, so a script call that arrives during or after disposal does nothing.
    /// </summary>
    private bool isDisposed;

    /// <summary>
    /// Set after the first interactive render. Static rendering and prerendering never get there, so they show the tokens with nothing
    /// to click.
    /// </summary>
    private bool isInteractive;

    /// <summary>
    /// Set by the first Backspace in an empty text box; the second one removes the last token.
    /// </summary>
    private bool isLastTokenSelected;

    /// <summary>
    /// The <see cref="Value" /> of the last parameter set, to tell a filter set by the page from a render that repeats the old one.
    /// </summary>
    private AdvancedFilterGroup? lastValue;

    /// <summary>
    /// The field whose values the menu shows.
    /// </summary>
    private AdvancedFilterField<TItem>? menuField;

    /// <summary>
    /// The operator a value picked in the menu gets.
    /// </summary>
    private FilterOperator menuOperator;

    private int nextRuleKey = 1;

    private DotNetObjectReference<AdvancedFilter<TItem>>? objRef;

    /// <summary>
    /// The key of the condition whose field list is open, or <see langword="null" />.
    /// </summary>
    private int? openFieldList;

    private Panel panel;

    private IReadOnlyList<Suggestion> suggestions = Array.Empty<Suggestion>();

    /// <summary>
    /// The typed text the suggestions are for.
    /// </summary>
    private string suggestionText = string.Empty;

    /// <summary>
    /// The value box the user is typing in. Typing in one box is one step to undo.
    /// </summary>
    private (int Key, int Position)? typingPlace;

    /// <summary>
    /// The builder's earlier states, the newest one last.
    /// </summary>
    private readonly List<GroupDraft> undoSteps = new();

    #endregion

    #region Methods

    #region Protected Override Methods

    /// <inheritdoc />
    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            isDisposed = true;

            if (IsRenderComplete)
                await SafeInvokeVoidAsync("window.blazorBootstrap.advancedFilter.dispose", Element);

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            isInteractive = true;
            objRef ??= DotNetObjectReference.Create(this);
            await SafeInvokeVoidAsync("window.blazorBootstrap.advancedFilter.initialize", Element, objRef);
            StateHasChanged();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (MaxDepth < 0)
            throw new InvalidOperationException($"The {nameof(MaxDepth)} parameter value must be greater than or equal to 0.");

        if (!ReferenceEquals(Value, lastValue))
        {
            lastValue = Value;

            if (!ReferenceEquals(Value, filter))
            {
                // An open editor belongs to the filter the page has just replaced.
                ClosePanel();
                DropBuilder();
                isLastTokenSelected = false;

                // As in SetFilterAsync, an empty filter always matches all.
                filter = Value is { Rules.Count: > 0 } ? Value : new AdvancedFilterGroup();
            }
        }

        base.OnParametersSet();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Opens the values of the first field that matches the text, for Enter in the search box of the field list. Called by the component's script.
    /// </summary>
    /// <param name="text">The text in the search box.</param>
    [AddedVersion("4.2.0")]
    [Description("Opens the values of the first field that matches the text, for Enter in the search box of the field list. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterChooseFirstField(string text) =>
        RunFromScriptAsync(() =>
        {
            if ((panel == Panel.Fields || openFieldList is not null) && FindFields(text).OrderBy(field => !string.IsNullOrWhiteSpace(field.Group)).FirstOrDefault() is { } field)
            {
                if (FindOpenFieldDraft() is { } condition)
                    PickField(condition, field);
                else
                    OpenValueStep(field);
            }

            return Task.CompletedTask;
        });

    /// <summary>
    /// Clears the Backspace highlight after the user types, presses Escape, or leaves the text box. Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Clears the Backspace highlight after the user types, presses Escape, or leaves the text box. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterClearSelection() =>
        RunFromScriptAsync(() =>
        {
            isLastTokenSelected = false;
            return Task.CompletedTask;
        });

    /// <summary>
    /// Closes the open panel without changing the filter, for Escape, a click outside, or leaving the component. Called by the component's script.
    /// </summary>
    /// <param name="returnFocus">Whether focus goes back to where the panel was opened from.</param>
    [AddedVersion("4.2.0")]
    [Description("Closes the open panel without changing the filter, for Escape, a click outside, or leaving the component. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterClose(bool returnFocus) =>
        RunFromScriptAsync(() =>
        {
            // Escape in an open field list closes only the list.
            if (returnFocus && FindOpenFieldDraft() is { } condition)
                ToggleFieldList(condition);
            else if (returnFocus)
                CancelPanel();
            else
                ClosePanel();

            return Task.CompletedTask;
        });

    /// <summary>
    /// Closes the suggestions and leaves every other panel open, because on a slow connection the user may have opened one since.
    /// Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Closes the suggestions and leaves every other panel open, because on a slow connection the user may have opened one since. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterCloseSuggestions() =>
        RunFromScriptAsync(() =>
        {
            if (panel == Panel.Suggestions)
                ClosePanel();

            return Task.CompletedTask;
        });

    /// <summary>
    /// Takes the chosen suggestion for the typed text: adds its filter, or asks for the value it still needs. Called by the component's script.
    /// </summary>
    /// <param name="text">The text in the text box.</param>
    /// <param name="index">
    /// The place of the chosen suggestion, or -1 for the first one, for Enter pressed before the suggestions for the text have arrived.
    /// </param>
    /// <returns><see langword="false" /> when nothing matches the text, so it goes back into the text box.</returns>
    [AddedVersion("4.2.0")]
    [Description("Takes the chosen suggestion for the typed text: adds its filter, or asks for the value it still needs. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public async Task<bool> bbAdvancedFilterCommit(string text, int index)
    {
        var isTaken = false;

        await RunFromScriptAsync(() =>
        {
            // The user chose from the list on the page, also when choices or fields have arrived since. Without a list for this text, such
            // as after a quick Enter, it is worked out now.
            var matches = panel == Panel.Suggestions && suggestionText == text.Trim() ? suggestions : GetSuggestions(text);

            if (matches.Count == 0)
            {
                ShowSuggestions(text, true);
                return Task.CompletedTask;
            }

            isTaken = true;
            return TakeSuggestionAsync(matches[index >= 0 && index < matches.Count ? index : 0]);
        });

        return isTaken;
    }

    /// <summary>
    /// Confirms the open panel, for Enter in one of its boxes: adds or changes the filter, or applies the builder's changes.
    /// Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Confirms the open panel, for Enter in one of its boxes: adds or changes the filter, or applies the builder's changes. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterConfirm() =>
        RunFromScriptAsync(() =>
            panel == Panel.Builder && builder is { } root
                ? IsBuilderChanged(root) ? ApplyBuilderAsync(root) : Task.CompletedTask
                : ConfirmDraftAsync());

    /// <summary>
    /// Handles Backspace in an empty text box: highlights the last token, or removes it when it is already highlighted. Called by the component's script.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Handles Backspace in an empty text box: highlights the last token, or removes it when it is already highlighted. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterSelectOrRemoveLastToken() =>
        RunFromScriptAsync(async () =>
        {
            if (filter.Rules.Count == 0)
                return;

            var index = filter.Rules.Count - 1;

            if (isLastTokenSelected)
            {
                await RemoveTokenAsync(index, filter.Rules[index]);
                return;
            }

            ClosePanel();
            isLastTokenSelected = true;
            Announce(FormatText(nameof(TokenSelectedTextFormat), TokenSelectedTextFormat, t => t.AdvancedFilterTokenSelectedTextFormat, GetToken(filter.Rules[index]).Text));
        });

    /// <summary>
    /// Shows the suggestions for the typed text, or the fields when the text box is empty. Called by the component's script.
    /// </summary>
    /// <param name="text">The text in the text box.</param>
    [AddedVersion("4.2.0")]
    [Description("Shows the suggestions for the typed text, or the fields when the text box is empty. Called by the component's script.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public Task bbAdvancedFilterSuggest(string text) =>
        RunFromScriptAsync(() =>
        {
            ShowSuggestions(text);
            return Task.CompletedTask;
        });

    #endregion

    #region Internal Methods

    /// <summary>
    /// Registers a field in declaration order.
    /// </summary>
    internal void AddField(AdvancedFilterField<TItem> field)
    {
        fields.Add(field);
        FieldChanged();
    }

    /// <summary>
    /// Builds the bar again after a field received new parameters, unless the filter's own render is in progress and will pick them up.
    /// </summary>
    internal void FieldChanged()
    {
        if (isBarRenderPending)
            return;

        if (barDefer is null)
            StateHasChanged();
        else
            barDefer.Render();
    }

    /// <summary>
    /// Removes a disposed field.
    /// </summary>
    internal void RemoveField(AdvancedFilterField<TItem> field)
    {
        if (!fields.Remove(field))
            return;

        // An open panel or unapplied change may be about the field that is gone.
        ClosePanel();
        DropBuilder();
        FieldChanged();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Adds a condition. A plain pick on a choice field joins the token the field already has, so two values never cancel each other out.
    /// </summary>
    private async Task AddConditionAsync(AdvancedFilterField<TItem> field, AdvancedFilterCondition condition)
    {
        var rules = filter.Rules.ToList();
        var added = Merge(rules, field, condition);

        Announce(FormatText(nameof(FilterAddedTextFormat), FilterAddedTextFormat, t => t.AdvancedFilterFilterAddedTextFormat, GetToken(added).Text));
        await SetFilterAsync(filter.Match, rules);
    }

    private void AddDraftCondition(GroupDraft group)
    {
        AddUndoStep();

        if (CreateDraftCondition() is not { } condition)
            return;

        group.Rules.Add(condition);
        RequestFocus($"{GetElementId(condition)}-field");
    }

    /// <summary>
    /// Adds a group with one condition. It starts with the other way to join, because the same way would need no group.
    /// </summary>
    private void AddDraftGroup(GroupDraft group)
    {
        AddUndoStep();

        if (CreateDraftCondition() is not { } condition)
            return;

        var child = new GroupDraft { Key = nextRuleKey++, Match = group.Match == AdvancedFilterMatch.All ? AdvancedFilterMatch.Any : AdvancedFilterMatch.All };

        child.Rules.Add(condition);
        group.Rules.Add(child);
        RequestFocus($"{GetElementId(condition)}-field");
    }

    /// <summary>
    /// Remembers the state before typing in a value box, once for all that is typed in it.
    /// </summary>
    private void AddTypingStep(FilterDraft draft, int position)
    {
        if (typingPlace == (draft.Key, position))
            return;

        AddUndoStep(draft);
        typingPlace = (draft.Key, position);
    }

    /// <summary>
    /// Remembers the builder's state before a change. Changes to a condition outside the builder have no undo.
    /// </summary>
    private void AddUndoStep(FilterDraft? draft = null)
    {
        typingPlace = null;

        if (builder is null || draft is { Key: 0 })
            return;

        undoSteps.Add((GroupDraft)Copy(builder, false));

        if (undoSteps.Count > MaxUndoSteps)
            undoSteps.RemoveAt(0);
    }

    /// <summary>
    /// Sets the live region text. Identical consecutive texts alternate a trailing no-break space so screen readers announce them again.
    /// </summary>
    private void Announce(string text)
    {
        announcementToggle = !announcementToggle;
        announcement = announcementToggle ? text : text + "\u00A0";
    }

    /// <summary>
    /// Applies the builder's filter, or shows what is missing and applies nothing.
    /// </summary>
    private async Task ApplyBuilderAsync(GroupDraft root)
    {
        FilterDraft? firstProblem = null;

        foreach (var condition in GetConditions(root))
        {
            condition.Error = GetProblemText(condition.Field, condition);

            if (condition.Error is not null)
                firstProblem ??= condition;
        }

        if (firstProblem is not null)
        {
            var part = firstProblem.Field is null ? "field" : firstProblem.UnknownOperator is not null ? "operator" : "value-0";
            RequestFocus($"{GetElementId(firstProblem)}-{part}");
            return;
        }

        var result = ToGroup(root, false);
        ClosePanel();
        RequestFocus(AddButtonId);

        if (result.Rules.Count == 0)
            Announce(GetText(nameof(FiltersClearedText), FiltersClearedText, t => t.AdvancedFilterFiltersClearedText));

        await SetFilterAsync(result.Match, result.Rules);
    }

    private void BackToFields()
    {
        var field = menuField;
        ClosePanel();
        panel = Panel.Fields;
        RequestFocus(field is null ? BuilderEntryId : GetFieldItemId(field));
    }

    /// <summary>
    /// Closes the panel without changing the filter and gives focus back to where the panel was opened from.
    /// </summary>
    private void CancelPanel()
    {
        if (panel == Panel.Editor)
            RequestFocus(GetTokenId(draft!.Index));
        else if (panel == Panel.Builder && builderToken >= 0)
            RequestFocus(GetTokenId(builderToken));
        else if (IsMenuOpen)
            RequestFocus(AddButtonId);

        ClosePanel();
    }

    private static string Capitalize(string text) => text.Length == 0 ? text : char.ToUpper(text[0], CultureInfo.CurrentCulture) + text[1..];

    private void ChangeDraftChoice(FilterDraft draft, string value, bool isChosen)
    {
        AddUndoStep(draft);
        draft.Values.RemoveAll(other => other == value);

        if (isChosen)
            draft.Values.Add(value);

        draft.Error = null;
        draft.IsEdited = true;
        Sort(draft.Field!, draft.Values);
    }

    /// <summary>
    /// Changes the field, and keeps the operator and the values that still fit.
    /// </summary>
    private void ChangeDraftField(FilterDraft draft, string? propertyName)
    {
        if (FindField(propertyName ?? string.Empty) is not { } field)
            return;

        AddUndoStep(draft);
        var choices = GetChoicesOrNull(field);

        if ((draft.Field is { } previous && choices is null != GetChoicesOrNull(previous) is null)
            || draft.Values.Any(value => !AdvancedFilterValueUtility.TryParse(field.ValueType, value, out _) || (choices is not null && choices.All(choice => choice.Value != value))))
            draft.Values.Clear();

        draft.Field = field;
        draft.IsEdited = true;
        draft.TypedLines = null;
        draft.LoadedOperator = null;
        draft.UnknownOperator = null;
        draft.Error = null;

        if (!field.OfferedOperators.Contains(draft.Operator))
            draft.Operator = field.OfferedOperators[0];
    }

    /// <summary>
    /// Takes over a list of typed values, one on each line.
    /// </summary>
    private void ChangeDraftLines(FilterDraft draft, string? text)
    {
        AddTypingStep(draft, 0);
        draft.TypedLines = text ?? string.Empty;
        draft.Values.Clear();
        draft.Values.AddRange(draft.TypedLines.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => ReadTypedLine(draft.Field!, line)));
        draft.Error = null;
        draft.IsEdited = true;
    }

    /// <summary>
    /// Changes the operator and keeps the values: a single value becomes the first of a range or list, and the other way around.
    /// </summary>
    private void ChangeDraftOperator(FilterDraft draft, string? name)
    {
        if (!Enum.TryParse<FilterOperator>(name, out var value))
            return;

        AddUndoStep(draft);

        // An empty text in a list or a dropdown list is a value; a box left empty is none.
        var keepsBlanks = draft.Field is { } field && GetChoicesOrNull(field) is not null
            ? draft.Operator != FilterOperator.Between
            : AdvancedFilterValueUtility.TakesList(draft.Operator) && AdvancedFilterValueUtility.TakesList(value);

        if (!keepsBlanks)
            draft.Values.RemoveAll(string.IsNullOrWhiteSpace);

        draft.Operator = value;
        draft.UnknownOperator = null;
        draft.Error = null;
        draft.IsEdited = true;
        draft.TypedLines = null;
    }

    private void ChangeMatch(GroupDraft group, AdvancedFilterMatch match)
    {
        AddUndoStep();
        group.Match = match;
    }

    private void CheckFields()
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var field in fields)
        {
            if (!names.Add(field.PropertyName))
                throw new InvalidOperationException($"The advanced filter declares the field '{field.PropertyName}' more than once.");
        }
    }

    private async Task ClearAsync()
    {
        ClosePanel();
        RequestFocus(AddButtonId);
        Announce(GetText(nameof(FiltersClearedText), FiltersClearedText, t => t.AdvancedFilterFiltersClearedText));
        await SetFilterAsync(AdvancedFilterMatch.All, Array.Empty<AdvancedFilterRule>());
    }

    private void ClearBuilder(GroupDraft root)
    {
        AddUndoStep();
        root.Rules.Clear();
        RequestFocus($"{GetElementId(root)}-add");
    }

    private void ClosePanel()
    {
        panel = Panel.None;
        draft = null;
        menuField = null;
        fieldSearch = string.Empty;
        openFieldList = null;
        typingPlace = null;
        suggestions = Array.Empty<Suggestion>();
        suggestionText = string.Empty;
    }

    /// <summary>
    /// Adds the typed condition or applies the changed one, or shows what is missing.
    /// </summary>
    private async Task ConfirmDraftAsync()
    {
        if (draft is not { } current)
            return;

        var field = current.Field;

        // The search token has no field of its own; any field that allows searching checks its text.
        current.Error = GetProblemText(field ?? fields.Find(other => other.AllowSearch), current);

        if (current.Error is not null)
        {
            // Focus may already be in the box, and then a screen reader would not say what is wrong.
            Announce(current.Error);
            RequestFocus(current.UnknownOperator is null ? ValueId : OperatorId);
            return;
        }

        if (current is { Rule: not null, IsEdited: false })
        {
            CancelPanel();
            return;
        }

        var condition = ToCondition(current);

        if (current.Rule is null)
        {
            ClosePanel();
            RequestFocus(AddButtonId);
            await AddConditionAsync(field!, condition);
            return;
        }

        var rules = filter.Rules.ToList();
        var index = FindRule(current.Index, current.Rule);
        ClosePanel();

        if (index < 0)
            return;

        if (field is null)
        {
            rules[index] = CreateSearch(condition.Values[0]);
        }
        else
        {
            rules.RemoveAt(index);
            index = rules.IndexOf(Merge(rules, field, condition, index));
        }

        RequestFocus(GetTokenId(index));
        await SetFilterAsync(filter.Match, rules);
    }

    /// <summary>
    /// Copies a rule of the builder.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="isNew">Whether the copy is a rule of its own, with its own key, and not an earlier state of the same rule.</param>
    private RuleDraft Copy(RuleDraft rule, bool isNew)
    {
        var key = isNew ? nextRuleKey++ : rule.Key;

        if (rule is GroupDraft group)
        {
            var groupCopy = new GroupDraft { Key = key, Match = group.Match };
            groupCopy.Rules.AddRange(group.Rules.Select(child => Copy(child, isNew)));
            return groupCopy;
        }

        var condition = (FilterDraft)rule;
        var copy = new FilterDraft
        {
            Key = key,
            Rule = condition.Rule,
            Field = condition.Field,
            LoadedOperator = condition.LoadedOperator,
            Operator = condition.Operator,
            UnknownOperator = condition.UnknownOperator,
            Error = condition.Error,
            IsEdited = condition.IsEdited,
            TypedLines = condition.TypedLines
        };

        copy.Values.AddRange(condition.Values);
        return copy;
    }

    /// <summary>
    /// Creates the condition for the values picked of a choice field, with an operator the field offers.
    /// </summary>
    private static AdvancedFilterCondition CreateChoiceCondition(AdvancedFilterField<TItem> field, List<string> values)
    {
        var offersList = field.OfferedOperators.Contains(FilterOperator.In);

        // A field that offers only Equals holds one value, so the last pick replaces the one before.
        if (values.Count > 1 && !offersList && field.OfferedOperators.Contains(FilterOperator.Equals))
            values = values.TakeLast(1).ToList();

        var isList = values.Count > 1 || (offersList && !field.OfferedOperators.Contains(FilterOperator.Equals));

        return new AdvancedFilterCondition(field.PropertyName, isList ? FilterOperator.In : FilterOperator.Equals, values);
    }

    /// <summary>
    /// Creates an unfinished condition on the first field of the list.
    /// </summary>
    private FilterDraft? CreateDraftCondition() =>
        fields.OrderBy(field => !string.IsNullOrWhiteSpace(field.Group)).FirstOrDefault() is { } field
            ? new FilterDraft { Key = nextRuleKey++, Field = field, Operator = field.OfferedOperators[0] }
            : null;

    private AdvancedFilterGroup CreateSearch(string text) =>
        new(AdvancedFilterMatch.Any, fields.Where(field => field.AllowSearch).Select(field => new AdvancedFilterCondition(field.PropertyName, FilterOperator.Contains, text)));

    private void DropBuilder()
    {
        builder = null;
        undoSteps.Clear();
    }

    private void DuplicateCondition(FilterDraft condition)
    {
        if (builder is null || FindParent(builder, condition) is not { } parent)
            return;

        AddUndoStep();
        var copy = Copy(condition, true);
        parent.Rules.Insert(parent.Rules.IndexOf(condition) + 1, copy);
        RequestFocus($"{GetElementId(copy)}-field");
    }

    private AdvancedFilterField<TItem>? FindField(string propertyName) => fields.Find(field => field.PropertyName == propertyName);

    /// <summary>
    /// Finds the fields whose name contains the text, or all of them for an empty text.
    /// </summary>
    private List<AdvancedFilterField<TItem>> FindFields(string? text)
    {
        var trimmed = text?.Trim() ?? string.Empty;

        return fields.Where(field => field.DisplayText.Contains(trimmed, StringComparison.CurrentCultureIgnoreCase)).ToList();
    }

    /// <summary>
    /// Finds the condition whose field list is open.
    /// </summary>
    private FilterDraft? FindOpenFieldDraft() =>
        openFieldList is not { } key ? null
        : panel == Panel.Editor ? draft
        : builder is null ? null
        : GetConditions(builder).FirstOrDefault(condition => condition.Key == key);

    private static GroupDraft? FindParent(GroupDraft group, RuleDraft rule) =>
        group.Rules.Contains(rule) ? group : group.Rules.OfType<GroupDraft>().Select(child => FindParent(child, rule)).FirstOrDefault(parent => parent is not null);

    /// <summary>
    /// Finds the place of a rule. On a slow connection the bar may have changed since the click, so the rule itself decides, not its place.
    /// </summary>
    private int FindRule(int index, AdvancedFilterRule rule)
    {
        if (index >= 0 && index < filter.Rules.Count && ReferenceEquals(filter.Rules[index], rule))
            return index;

        for (var i = 0; i < filter.Rules.Count; i++)
        {
            if (ReferenceEquals(filter.Rules[i], rule))
                return i;
        }

        return -1;
    }

    /// <summary>
    /// Splits a formatted text at the marks that stand for its parts and puts the parts in, so a translation can change their order.
    /// </summary>
    private static RenderFragment FormatContent(string text, params RenderFragment[] parts) =>
        builder =>
        {
            var segment = new StringBuilder();

            foreach (var character in text)
            {
                var part = character - FirstPartMark;

                if (part < 0 || part >= parts.Length)
                {
                    segment.Append(character);
                    continue;
                }

                builder.AddContent(0, segment.ToString());
                builder.AddContent(1, parts[part]);
                segment.Clear();
            }

            builder.AddContent(2, segment.ToString());
        };

    private string FormatGroup(AdvancedFilterGroup group, object rules) =>
        group.Match == AdvancedFilterMatch.None
            ? FormatText(nameof(NoneGroupTextFormat), NoneGroupTextFormat, t => t.AdvancedFilterNoneGroupTextFormat, rules)
            : FormatText(nameof(GroupTextFormat), GroupTextFormat, t => t.AdvancedFilterGroupTextFormat, rules);

    private IReadOnlyList<AdvancedFilterChoice> GetChoices(AdvancedFilterField<TItem> field) => GetChoicesOrNull(field) ?? Array.Empty<AdvancedFilterChoice>();

    /// <summary>
    /// Gets the values to pick from, or <see langword="null" /> when the user types the value.
    /// </summary>
    private IReadOnlyList<AdvancedFilterChoice>? GetChoicesOrNull(AdvancedFilterField<TItem> field) =>
        field.ChoiceList is null && field.ValueKind == AdvancedFilterValueKind.Boolean
            ? new[] { new AdvancedFilterChoice("true", GetValueText(field, "true")), new AdvancedFilterChoice("false", GetValueText(field, "false")) }
            : field.ChoiceList;

    /// <summary>
    /// Gets the values the menu marks as picked: those of the field's token, or of each condition with the menu's own operator.
    /// </summary>
    private HashSet<string> GetChosenValues(AdvancedFilterField<TItem> field) =>
        filter.Rules.OfType<AdvancedFilterCondition>()
              .Where(condition => condition.PropertyName == field.PropertyName
                                  && (IsPlain(menuOperator) ? IsPlain(condition.Operator) : condition.Operator == menuOperator && condition.Values.Count == 1))
              .Take(IsPlain(menuOperator) ? 1 : int.MaxValue)
              .SelectMany(condition => condition.Values)
              .ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// Draws a condition of a group as <see cref="GetConditionText" /> writes it, with its values shown the developer's own way.
    /// </summary>
    private RenderFragment GetConditionContent(AdvancedFilterCondition condition)
    {
        var field = FindField(condition.PropertyName);

        if (!condition.Values.Any(value => HasOwnDisplay(field, value)))
            return ToContent(GetConditionText(condition));

        return FormatContent(
            FormatText(nameof(ConditionTextFormat), ConditionTextFormat, t => t.AdvancedFilterConditionTextFormat, FirstPartMark, (char)(FirstPartMark + 1), (char)(FirstPartMark + 2)).Trim(),
            ToContent(field!.DisplayText),
            ToContent(GetInnerOperatorText(condition)),
            GetValuesContent(field, condition));
    }

    private static IEnumerable<FilterDraft> GetConditions(GroupDraft group) =>
        group.Rules.SelectMany(rule => rule is GroupDraft child ? GetConditions(child) : new[] { (FilterDraft)rule });

    private string GetConditionText(AdvancedFilterCondition condition)
    {
        var field = FindField(condition.PropertyName);

        return FormatText(nameof(ConditionTextFormat),
            ConditionTextFormat,
            t => t.AdvancedFilterConditionTextFormat,
            field?.DisplayText ?? condition.PropertyName,
            GetInnerOperatorText(condition),
            GetValuesText(field, condition)).Trim();
    }

    /// <summary>
    /// Gets the values of a condition as the filter stores them. Typed text loses the spaces around it; a choice stays exactly as the page
    /// lists it, also an empty one or one with spaces, because the rows hold the same text.
    /// </summary>
    private List<string> GetDraftValues(FilterDraft draft)
    {
        if (AdvancedFilterValueUtility.TakesNoValue(draft.Operator))
            return new List<string>();

        var isTyped = draft.Field is null || GetChoicesOrNull(draft.Field) is null;
        var values = draft.Values.Select(value => isTyped && !string.IsNullOrWhiteSpace(value) ? value.Trim() : value);

        if (AdvancedFilterValueUtility.TakesList(draft.Operator))
            return values.Distinct().ToList();

        return values.Take(draft.Operator == FilterOperator.Between ? 2 : 1).ToList();
    }

    /// <summary>
    /// Gets the start of the IDs of a rule's elements. A condition outside the builder uses the component's own ID.
    /// </summary>
    private string GetElementId(RuleDraft rule) => rule.Key == 0 ? Id! : $"{Id}-rule-{rule.Key}";

    private static string? GetEnglishOperatorText(FilterOperator @operator) => GetOperatorMember(@operator)?.Invoke(BlazorBootstrapTexts.Default);

    private string GetFieldItemId(AdvancedFilterField<TItem> field) => $"{Id}-field-{fields.IndexOf(field)}";

    /// <summary>
    /// Draws a group as <see cref="GetGroupText" /> writes it, with its values shown the developer's own way.
    /// </summary>
    private RenderFragment GetGroupContent(AdvancedFilterGroup group) =>
        FormatContent(
            FormatGroup(group, FirstPartMark),
            builder =>
            {
                for (var i = 0; i < group.Rules.Count; i++)
                {
                    if (i > 0)
                        builder.AddContent(0, GetGroupSeparator(group));

                    builder.AddContent(1, group.Rules[i] is AdvancedFilterGroup child ? GetGroupContent(child) : GetConditionContent((AdvancedFilterCondition)group.Rules[i]));
                }
            });

    private string? GetGroupProblemText(AdvancedFilterGroup group)
    {
        foreach (var rule in group.Rules)
        {
            var text = rule is AdvancedFilterGroup child ? GetGroupProblemText(child) : null;

            if (rule is AdvancedFilterCondition condition && FindField(condition.PropertyName) is var field && GetProblemText(field, condition) is { } problem)
                text = FormatText(nameof(TokenTextFormat), TokenTextFormat, t => t.AdvancedFilterTokenTextFormat, field?.DisplayText ?? condition.PropertyName, problem);

            if (text is not null)
                return text;
        }

        return null;
    }

    /// <summary>
    /// Gets the word between the conditions of a group, with its spaces.
    /// </summary>
    private string GetGroupSeparator(AdvancedFilterGroup group) =>
        group.Match == AdvancedFilterMatch.All
            ? $" {GetText(nameof(AndText), AndText, t => t.AdvancedFilterAndText)} "
            : $" {GetText(nameof(OrText), OrText, t => t.AdvancedFilterOrText)} ";

    private string GetGroupText(AdvancedFilterGroup group) =>
        FormatGroup(
            group,
            string.Join(GetGroupSeparator(group), group.Rules.Select(rule => rule is AdvancedFilterGroup child ? GetGroupText(child) : GetConditionText((AdvancedFilterCondition)rule))));

    /// <summary>
    /// Gets the operator's name as it reads inside a phrase, with a small first letter.
    /// </summary>
    private string GetInnerOperatorText(AdvancedFilterCondition condition)
    {
        var text = GetOperatorText(condition.Operator, condition.OperatorName);

        if (text.Length == 0)
            return text;

        // Turkish lowers an English "I" to a dotless "ı", so a text that is still the English default does not follow the culture.
        var isEnglish = text == GetEnglishOperatorText(condition.Operator);
        var first = isEnglish ? char.ToLowerInvariant(text[0]) : char.ToLower(text[0], CultureInfo.CurrentCulture);

        return first + text[1..];
    }

    private static string GetInputClassNames(FilterDraft draft, string cssClass) => draft.Error is null ? cssClass : cssClass + " is-invalid";

    private static string GetInputType(FilterDraft draft) =>
        draft.Field?.ValueKind switch
        {
            AdvancedFilterValueKind.Number => "number",
            AdvancedFilterValueKind.Date => "date",
            // A loaded value with a time keeps its time on a field that usually asks for days only.
            AdvancedFilterValueKind.DateTime => draft.Field.ShowTime || draft.Values.Any(value => value.Contains('T')) ? "datetime-local" : "date",
            _ => "text"
        };

    private static string GetInputValue(FilterDraft draft, int position)
    {
        var value = draft.GetValue(position);

        return GetInputType(draft) == "datetime-local" && AdvancedFilterValueUtility.IsWholeDay(value) ? value + "T00:00" : value;
    }

    /// <summary>
    /// Gets a list of values as the user would type it, one on each line.
    /// </summary>
    private string GetLinesText(FilterDraft draft)
    {
        var field = draft.Field!;

        return draft.TypedLines ?? string.Join("\n", draft.Values.Select(GetLine));

        string GetLine(string value)
        {
            var text = GetValueText(field, value);
            var read = ReadTypedLine(field, text);

            // A value that reads back as another one, such as a time on a field that shows days, is shown as it is stored.
            return AdvancedFilterValueUtility.TryParse(field.ValueType, value, out var stored)
                   && AdvancedFilterValueUtility.TryParse(field.ValueType, read, out var typed)
                   && stored.Equals(typed)
                   && AdvancedFilterValueUtility.IsWholeDay(value) == AdvancedFilterValueUtility.IsWholeDay(read)
                ? text
                : value;
        }
    }

    private string GetMatchText(AdvancedFilterMatch match) =>
        match switch
        {
            AdvancedFilterMatch.All => GetText(nameof(AllText), AllText, t => t.AdvancedFilterAllText),
            AdvancedFilterMatch.Any => GetText(nameof(AnyText), AnyText, t => t.AdvancedFilterAnyText),
            _ => GetText(nameof(NoneText), NoneText, t => t.AdvancedFilterNoneText)
        };

    private string GetMessageId(int index) => $"{Id}-message-{index}";

    private string GetMessageText(FilterToken token) =>
        token.Name is null
            ? token.Message!
            : FormatText(nameof(TokenTextFormat), TokenTextFormat, t => t.AdvancedFilterTokenTextFormat, token.Name, token.Message);

    private string GetName(FilterDraft draft) => draft.Field?.DisplayText ?? GetText(nameof(SearchTokenText), SearchTokenText, t => t.AdvancedFilterSearchTokenText);

    private static Func<BlazorBootstrapTexts, string?>? GetOperatorMember(FilterOperator @operator) =>
        @operator switch
        {
            FilterOperator.Equals => t => t.AdvancedFilterOperatorEqualsText,
            FilterOperator.NotEquals => t => t.AdvancedFilterOperatorNotEqualsText,
            FilterOperator.LessThan => t => t.AdvancedFilterOperatorLessThanText,
            FilterOperator.LessThanOrEquals => t => t.AdvancedFilterOperatorLessThanOrEqualsText,
            FilterOperator.GreaterThan => t => t.AdvancedFilterOperatorGreaterThanText,
            FilterOperator.GreaterThanOrEquals => t => t.AdvancedFilterOperatorGreaterThanOrEqualsText,
            FilterOperator.Contains => t => t.AdvancedFilterOperatorContainsText,
            FilterOperator.StartsWith => t => t.AdvancedFilterOperatorStartsWithText,
            FilterOperator.EndsWith => t => t.AdvancedFilterOperatorEndsWithText,
            FilterOperator.DoesNotContain => t => t.AdvancedFilterOperatorDoesNotContainText,
            FilterOperator.IsNull or FilterOperator.IsEmpty => t => t.AdvancedFilterOperatorIsEmptyText,
            FilterOperator.IsNotNull or FilterOperator.IsNotEmpty => t => t.AdvancedFilterOperatorIsNotEmptyText,
            FilterOperator.Between => t => t.AdvancedFilterOperatorBetweenText,
            FilterOperator.In => t => t.AdvancedFilterOperatorInText,
            FilterOperator.NotIn => t => t.AdvancedFilterOperatorNotInText,
            _ => null
        };

    /// <summary>
    /// Gets the operator's name, or <paramref name="storedName" /> for one that is not known.
    /// </summary>
    private string GetOperatorText(FilterOperator @operator, string? storedName = null)
    {
        var (name, value) = @operator switch
        {
            FilterOperator.Equals => (nameof(OperatorEqualsText), OperatorEqualsText),
            FilterOperator.NotEquals => (nameof(OperatorNotEqualsText), OperatorNotEqualsText),
            FilterOperator.LessThan => (nameof(OperatorLessThanText), OperatorLessThanText),
            FilterOperator.LessThanOrEquals => (nameof(OperatorLessThanOrEqualsText), OperatorLessThanOrEqualsText),
            FilterOperator.GreaterThan => (nameof(OperatorGreaterThanText), OperatorGreaterThanText),
            FilterOperator.GreaterThanOrEquals => (nameof(OperatorGreaterThanOrEqualsText), OperatorGreaterThanOrEqualsText),
            FilterOperator.Contains => (nameof(OperatorContainsText), OperatorContainsText),
            FilterOperator.StartsWith => (nameof(OperatorStartsWithText), OperatorStartsWithText),
            FilterOperator.EndsWith => (nameof(OperatorEndsWithText), OperatorEndsWithText),
            FilterOperator.DoesNotContain => (nameof(OperatorDoesNotContainText), OperatorDoesNotContainText),
            FilterOperator.IsNull or FilterOperator.IsEmpty => (nameof(OperatorIsEmptyText), OperatorIsEmptyText),
            FilterOperator.IsNotNull or FilterOperator.IsNotEmpty => (nameof(OperatorIsNotEmptyText), OperatorIsNotEmptyText),
            FilterOperator.Between => (nameof(OperatorBetweenText), OperatorBetweenText),
            FilterOperator.In => (nameof(OperatorInText), OperatorInText),
            FilterOperator.NotIn => (nameof(OperatorNotInText), OperatorNotInText),
            _ => (string.Empty, string.Empty)
        };

        return GetOperatorMember(@operator) is { } member ? GetText(name, value, member) : storedName ?? @operator.ToString();
    }

    /// <summary>
    /// Gets the operator of a picked choice, or <see langword="null" /> when the field does not offer one.
    /// </summary>
    private static FilterOperator? GetPlainOperator(AdvancedFilterField<TItem> field) =>
        field.OfferedOperators.Contains(FilterOperator.Equals) ? FilterOperator.Equals
        : field.OfferedOperators.Contains(FilterOperator.In) ? FilterOperator.In
        : null;

    /// <summary>
    /// Gets the message for a condition that cannot be applied, or <see langword="null" /> when it can.
    /// </summary>
    private string? GetProblemText(AdvancedFilterField<TItem>? field, AdvancedFilterCondition condition)
    {
        if (field is null)
            return FormatText(nameof(UnknownFieldTextFormat), UnknownFieldTextFormat, t => t.AdvancedFilterUnknownFieldTextFormat, condition.PropertyName);

        return AdvancedFilterValueUtility.GetProblem(field.ValueType, condition.Operator, condition.Values, out var invalidValue) switch
        {
            AdvancedFilterProblem.InvalidOperator => FormatText(nameof(InvalidOperatorTextFormat), InvalidOperatorTextFormat, t => t.AdvancedFilterInvalidOperatorTextFormat, GetOperatorText(condition.Operator, condition.OperatorName)),
            AdvancedFilterProblem.InvalidValue => FormatText(nameof(InvalidValueTextFormat), InvalidValueTextFormat, t => t.AdvancedFilterInvalidValueTextFormat, invalidValue),
            AdvancedFilterProblem.ValueRequired => GetText(nameof(ValueRequiredText), ValueRequiredText, t => t.AdvancedFilterValueRequiredText),
            AdvancedFilterProblem.ChoiceRequired => GetText(nameof(ChoiceRequiredText), ChoiceRequiredText, t => t.AdvancedFilterChoiceRequiredText),
            AdvancedFilterProblem.RangeRequired => GetText(nameof(RangeRequiredText), RangeRequiredText, t => t.AdvancedFilterRangeRequiredText),
            AdvancedFilterProblem.RangeOrder => GetText(nameof(RangeOrderText), RangeOrderText, t => t.AdvancedFilterRangeOrderText),
            _ => null
        };
    }

    /// <summary>
    /// Gets the message for a condition the user works on. An empty text can be a value of a loaded filter or a choice, but a box left
    /// empty is a missing value.
    /// </summary>
    private string? GetProblemText(AdvancedFilterField<TItem>? field, FilterDraft draft)
    {
        var condition = ToCondition(draft);

        if (GetProblemText(field, condition) is { } problem)
            return problem;

        // Without a list or a dropdown list to show it, an empty text cannot be told from a missing one.
        return !draft.IsAsLoaded && !AdvancedFilterValueUtility.TakesList(draft.Operator) && draft.Operator != FilterOperator.Between
               && (field is null || GetChoicesOrNull(field) is null) && condition.Values.Count == 1 && string.IsNullOrWhiteSpace(condition.Values[0])
            ? GetText(nameof(ValueRequiredText), ValueRequiredText, t => t.AdvancedFilterValueRequiredText)
            : null;
    }

    /// <summary>
    /// Gets the text a group searches for, or <see langword="null" /> when it is not a search: one Contains condition with the same text
    /// for each field that allows searching.
    /// </summary>
    private string? GetSearchText(AdvancedFilterGroup group)
    {
        if (group.Match != AdvancedFilterMatch.Any || group.Rules.Count == 0 || group.Rules.Count != fields.Count(field => field.AllowSearch))
            return null;

        string? text = null;
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var rule in group.Rules)
        {
            if (rule is not AdvancedFilterCondition { Operator: FilterOperator.Contains, Values.Count: 1 } condition
                || string.IsNullOrWhiteSpace(condition.Values[0])
                || (text ??= condition.Values[0]) != condition.Values[0]
                || !names.Add(condition.PropertyName)
                || FindField(condition.PropertyName) is not { AllowSearch: true })
                return null;
        }

        return text;
    }

    /// <summary>
    /// Works out what the typed text can mean: fields, choices, a field with an operator, and whole filters. Enter takes the first one.
    /// That is the search, unless the text is a whole name, value, number, or date, or goes on after a field's whole name.
    /// </summary>
    private List<Suggestion> GetSuggestions(string? typedText)
    {
        var text = typedText?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            // The fields of a heading stand together, because the script tells a suggestion by its place in the list on the page.
            return fields.GroupBy(GetHeading)
                         .OrderBy(group => group.Key is not null)
                         .SelectMany(group => group.Select(field => new Suggestion(ToOpenEnd(field.DisplayText), field, null, null, group.Key)))
                         .ToList();
        }

        const StringComparison comparison = StringComparison.CurrentCultureIgnoreCase;
        var result = new List<Suggestion>();

        foreach (var field in FindFields(text))
            result.Add(new Suggestion(ToOpenEnd(field.DisplayText), field, null, null));

        foreach (var field in fields)
        {
            foreach (var choice in GetChoices(field).Where(choice => choice.Text.StartsWith(text, comparison)))
                AddCondition(field, GetPlainOperator(field), false, choice.Value);
        }

        // When one name begins with another, the longer one is meant: "customer since 2026" is no customer that contains "since".
        foreach (var field in fields.OrderByDescending(field => TryReadAfter(text, field.DisplayText, out var after) ? text.Length - after.Length : 0))
        {
            var name = field.DisplayText;

            var isNamed = TryReadAfter(text, name, out var rest);

            if (!isNamed && !name.StartsWith(text, comparison))
                continue;

            var hasValue = false;

            // The same holds for operators: with "is" for equals, "is empty" is not the value "empty".
            var operators = field.OfferedOperators.Select(value => (Value: value, Words: GetInnerOperatorText(new AdvancedFilterCondition(field.PropertyName, value))))
                                                  .OrderByDescending(item => string.Equals(rest, item.Words, comparison) ? rest.Length : TryReadAfter(rest, item.Words, out var after) ? rest.Length - after.Length : 0);

            foreach (var (value, words) in operators)
            {
                if (words.StartsWith(rest, comparison))
                {
                    if (AdvancedFilterValueUtility.TakesNoValue(value))
                        AddCondition(field, value, isNamed);
                    else
                        result.Add(new Suggestion(ToOpenEnd($"{name} {words}"), field, value, null, IsWhole: isNamed));
                }
                else if (TryReadAfter(rest, words, out var typedValue))
                {
                    var isList = AdvancedFilterValueUtility.TakesList(value);
                    // Any text can be one value, so there a comma tells that several were typed.
                    var isSeveral = isList && field.ValueKind == AdvancedFilterValueKind.Text && GetChoicesOrNull(field) is null && typedValue.Contains(',');

                    if (!isSeveral && ReadTypedValue(field, typedValue) is { } typed && AddCondition(field, value, true, typed))
                    {
                        hasValue = true;
                    }
                    else if (isList || value == FilterOperator.Between)
                    {
                        // The values of a range or a list are entered in boxes of their own.
                        result.Add(new Suggestion(ToOpenEnd($"{name} {words}"), field, value, null, IsWhole: true));
                        hasValue = true;
                    }
                }
            }

            if (rest.Length > 0 && !hasValue && ReadTypedValue(field, rest) is { } direct)
                AddCondition(field, GetTypedOperator(field), true, direct);
        }

        // A field named in the text says enough; otherwise the text can be the value of any number, date, or text field.
        var namesField = fields.Any(field => text.StartsWith(field.DisplayText + " ", comparison) && result.Any(suggestion => suggestion.Field == field && suggestion.Condition?.Values.Count > 0));
        var typedFields = namesField ? Enumerable.Empty<AdvancedFilterField<TItem>>() : fields.Where(field => GetChoicesOrNull(field) is null);

        foreach (var field in typedFields.Where(field => field.ValueKind != AdvancedFilterValueKind.Text))
        {
            if (ReadTypedValue(field, text) is { } typed)
                AddCondition(field, GetTypedOperator(field), true, typed);
        }

        // A field or choice typed in full comes first. With a search, one that only contains the text comes last.
        var canSearch = fields.Any(field => field.AllowSearch);
        result = result.OrderBy(suggestion => IsTypedInFull(suggestion) ? 0 : suggestion.IsWhole || !canSearch ? 1 : 2).ToList();

        var searchPlace = result.Count > 0 && (result[0].IsWhole || IsTypedInFull(result[0])) ? 1 : 0;

        foreach (var field in typedFields.Where(field => field.ValueKind == AdvancedFilterValueKind.Text))
            AddCondition(field, GetTypedOperator(field), false, text);

        if (canSearch)
            result.Insert(searchPlace, new Suggestion(FormatText(nameof(SearchSuggestionTextFormat), SearchSuggestionTextFormat, t => t.AdvancedFilterSearchSuggestionTextFormat, text), null, null, null, null, text));

        // Fields under different headings can have the same name; then the heading tells them apart.
        return result.GroupBy(suggestion => suggestion.Text)
                     .SelectMany(same => same.DistinctBy(suggestion => GetHeading(suggestion.Field)).ToList() is { Count: > 1 } several
                         ? several.Select(suggestion => suggestion with { Detail = GetHeading(suggestion.Field) })
                         : same.Take(1))
                     .Take(MaxSuggestions)
                     .ToList();

        static string? GetHeading(AdvancedFilterField<TItem>? field) => string.IsNullOrWhiteSpace(field?.Group) ? null : field.Group;

        bool IsTypedInFull(Suggestion suggestion)
        {
            var meaning = suggestion.Condition is { Values.Count: 1 } condition ? GetValueText(suggestion.Field, condition.Values[0])
                : suggestion.Operator is null ? suggestion.Field!.DisplayText
                : null;

            return string.Equals(meaning?.Trim(), text, comparison);
        }

        // An operator that needs a value is followed by one; the ellipsis says that something is still to come.
        static string ToOpenEnd(string words) => words + "…";

        bool AddCondition(AdvancedFilterField<TItem> field, FilterOperator? value, bool isWhole, params string[] values)
        {
            if (value is not { } known)
                return false;

            var condition = new AdvancedFilterCondition(field.PropertyName, known, values);

            if (GetProblemText(field, condition) is not null)
                return false;

            result.Add(new Suggestion(GetConditionText(condition), field, known, condition, IsWhole: isWhole));
            return true;
        }
    }

    private FilterToken GetToken(AdvancedFilterRule rule)
    {
        if (rule is AdvancedFilterGroup group)
        {
            if (GetSearchText(group) is { } search)
            {
                var name = GetText(nameof(SearchTokenText), SearchTokenText, t => t.AdvancedFilterSearchTokenText);
                return new FilterToken(rule, name, FormatToken(name, search), FormatTokenContent(name, ToContent(search)), null, true);
            }

            return new FilterToken(rule, null, GetGroupText(group), GetGroupContent(group), GetGroupProblemText(group), true);
        }

        var condition = (AdvancedFilterCondition)rule;
        var field = FindField(condition.PropertyName);
        var fieldText = field?.DisplayText ?? condition.PropertyName;

        // The operator is shown only when it is not the obvious one.
        var hidesOperator = condition.Operator is FilterOperator.Equals or FilterOperator.In;
        var operatorText = hidesOperator ? string.Empty : GetInnerOperatorText(condition);
        var valuesText = GetValuesText(field, condition);
        var valuesContent = GetValuesContent(field, condition);

        var text = hidesOperator
            ? valuesText
            : condition.Values.Count == 0 ? operatorText : FormatText(nameof(TokenValueTextFormat), TokenValueTextFormat, t => t.AdvancedFilterTokenValueTextFormat, operatorText, valuesText);

        var content = hidesOperator
            ? valuesContent
            : condition.Values.Count == 0
                ? ToContent(operatorText)
                : FormatContent(
                    FormatText(nameof(TokenValueTextFormat), TokenValueTextFormat, t => t.AdvancedFilterTokenValueTextFormat, FirstPartMark, (char)(FirstPartMark + 1)),
                    ToContent(operatorText),
                    valuesContent);

        return new FilterToken(rule, fieldText, FormatToken(fieldText, text), FormatTokenContent(fieldText, content), GetProblemText(field, condition), field is not null);

        string FormatToken(string name, string value) => FormatText(nameof(TokenTextFormat), TokenTextFormat, t => t.AdvancedFilterTokenTextFormat, name, value);

        RenderFragment FormatTokenContent(string name, RenderFragment value) =>
            FormatContent(
                FormatText(nameof(TokenTextFormat), TokenTextFormat, t => t.AdvancedFilterTokenTextFormat, FirstPartMark, (char)(FirstPartMark + 1)),
                builder =>
                {
                    builder.OpenElement(0, "strong");
                    builder.AddContent(1, name);
                    builder.CloseElement();
                },
                value);
    }

    private static string GetTokenClassNames(FilterToken token, bool isSelected) =>
        BuildClassNames(
            ("bb-advanced-filter-token rounded-4 bg-secondary-subtle text-body", true),
            ("border border-danger", token.Message is not null),
            ("bb-advanced-filter-token-selected", isSelected));

    private string GetTokenId(int index) => $"{Id}-token-{index}";

    /// <summary>
    /// Gets the operator for a value typed without one: the field's first operator that takes a single value.
    /// </summary>
    private static FilterOperator? GetTypedOperator(AdvancedFilterField<TItem> field)
    {
        foreach (var value in field.OfferedOperators)
        {
            if (!AdvancedFilterValueUtility.TakesNoValue(value) && value != FilterOperator.Between)
                return value;
        }

        return null;
    }

    /// <summary>
    /// Draws the values of a condition as <see cref="GetValuesText" /> writes them, each shown the developer's own way where the field has one.
    /// </summary>
    private RenderFragment GetValuesContent(AdvancedFilterField<TItem>? field, AdvancedFilterCondition condition)
    {
        if (!condition.Values.Any(value => HasOwnDisplay(field, value)))
            return ToContent(GetValuesText(field, condition));

        var values = condition.Values.Select(value => RenderValue(field, new AdvancedFilterChoice(value, GetValueText(field, value)))).ToArray();

        if (condition.Operator == FilterOperator.Between && values.Length == 2)
            return FormatContent(FormatText(nameof(RangeTextFormat), RangeTextFormat, t => t.AdvancedFilterRangeTextFormat, FirstPartMark, (char)(FirstPartMark + 1)), values);

        return builder =>
        {
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                    builder.AddContent(0, ", ");

                builder.AddContent(1, values[i]);
            }
        };
    }

    private string GetValuesText(AdvancedFilterField<TItem>? field, AdvancedFilterCondition condition)
    {
        var texts = condition.Values.Select(value => GetValueText(field, value)).ToList();

        return condition.Operator == FilterOperator.Between && texts.Count == 2
            ? FormatText(nameof(RangeTextFormat), RangeTextFormat, t => t.AdvancedFilterRangeTextFormat, texts[0], texts[1])
            : string.Join(", ", texts);
    }

    /// <summary>
    /// Gets a stored value as the user reads it: the choice's text, or the number or date in the current culture.
    /// A value that does not fit its field is shown as it is stored.
    /// </summary>
    private string GetValueText(AdvancedFilterField<TItem>? field, string value)
    {
        if (field?.ChoiceList?.FirstOrDefault(choice => choice.Value == value) is { } known)
            return known.Text;

        // Without the quotation marks nothing would be seen of it.
        if (string.IsNullOrWhiteSpace(value))
            return $"\"{value}\"";

        if (field is null || !AdvancedFilterValueUtility.TryParse(field.ValueType, value, out var parsed))
            return value;

        return parsed switch
        {
            true => GetText(nameof(YesText), YesText, t => t.AdvancedFilterYesText),
            false => GetText(nameof(NoText), NoText, t => t.AdvancedFilterNoText),
            // .NET refuses to write a date the calendar of the user's language does not reach, such as 9999-12-31 in Arabic.
            DateTime date when !IsInCalendar(date) => value,
            DateOnly date when !IsInCalendar(date.ToDateTime(TimeOnly.MinValue)) => value,
            DateTime day when AdvancedFilterValueUtility.IsWholeDay(value) => day.ToString("d", CultureInfo.CurrentCulture),
            DateTime time => time.ToString(time.Second == 0 ? "g" : "G", CultureInfo.CurrentCulture),
            DateOnly date => date.ToString("d", CultureInfo.CurrentCulture),
            IFormattable number when field.ValueKind == AdvancedFilterValueKind.Number => number.ToString(null, CultureInfo.CurrentCulture),
            _ => value
        };
    }

    /// <summary>
    /// Gets whether a value is shown the developer's own way. A value that does not fit the field is shown as text, because a filter can
    /// come from a saved record and the developer's display may fail on a value it does not expect.
    /// </summary>
    private bool HasOwnDisplay(AdvancedFilterField<TItem>? field, string value) =>
        field?.ValueTemplate is not null
        && AdvancedFilterValueUtility.TryParse(field.ValueType, value, out var parsed)
        && parsed switch { DateTime date => IsInCalendar(date), DateOnly date => IsInCalendar(date.ToDateTime(TimeOnly.MinValue)), _ => true }
        && (GetChoicesOrNull(field) is null ? !string.IsNullOrWhiteSpace(value) && !IsDecimalWithExponent(field, value) : IsChoice(field, value));

    /// <summary>
    /// Gets whether the builder's filter differs from the applied one.
    /// </summary>
    private bool IsBuilderChanged(GroupDraft root) =>
        System.Text.Json.JsonSerializer.Serialize(ToGroup(root, true)) != System.Text.Json.JsonSerializer.Serialize(filter);

    /// <summary>
    /// Gets whether the page lists the value as a choice of the field.
    /// </summary>
    private bool IsChoice(AdvancedFilterField<TItem>? field, string value) =>
        field is not null && GetChoices(field).Any(choice => choice.Value == value);

    /// <summary>
    /// Gets whether a decimal number is written with an exponent, such as 1E5, which <c>decimal.Parse</c> refuses by default.
    /// </summary>
    private static bool IsDecimalWithExponent(AdvancedFilterField<TItem> field, string value) =>
        (Nullable.GetUnderlyingType(field.ValueType) ?? field.ValueType) == typeof(decimal) && value.Contains('E', StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets whether the calendar of the user's language reaches the date.
    /// </summary>
    private static bool IsInCalendar(DateTime date)
    {
        var calendar = CultureInfo.CurrentCulture.DateTimeFormat.Calendar;

        return date >= calendar.MinSupportedDateTime && date <= calendar.MaxSupportedDateTime;
    }

    /// <summary>
    /// Gets whether the operator is the obvious one of a picked value, which a token does not show.
    /// </summary>
    private static bool IsPlain(FilterOperator @operator) => @operator is FilterOperator.Equals or FilterOperator.In;

    /// <summary>
    /// Puts a condition into the rules and returns the rule that now holds it. A plain condition of a choice field joins the field's
    /// token, when it has one.
    /// </summary>
    private AdvancedFilterCondition Merge(List<AdvancedFilterRule> rules, AdvancedFilterField<TItem> field, AdvancedFilterCondition condition, int? index = null)
    {
        var twin = IsPlain(condition.Operator) && GetChoicesOrNull(field) is not null
            ? rules.FindIndex(rule => rule is AdvancedFilterCondition other && other.PropertyName == field.PropertyName && IsPlain(other.Operator))
            : -1;

        if (twin < 0)
        {
            rules.Insert(index ?? rules.Count, condition);
            return condition;
        }

        // Yes and No together would match every row, so the last one counts.
        var values = field.ValueKind == AdvancedFilterValueKind.Boolean && field.ChoiceList is null
            ? condition.Values.ToList()
            : ((AdvancedFilterCondition)rules[twin]).Values.Union(condition.Values).ToList();

        var merged = CreateChoiceCondition(field, values);

        if (merged.Values.Count > 1)
        {
            values = merged.Values.ToList();
            Sort(field, values);
            merged = CreateChoiceCondition(field, values);
        }

        rules[twin] = merged;
        return merged;
    }

    /// <summary>
    /// Opens the builder with the unapplied changes, or with the applied filter when there are none.
    /// </summary>
    /// <param name="token">The place of the group's token that was clicked, or -1 for the menu.</param>
    private void OpenBuilder(int token = -1)
    {
        ClosePanel();
        builder ??= ToDraft(filter);
        builderToken = token;
        panel = Panel.Builder;

        // A group's token leads to the group itself.
        RequestFocus(token >= 0 && token < builder.Rules.Count && builder.Rules[token] is GroupDraft group
            ? $"{GetElementId(group)}-match-{(int)group.Match}"
            : BuilderBackId);
    }

    /// <summary>
    /// Opens the editor of a token.
    /// </summary>
    private void OpenEditor(int index, AdvancedFilterRule rule)
    {
        index = FindRule(index, rule);
        ClosePanel();

        if (index < 0)
            return;

        if (rule is AdvancedFilterGroup group)
        {
            if (GetSearchText(group) is not { } text)
            {
                OpenBuilder(index);
                return;
            }

            draft = new FilterDraft { Index = index, Rule = rule, Operator = FilterOperator.Contains, Values = { text } };
        }
        else
        {
            var condition = (AdvancedFilterCondition)rule;

            if (FindField(condition.PropertyName) is not { } field)
                return;

            draft = ToDraft(condition, field, index, 0);
        }

        panel = Panel.Editor;
        RequestFocus(draft.UnknownOperator is not null || AdvancedFilterValueUtility.TakesNoValue(draft.Operator) ? OperatorId : ValueId);
    }

    /// <summary>
    /// Shows the values of a field in the menu: its choices, or an operator and a value to type.
    /// </summary>
    private void OpenValueStep(AdvancedFilterField<TItem> field) => OpenValueStep(field, field.OfferedOperators[0]);

    /// <inheritdoc cref="OpenValueStep(AdvancedFilterField{TItem})" />
    private void OpenValueStep(AdvancedFilterField<TItem> field, FilterOperator @operator)
    {
        ClosePanel();
        panel = Panel.Value;
        menuField = field;
        menuOperator = @operator;

        // Picking a choice adds it at once, which suits only an operator that takes a value.
        if (GetChoices(field).Count > 0 && !AdvancedFilterValueUtility.TakesNoValue(@operator) && @operator is FilterOperator.Equals or FilterOperator.NotEquals or FilterOperator.In or FilterOperator.NotIn)
        {
            RequestFocus($"{Id}-choice-0");
            return;
        }

        draft = new FilterDraft { Index = -1, Field = field, Operator = @operator };
        RequestFocus(AdvancedFilterValueUtility.TakesNoValue(@operator) ? OperatorId : ValueId);
    }

    /// <summary>
    /// Takes over the choice picked from a dropdown list, or <see langword="null" /> for its first entry, which is none.
    /// </summary>
    private void PickDraftValue(FilterDraft draft, string? value)
    {
        AddUndoStep(draft);
        draft.SetValue(0, value);

        if (value is null)
            draft.Values.Clear();
    }

    private void PickField(FilterDraft draft, AdvancedFilterField<TItem> field)
    {
        ToggleFieldList(draft);

        if (field != draft.Field)
            ChangeDraftField(draft, field.PropertyName);
    }

    /// <summary>
    /// Reads one line of a list of typed values. A line that cannot be read stays as it is, so the error can name it. An empty text is
    /// written with quotation marks, as a token shows it, because an empty line is no value.
    /// </summary>
    private string ReadTypedLine(AdvancedFilterField<TItem> field, string line)
    {
        line = line.Trim();

        if (field.ValueKind == AdvancedFilterValueKind.Text && line.Length > 1 && line[0] == '"' && line[^1] == '"' && string.IsNullOrWhiteSpace(line[1..^1]))
            return line[1..^1];

        // "1.234" is another number in another culture, so the user's own way of writing counts first; a stored date has only one meaning.
        return field.ValueKind != AdvancedFilterValueKind.Number && AdvancedFilterValueUtility.TryParse(field.ValueType, line, out _)
            ? line
            : ReadTypedValue(field, line) ?? line;
    }

    /// <summary>
    /// Reads a value typed in the user's own way, such as a choice's text or a number or date in the current culture, as it is stored in
    /// the filter. Returns <see langword="null" /> when it does not fit the field.
    /// </summary>
    private string? ReadTypedValue(AdvancedFilterField<TItem> field, string text)
    {
        text = text.Trim();

        if (text.Length == 0)
            return null;

        if (GetChoicesOrNull(field) is { } choices)
        {
            return (choices.FirstOrDefault(choice => string.Equals(choice.Text, text, StringComparison.CurrentCultureIgnoreCase))
                    ?? choices.FirstOrDefault(choice => choice.Text.StartsWith(text, StringComparison.CurrentCultureIgnoreCase)))?.Value;
        }

        var isNumber = TryReadNumber(text, out var number);

        switch (field.ValueKind)
        {
            case AdvancedFilterValueKind.Number:
                return isNumber ? number.ToString(CultureInfo.InvariantCulture) : null;

            // A plain number, such as 1.5, can also be read as a date, but nobody means one.
            case AdvancedFilterValueKind.Date or AdvancedFilterValueKind.DateTime:
                if (isNumber || !DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.NoCurrentDateDefault, out var date) || date.Date == DateTime.MinValue)
                    return null;

                return date.ToString(field.ShowTime && date.TimeOfDay != TimeSpan.Zero ? "yyyy-MM-dd'T'HH:mm:ss" : "yyyy-MM-dd", CultureInfo.InvariantCulture);

            default:
                return text;
        }
    }

    /// <summary>
    /// Removes a condition or group and moves focus to the rule that takes its place, or to the group's add button.
    /// </summary>
    private void RemoveRule(RuleDraft rule)
    {
        if (builder is null || FindParent(builder, rule) is not { } parent)
            return;

        AddUndoStep();
        var index = parent.Rules.IndexOf(rule);
        parent.Rules.RemoveAt(index);

        RequestFocus(parent.Rules.Count == 0
            ? $"{GetElementId(parent)}-add"
            : $"{GetElementId(parent.Rules[Math.Min(index, parent.Rules.Count - 1)])}-remove");
    }

    private async Task RemoveTokenAsync(int index, AdvancedFilterRule rule)
    {
        var rules = filter.Rules.ToList();
        index = FindRule(index, rule);

        if (index < 0)
            return;

        ClosePanel();
        RequestFocus(InputId);
        Announce(FormatText(nameof(FilterRemovedTextFormat), FilterRemovedTextFormat, t => t.AdvancedFilterFilterRemovedTextFormat, GetToken(rule).Text));
        rules.RemoveAt(index);
        await SetFilterAsync(filter.Match, rules);
    }

    /// <summary>
    /// Asks the script to focus an element once the current changes are rendered.
    /// </summary>
    private void RequestFocus(string elementId) => focusRequest = $"{++focusRequestNumber}:{elementId}";

    /// <summary>
    /// Runs a script call and shows its result. It does not wait for the page, which may still load its data for the new filter, so the
    /// user can go on typing.
    /// </summary>
    private async Task RunFromScriptAsync(Func<Task> work)
    {
        if (isDisposed)
            return;

        await InvokeAsync(() =>
        {
            var task = RunAsync();
            FieldChanged();
            return task.IsCompleted ? task : Task.CompletedTask;
        });

        // Hands an exception to the app, as it would be for an event, also one that comes after the script call has ended.
        async Task RunAsync()
        {
            try
            {
                await work();
            }
            catch (Exception exception)
            {
                if (!isDisposed)
                    await DispatchExceptionAsync(exception);
            }
        }
    }

    /// <summary>
    /// Takes over a changed filter and tells the page. An empty filter always matches all: a "none of" that shows no token would turn
    /// the next pick around without a word.
    /// </summary>
    private async Task SetFilterAsync(AdvancedFilterMatch match, IReadOnlyCollection<AdvancedFilterRule> rules)
    {
        isLastTokenSelected = false;
        DropBuilder();
        filter = rules.Count == 0 ? new AdvancedFilterGroup() : new AdvancedFilterGroup(match, rules);
        await ValueChanged.InvokeAsync(filter);
    }

    /// <summary>
    /// Lists what the typed text can mean.
    /// </summary>
    /// <param name="text">The typed text.</param>
    /// <param name="isConfirmed">Whether the user pressed Enter, so that an answer is due even when it is the same as before.</param>
    private void ShowSuggestions(string? text, bool isConfirmed = false)
    {
        var wasEmpty = panel == Panel.Suggestions && suggestions.Count == 0;

        // The user works in the text box again, but a panel that opened meanwhile has taken the focus.
        if (panel is not (Panel.None or Panel.Suggestions))
            RequestFocus(InputId);

        ClosePanel();
        isLastTokenSelected = false;
        panel = Panel.Suggestions;
        suggestions = GetSuggestions(text);
        suggestionText = text?.Trim() ?? string.Empty;

        // Said once while the user types, not after every further letter.
        if (suggestions.Count == 0 && (isConfirmed || !wasEmpty))
            Announce(GetText(nameof(SuggestionListEmptyText), SuggestionListEmptyText, t => t.AdvancedFilterSuggestionListEmptyText));
    }

    /// <summary>
    /// Puts values in the order of the field's choices, so a token reads the same whatever was picked first.
    /// </summary>
    private void Sort(AdvancedFilterField<TItem> field, List<string> values)
    {
        var order = GetChoices(field).Select((choice, index) => (choice.Value, index)).GroupBy(choice => choice.Value).ToDictionary(group => group.Key, group => group.First().index);
        var sorted = values.OrderBy(value => order.TryGetValue(value, out var index) ? index : int.MaxValue).ToList();

        values.Clear();
        values.AddRange(sorted);
    }

    private async Task TakeSuggestionAsync(Suggestion suggestion)
    {
        ClosePanel();

        if (suggestion.SearchText is not null)
        {
            var search = CreateSearch(suggestion.SearchText);

            // The page has turned the search off since the list was shown.
            if (search.Rules.Count == 0)
                return;

            Announce(FormatText(nameof(FilterAddedTextFormat), FilterAddedTextFormat, t => t.AdvancedFilterFilterAddedTextFormat, GetToken(search).Text));
            await SetFilterAsync(filter.Match, filter.Rules.Append(search).ToList());
        }
        else if (suggestion.Condition is not null)
        {
            await AddConditionAsync(suggestion.Field!, suggestion.Condition);
        }
        else
        {
            OpenValueStep(suggestion.Field!, suggestion.Operator ?? suggestion.Field!.OfferedOperators[0]);
        }
    }

    /// <summary>
    /// Turns a condition the user works on into one of the filter. One the user has not changed stays exactly as it was loaded, so no part
    /// of it is lost without the user seeing it.
    /// </summary>
    private AdvancedFilterCondition ToCondition(FilterDraft draft)
    {
        if (draft.IsAsLoaded)
            return (AdvancedFilterCondition)draft.Rule!;

        return draft.UnknownOperator is null
            ? new AdvancedFilterCondition(draft.Field?.PropertyName ?? string.Empty, draft.Operator, GetDraftValues(draft))
            : new AdvancedFilterCondition(draft.Field!.PropertyName, FilterOperator.None, draft.UnknownOperator, draft.Values);
    }

    private static RenderFragment ToContent(string text) => builder => builder.AddContent(0, text);

    /// <summary>
    /// Copies the applied filter into the builder and marks what cannot be applied.
    /// </summary>
    private GroupDraft ToDraft(AdvancedFilterGroup group)
    {
        var result = new GroupDraft { Key = nextRuleKey++, Match = group.Match };

        foreach (var rule in group.Rules)
        {
            if (rule is AdvancedFilterGroup child)
            {
                result.Rules.Add(ToDraft(child));
                continue;
            }

            var condition = (AdvancedFilterCondition)rule;
            result.Rules.Add(ToDraft(condition, FindField(condition.PropertyName), 0, nextRuleKey++));
        }

        return result;
    }

    /// <summary>
    /// Copies a loaded condition for the user to work on and marks what cannot be applied.
    /// </summary>
    private FilterDraft ToDraft(AdvancedFilterCondition condition, AdvancedFilterField<TItem>? field, int index, int key)
    {
        var isSupported = field is null || AdvancedFilterValueUtility.IsSupported(field.ValueType, condition.Operator);

        var result = new FilterDraft
        {
            Index = index,
            Key = key,
            Rule = condition,
            Field = field,
            LoadedOperator = isSupported ? condition.Operator : null,
            Operator = condition.Operator,
            UnknownOperator = isSupported ? null : GetOperatorText(condition.Operator, condition.OperatorName),
            Error = GetProblemText(field, condition)
        };

        result.Values.AddRange(condition.Values);
        return result;
    }

    /// <summary>
    /// Adds a picked value, or removes it when it is already picked.
    /// </summary>
    private async Task ToggleChoiceAsync(AdvancedFilterField<TItem> field, AdvancedFilterChoice choice)
    {
        var isPlain = IsPlain(menuOperator);
        var isChosen = GetChosenValues(field).Contains(choice.Value);
        var condition = isPlain ? CreateChoiceCondition(field, new List<string> { choice.Value }) : new AdvancedFilterCondition(field.PropertyName, menuOperator, choice.Value);

        ClosePanel();
        RequestFocus(AddButtonId);

        if (!isChosen)
        {
            await AddConditionAsync(field, condition);
            return;
        }

        var rules = filter.Rules.ToList();
        var index = rules.FindIndex(rule => rule is AdvancedFilterCondition other
                                            && other.PropertyName == field.PropertyName
                                            && (isPlain ? IsPlain(other.Operator) : other.Operator == condition.Operator && other.Values.Count == 1)
                                            && other.Values.Contains(choice.Value));
        var left = ((AdvancedFilterCondition)rules[index]).Values.Where(value => value != choice.Value).ToList();

        if (left.Count > 0 && isPlain)
            rules[index] = CreateChoiceCondition(field, left);
        else
            rules.RemoveAt(index);

        Announce(FormatText(nameof(FilterRemovedTextFormat), FilterRemovedTextFormat, t => t.AdvancedFilterFilterRemovedTextFormat, GetToken(condition).Text));
        await SetFilterAsync(filter.Match, rules);
    }

    /// <summary>
    /// Opens or closes the field list of a condition and moves focus into or out of it.
    /// </summary>
    private void ToggleFieldList(FilterDraft draft)
    {
        fieldSearch = string.Empty;

        if (openFieldList == draft.Key)
        {
            openFieldList = null;
            RequestFocus($"{GetElementId(draft)}-field");
        }
        else
        {
            openFieldList = draft.Key;
            RequestFocus(FieldSearchId);
        }
    }

    private void ToggleMenu()
    {
        if (IsMenuOpen)
        {
            CancelPanel();
            return;
        }

        ClosePanel();
        panel = Panel.Fields;

        // The first field in the order the menu shows them: fields without a heading come first.
        if (fields.Count > MaxFieldsWithoutSearch)
            RequestFocus(FieldSearchId);
        else if (fields.OrderBy(field => !string.IsNullOrWhiteSpace(field.Group)).FirstOrDefault() is { } first)
            RequestFocus(GetFieldItemId(first));
    }

    private AdvancedFilterGroup ToGroup(GroupDraft group, bool keepEmptyGroups)
    {
        var rules = group.Rules.Select(rule => rule is GroupDraft child ? ToGroup(child, keepEmptyGroups) : (AdvancedFilterRule)ToCondition((FilterDraft)rule));

        return new AdvancedFilterGroup(group.Match, keepEmptyGroups ? rules : rules.Where(rule => rule is not AdvancedFilterGroup { Rules.Count: 0 }));
    }

    /// <summary>
    /// Reads what follows a name and a space at the start of the typed text. The length of the match counts, not that of the name: a
    /// comparison in the user's language skips characters nobody types, such as a soft hyphen.
    /// </summary>
    private static bool TryReadAfter(string text, string name, out string rest)
    {
        var isMatch = CultureInfo.CurrentCulture.CompareInfo.IsPrefix(text, name + " ", CompareOptions.IgnoreCase, out var length);

        rest = isMatch ? text[length..].TrimStart() : string.Empty;
        return isMatch;
    }

    /// <summary>
    /// Reads a number typed in the current culture, also one with thousands separators. A culture can write signs and separators that
    /// few keyboards have, such as a true minus sign, a curved apostrophe, or a narrow no-break space; the usual ones count as well.
    /// </summary>
    private static bool TryReadNumber(string text, out decimal number)
    {
        const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        var format = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();

        text = ToUsualSigns(text.Replace(format.NegativeSign, "-"));
        format.NegativeSign = "-";
        format.NumberNegativePattern = 1;
        format.NumberGroupSeparator = ToUsualSigns(format.NumberGroupSeparator);

        if (decimal.TryParse(text, styles, format, out number))
            return true;

        if (!decimal.TryParse(text, styles | NumberStyles.AllowThousands, format, out number))
            return false;

        // .NET ignores where the separators stand, so "1,5" would become 15. They must stand where the culture writes them.
        var place = text.LastIndexOf(format.NumberDecimalSeparator, StringComparison.Ordinal);
        var decimals = place < 0 ? 0 : text.Length - place - format.NumberDecimalSeparator.Length;

        return number.ToString($"N{decimals}", format) == text;

        static string ToUsualSigns(string value) =>
            string.Concat(value.Select(character => char.IsWhiteSpace(character) ? ' ' : character switch { '\u2212' => '-', '\u2019' => '\'', _ => character }));
    }

    private void TypeDraftValue(FilterDraft draft, int position, string? value)
    {
        AddTypingStep(draft, position);
        draft.SetValue(position, value);
    }

    private void Undo()
    {
        if (undoSteps.Count == 0)
            return;

        builder = undoSteps[^1];
        undoSteps.RemoveAt(undoSteps.Count - 1);
        openFieldList = null;
        typingPlace = null;
        RequestFocus(undoSteps.Count > 0 ? UndoButtonId : $"{GetElementId(builder)}-add");
    }

    #endregion

    #region Interface Implementations

    /// <summary>
    /// Runs an event handler and draws the bar again. The default would also render the fields, which an event in the bar never changes.
    /// </summary>
    async Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg)
    {
        var task = callback.InvokeAsync(arg);

        // Shows what the handler changed so far, such as a closed panel, while the page still works on the new filter.
        if (!task.IsCompleted)
            FieldChanged();

        try
        {
            await task;
        }
        finally
        {
            if (!isDisposed)
                FieldChanged();
        }
    }

    #endregion

    #endregion

    #region Properties, Indexers

    private string AddButtonId => $"{Id}-add";

    /// <summary>
    /// Gets or sets the text of the button that adds a condition in the builder; a plus sign is shown before it.
    /// <para>
    /// Default value is 'Add condition'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add condition")]
    [Description("Gets or sets the text of the button that adds a condition in the builder; a plus sign is shown before it.")]
    [Parameter]
    public string AddConditionButtonText { get; set; } = "Add condition";

    /// <summary>
    /// Gets or sets the text of the button that opens the menu of fields; a plus sign is shown before it.
    /// <para>
    /// Default value is 'Filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter")]
    [Description("Gets or sets the text of the button that opens the menu of fields; a plus sign is shown before it.")]
    [Parameter]
    public string AddFilterButtonText { get; set; } = "Filter";

    /// <summary>
    /// Gets or sets the text of the button that adds the filter in the menu.
    /// <para>
    /// Default value is 'Add filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add filter")]
    [Description("Gets or sets the text of the button that adds the filter in the menu.")]
    [Parameter]
    public string AddFilterConfirmButtonText { get; set; } = "Add filter";

    /// <summary>
    /// Gets or sets the accessible name of the menu the add button opens.
    /// <para>
    /// Default value is 'Add a filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add a filter")]
    [Description("Gets or sets the accessible name of the menu the add button opens.")]
    [Parameter]
    public string AddFilterMenuAriaLabel { get; set; } = "Add a filter";

    /// <summary>
    /// Gets or sets the text of the button that adds a group in the builder; a plus sign is shown before it.
    /// <para>
    /// Default value is 'Add group'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add group")]
    [Description("Gets or sets the text of the button that adds a group in the builder; a plus sign is shown before it.")]
    [Parameter]
    public string AddGroupButtonText { get; set; } = "Add group";

    /// <summary>
    /// Gets or sets the choice that a row must match every condition.
    /// <para>
    /// Default value is 'All'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("All")]
    [Description("Gets or sets the choice that a row must match every condition.")]
    [Parameter]
    public string AllText { get; set; } = "All";

    /// <summary>
    /// Gets or sets the word between the conditions of a group that match all.
    /// <para>
    /// Default value is 'and'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("and")]
    [Description("Gets or sets the word between the conditions of a group that match all.")]
    [Parameter]
    public string AndText { get; set; } = "and";

    /// <summary>
    /// Gets or sets the choice that a row must match at least one condition.
    /// <para>
    /// Default value is 'Any'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Any")]
    [Description("Gets or sets the choice that a row must match at least one condition.")]
    [Parameter]
    public string AnyText { get; set; } = "Any";

    /// <summary>
    /// Gets or sets the text of the button that applies a changed filter.
    /// <para>
    /// Default value is 'Apply'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply")]
    [Description("Gets or sets the text of the button that applies a changed filter.")]
    [Parameter]
    public string ApplyButtonText { get; set; } = "Apply";

    /// <summary>
    /// Gets or sets the format of the accessible name of the menu's back button; {0} is the field.
    /// <para>
    /// Default value is '{0}, back to fields'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0}, back to fields")]
    [Description("Gets or sets the format of the accessible name of the menu's back button; {0} is the field.")]
    [Parameter]
    public string BackButtonAriaLabelFormat { get; set; } = "{0}, back to fields";

    private string BuilderBackId => $"{Id}-builder-back";

    private string BuilderEntryId => $"{Id}-builder";

    /// <summary>
    /// Gets or sets the text of the menu entry that opens the builder.
    /// <para>
    /// Default value is 'Use “or” and groups…'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Use “or” and groups…")]
    [Description("Gets or sets the text of the menu entry that opens the builder.")]
    [Parameter]
    public string BuilderMenuText { get; set; } = "Use “or” and groups…";

    /// <summary>
    /// Gets or sets the title of the builder.
    /// <para>
    /// Default value is '“Or” and groups'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("“Or” and groups")]
    [Description("Gets or sets the title of the builder.")]
    [Parameter]
    public string BuilderTitleText { get; set; } = "“Or” and groups";

    /// <summary>
    /// Gets or sets the text of the button that closes a filter's editor without changing it.
    /// <para>
    /// Default value is 'Cancel'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Cancel")]
    [Description("Gets or sets the text of the button that closes a filter's editor without changing it.")]
    [Parameter]
    public string CancelButtonText { get; set; } = "Cancel";

/// <summary>
    /// Gets or sets the <see cref="AdvancedFilterField{TItem}" /> children that declare the fields.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the <b>AdvancedFilterField</b> children that declare the fields.")]
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Gets or sets the message for a list with no value chosen.
    /// <para>
    /// Default value is 'Choose at least one value.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose at least one value.")]
    [Description("Gets or sets the message for a list with no value chosen.")]
    [Parameter]
    public string ChoiceRequiredText { get; set; } = "Choose at least one value.";

    protected override string? ClassNames => BuildClassNames(Class, ("bb-advanced-filter", true));

    /// <summary>
    /// Gets or sets the text of the button that removes every filter.
    /// <para>
    /// Default value is 'Clear all'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Clear all")]
    [Description("Gets or sets the text of the button that removes every filter.")]
    [Parameter]
    public string ClearAllButtonText { get; set; } = "Clear all";

    /// <summary>
    /// Gets or sets the format of a condition's name in accessible names; {0} is its number, such as 2 or 2.1.
    /// <para>
    /// Default value is 'condition {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("condition {0}")]
    [Description("Gets or sets the format of a condition's name in accessible names; {0} is its number, such as 2 or 2.1.")]
    [Parameter]
    public string ConditionAriaLabelFormat { get; set; } = "condition {0}";

    /// <summary>
    /// Gets or sets the format of a condition inside a group's token and in the suggestions; {0} is the field, {1} the operator, and {2} the value, which is empty for an operator that needs none.
    /// <para>
    /// Default value is '{0} {1} {2}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} {1} {2}")]
    [Description("Gets or sets the format of a condition inside a group's token and in the suggestions; {0} is the field, {1} the operator, and {2} the value, which is empty for an operator that needs none.")]
    [Parameter]
    public string ConditionTextFormat { get; set; } = "{0} {1} {2}";

    /// <summary>
    /// Gets or sets the format of the accessible name of a condition's duplicate button; {0} is the condition's name.
    /// <para>
    /// Default value is 'Duplicate {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Duplicate {0}")]
    [Description("Gets or sets the format of the accessible name of a condition's duplicate button; {0} is the condition's name.")]
    [Parameter]
    public string DuplicateButtonAriaLabelFormat { get; set; } = "Duplicate {0}";

    /// <summary>
    /// Gets or sets the accessible name of a filter's editor.
    /// <para>
    /// Default value is 'Edit filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Edit filter")]
    [Description("Gets or sets the accessible name of a filter's editor.")]
    [Parameter]
    public string EditFilterAriaLabel { get; set; } = "Edit filter";

    /// <summary>
    /// Gets or sets the format of the accessible name of the part of a token that opens its editor; {0} is the filter.
    /// <para>
    /// Default value is '{0}, edit filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0}, edit filter")]
    [Description("Gets or sets the format of the accessible name of the part of a token that opens its editor; {0} is the filter.")]
    [Parameter]
    public string EditTokenAriaLabelFormat { get; set; } = "{0}, edit filter";

    /// <summary>
    /// Gets or sets the text shown in the builder for a filter without conditions.
    /// <para>
    /// Default value is 'No conditions yet. Every row is shown.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No conditions yet. Every row is shown.")]
    [Description("Gets or sets the text shown in the builder for a filter without conditions.")]
    [Parameter]
    public string EmptyFilterText { get; set; } = "No conditions yet. Every row is shown.";

    /// <summary>
    /// Gets or sets the text shown in the builder for a group without conditions.
    /// <para>
    /// Default value is 'This group is empty, so it is ignored.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("This group is empty, so it is ignored.")]
    [Description("Gets or sets the text shown in the builder for a group without conditions.")]
    [Parameter]
    public string EmptyGroupText { get; set; } = "This group is empty, so it is ignored.";

    /// <summary>
    /// Gets or sets the format of the accessible name of the list of fields; {0} is the field, or in the builder the condition's name, such as condition 2.1.
    /// <para>
    /// Default value is 'Field, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Field, {0}")]
    [Description("Gets or sets the format of the accessible name of the list of fields; {0} is the field, or in the builder the condition's name, such as condition 2.1.")]
    [Parameter]
    public string FieldAriaLabelFormat { get; set; } = "Field, {0}";

    /// <summary>
    /// Gets or sets the text shown when no field matches the field search.
    /// <para>
    /// Default value is 'No field matches.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No field matches.")]
    [Description("Gets or sets the text shown when no field matches the field search.")]
    [Parameter]
    public string FieldSearchEmptyText { get; set; } = "No field matches.";

    private string FieldSearchId => $"{Id}-field-search";

    /// <summary>
    /// Gets or sets the placeholder and accessible name of the field search.
    /// <para>
    /// Default value is 'Search fields'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Search fields")]
    [Description("Gets or sets the placeholder and accessible name of the field search.")]
    [Parameter]
    public string FieldSearchPlaceholderText { get; set; } = "Search fields";

    /// <summary>
    /// Gets or sets the format of the announcement after a filter is added; {0} is the filter.
    /// <para>
    /// Default value is 'Filter added: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter added: {0}")]
    [Description("Gets or sets the format of the announcement after a filter is added; {0} is the filter.")]
    [Parameter]
    public string FilterAddedTextFormat { get; set; } = "Filter added: {0}";

    /// <summary>
    /// Gets or sets the accessible name of the filter.
    /// <para>
    /// Default value is 'Filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter")]
    [Description("Gets or sets the accessible name of the filter.")]
    [Parameter]
    public string FilterAriaLabel { get; set; } = "Filter";

    /// <summary>
    /// Gets or sets the format of the announcement after a filter is removed; {0} is the filter.
    /// <para>
    /// Default value is 'Filter removed: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter removed: {0}")]
    [Description("Gets or sets the format of the announcement after a filter is removed; {0} is the filter.")]
    [Parameter]
    public string FilterRemovedTextFormat { get; set; } = "Filter removed: {0}";

    /// <summary>
    /// Gets or sets the announcement after every filter is removed.
    /// <para>
    /// Default value is 'All filters removed.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("All filters removed.")]
    [Description("Gets or sets the announcement after every filter is removed.")]
    [Parameter]
    public string FiltersClearedText { get; set; } = "All filters removed.";

    /// <summary>
    /// Gets or sets the format of a group's name in accessible names; {0} is its number, such as 2 or 2.1.
    /// <para>
    /// Default value is 'group {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("group {0}")]
    [Description("Gets or sets the format of a group's name in accessible names; {0} is its number, such as 2 or 2.1.")]
    [Parameter]
    public string GroupAriaLabelFormat { get; set; } = "group {0}";

    /// <summary>
    /// Gets or sets the format of a group in a token; {0} is its conditions.
    /// <para>
    /// Default value is '({0})'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("({0})")]
    [Description("Gets or sets the format of a group in a token; {0} is its conditions.")]
    [Parameter]
    public string GroupTextFormat { get; set; } = "({0})";

    private string InputId => $"{Id}-input";

    /// <summary>
    /// Gets or sets the format of the message for a filter whose operator is unknown or does not suit its field; {0} is the operator.
    /// <para>
    /// Default value is 'The operator {0} does not suit this field.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The operator {0} does not suit this field.")]
    [Description("Gets or sets the format of the message for a filter whose operator is unknown or does not suit its field; {0} is the operator.")]
    [Parameter]
    public string InvalidOperatorTextFormat { get; set; } = "The operator {0} does not suit this field.";

    /// <summary>
    /// Gets or sets the format of the message for a value that does not fit its field; {0} is the value.
    /// <para>
    /// Default value is '{0} is not a valid value.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} is not a valid value.")]
    [Description("Gets or sets the format of the message for a value that does not fit its field; {0} is the value.")]
    [Parameter]
    public string InvalidValueTextFormat { get; set; } = "{0} is not a valid value.";

    private bool IsMenuOpen => panel is Panel.Fields or Panel.Value or Panel.Builder;

    /// <summary>
    /// Gets or sets the format of the accessible name of the choice between all, any, and none; {0} is the group's name.
    /// <para>
    /// Default value is 'How to join the conditions, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("How to join the conditions, {0}")]
    [Description("Gets or sets the format of the accessible name of the choice between all, any, and none; {0} is the group's name.")]
    [Parameter]
    public string MatchAriaLabelFormat { get; set; } = "How to join the conditions, {0}";

    /// <summary>
    /// Gets or sets the format of the line above a group's conditions; {0} is the choice between all, any, and none.
    /// <para>
    /// Default value is 'Match {0} of these conditions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Match {0} of these conditions")]
    [Description("Gets or sets the format of the line above a group's conditions; {0} is the choice between all, any, and none.")]
    [Parameter]
    public string MatchTextFormat { get; set; } = "Match {0} of these conditions";

    /// <summary>
    /// Gets or sets how many levels of groups a user can add in the builder. 0 offers no groups. A filter that already goes deeper is
    /// still shown, applied, and editable.
    /// <para>
    /// Default value is 1.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(1)]
    [Description("Gets or sets how many levels of groups a user can add in the builder. 0 offers no groups. A filter that already goes deeper is still shown, applied, and editable.")]
    [Parameter]
    public int MaxDepth { get; set; } = 1;

    /// <summary>
    /// Gets or sets the format of the message that conditions cannot be applied; {0} is their number.
    /// <para>
    /// Default value is 'Conditions that need attention: {0}.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Conditions that need attention: {0}.")]
    [Description("Gets or sets the format of the message that conditions cannot be applied; {0} is their number.")]
    [Parameter]
    public string NeedsAttentionTextFormat { get; set; } = "Conditions that need attention: {0}.";

    /// <summary>
    /// Gets or sets the format of a group in a token when none of its conditions may match; {0} is its conditions.
    /// <para>
    /// Default value is 'none of ({0})'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("none of ({0})")]
    [Description("Gets or sets the format of a group in a token when none of its conditions may match; {0} is its conditions.")]
    [Parameter]
    public string NoneGroupTextFormat { get; set; } = "none of ({0})";

    /// <summary>
    /// Gets or sets the words before the tokens when none of the filters may match.
    /// <para>
    /// Default value is 'None of'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("None of")]
    [Description("Gets or sets the words before the tokens when none of the filters may match.")]
    [Parameter]
    public string NoneOfText { get; set; } = "None of";

    /// <summary>
    /// Gets or sets the choice that a row must match none of the conditions.
    /// <para>
    /// Default value is 'None'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("None")]
    [Description("Gets or sets the choice that a row must match none of the conditions.")]
    [Parameter]
    public string NoneText { get; set; } = "None";

    /// <summary>
    /// Gets or sets the text of the value false.
    /// <para>
    /// Default value is 'No'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No")]
    [Description("Gets or sets the text of the value false.")]
    [Parameter]
    public string NoText { get; set; } = "No";

    /// <summary>
    /// Gets or sets the format of the accessible name of the list of operators; {0} is the field, or in the builder the condition's name, such as condition 2.1.
    /// <para>
    /// Default value is 'Operator, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Operator, {0}")]
    [Description("Gets or sets the format of the accessible name of the list of operators; {0} is the field, or in the builder the condition's name, such as condition 2.1.")]
    [Parameter]
    public string OperatorAriaLabelFormat { get; set; } = "Operator, {0}";

    /// <summary>
    /// Gets or sets the name of the operator Between.
    /// <para>
    /// Default value is 'Between'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Between")]
    [Description("Gets or sets the name of the operator Between.")]
    [Parameter]
    public string OperatorBetweenText { get; set; } = "Between";

    /// <summary>
    /// Gets or sets the name of the operator Contains.
    /// <para>
    /// Default value is 'Contains'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Contains")]
    [Description("Gets or sets the name of the operator Contains.")]
    [Parameter]
    public string OperatorContainsText { get; set; } = "Contains";

    /// <summary>
    /// Gets or sets the name of the operator DoesNotContain.
    /// <para>
    /// Default value is 'Does not contain'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Does not contain")]
    [Description("Gets or sets the name of the operator DoesNotContain.")]
    [Parameter]
    public string OperatorDoesNotContainText { get; set; } = "Does not contain";

    /// <summary>
    /// Gets or sets the name of the operator EndsWith.
    /// <para>
    /// Default value is 'Ends with'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Ends with")]
    [Description("Gets or sets the name of the operator EndsWith.")]
    [Parameter]
    public string OperatorEndsWithText { get; set; } = "Ends with";

    /// <summary>
    /// Gets or sets the name of the operator Equals.
    /// <para>
    /// Default value is 'Equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Equals")]
    [Description("Gets or sets the name of the operator Equals.")]
    [Parameter]
    public string OperatorEqualsText { get; set; } = "Equals";

    /// <summary>
    /// Gets or sets the name of the operator GreaterThanOrEquals.
    /// <para>
    /// Default value is 'Greater than or equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Greater than or equals")]
    [Description("Gets or sets the name of the operator GreaterThanOrEquals.")]
    [Parameter]
    public string OperatorGreaterThanOrEqualsText { get; set; } = "Greater than or equals";

    /// <summary>
    /// Gets or sets the name of the operator GreaterThan.
    /// <para>
    /// Default value is 'Greater than'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Greater than")]
    [Description("Gets or sets the name of the operator GreaterThan.")]
    [Parameter]
    public string OperatorGreaterThanText { get; set; } = "Greater than";

    private string OperatorId => $"{Id}-operator";

    /// <summary>
    /// Gets or sets the name of the operator In.
    /// <para>
    /// Default value is 'Is any of'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Is any of")]
    [Description("Gets or sets the name of the operator In.")]
    [Parameter]
    public string OperatorInText { get; set; } = "Is any of";

    /// <summary>
    /// Gets or sets the name of the operators IsEmpty and IsNull.
    /// <para>
    /// Default value is 'Is empty'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Is empty")]
    [Description("Gets or sets the name of the operators IsEmpty and IsNull.")]
    [Parameter]
    public string OperatorIsEmptyText { get; set; } = "Is empty";

    /// <summary>
    /// Gets or sets the name of the operators IsNotEmpty and IsNotNull.
    /// <para>
    /// Default value is 'Is not empty'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Is not empty")]
    [Description("Gets or sets the name of the operators IsNotEmpty and IsNotNull.")]
    [Parameter]
    public string OperatorIsNotEmptyText { get; set; } = "Is not empty";

    /// <summary>
    /// Gets or sets the name of the operator LessThanOrEquals.
    /// <para>
    /// Default value is 'Less than or equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Less than or equals")]
    [Description("Gets or sets the name of the operator LessThanOrEquals.")]
    [Parameter]
    public string OperatorLessThanOrEqualsText { get; set; } = "Less than or equals";

    /// <summary>
    /// Gets or sets the name of the operator LessThan.
    /// <para>
    /// Default value is 'Less than'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Less than")]
    [Description("Gets or sets the name of the operator LessThan.")]
    [Parameter]
    public string OperatorLessThanText { get; set; } = "Less than";

    /// <summary>
    /// Gets or sets the name of the operator NotEquals.
    /// <para>
    /// Default value is 'Not equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Not equals")]
    [Description("Gets or sets the name of the operator NotEquals.")]
    [Parameter]
    public string OperatorNotEqualsText { get; set; } = "Not equals";

    /// <summary>
    /// Gets or sets the name of the operator NotIn.
    /// <para>
    /// Default value is 'Is none of'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Is none of")]
    [Description("Gets or sets the name of the operator NotIn.")]
    [Parameter]
    public string OperatorNotInText { get; set; } = "Is none of";

    /// <summary>
    /// Gets or sets the name of the operator StartsWith.
    /// <para>
    /// Default value is 'Starts with'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Starts with")]
    [Description("Gets or sets the name of the operator StartsWith.")]
    [Parameter]
    public string OperatorStartsWithText { get; set; } = "Starts with";

    /// <summary>
    /// Gets or sets the word between filters of which one is enough.
    /// <para>
    /// Default value is 'or'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("or")]
    [Description("Gets or sets the word between filters of which one is enough.")]
    [Parameter]
    public string OrText { get; set; } = "or";

    private string PanelId => $"{Id}-panel";

    /// <summary>
    /// Gets or sets the placeholder and accessible name of the box to type in.
    /// <para>
    /// Default value is 'Type to filter'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Type to filter")]
    [Description("Gets or sets the placeholder and accessible name of the box to type in.")]
    [Parameter]
    public string PlaceholderText { get; set; } = "Type to filter";

    /// <summary>
    /// Gets or sets the message for a range whose first value is larger than its second.
    /// <para>
    /// Default value is 'The first value must not be larger than the second.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The first value must not be larger than the second.")]
    [Description("Gets or sets the message for a range whose first value is larger than its second.")]
    [Parameter]
    public string RangeOrderText { get; set; } = "The first value must not be larger than the second.";

    /// <summary>
    /// Gets or sets the message for a range with a missing value.
    /// <para>
    /// Default value is 'Enter both values.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter both values.")]
    [Description("Gets or sets the message for a range with a missing value.")]
    [Parameter]
    public string RangeRequiredText { get; set; } = "Enter both values.";

    /// <summary>
    /// Gets or sets the format of the two values of a range.
    /// <para>
    /// Default value is '{0} and {1}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} and {1}")]
    [Description("Gets or sets the format of the two values of a range.")]
    [Parameter]
    public string RangeTextFormat { get; set; } = "{0} and {1}";

    /// <summary>
    /// Gets or sets the format of the accessible name of the button that removes a condition or group; {0} is its name.
    /// <para>
    /// Default value is 'Remove {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove {0}")]
    [Description("Gets or sets the format of the accessible name of the button that removes a condition or group; {0} is its name.")]
    [Parameter]
    public string RemoveButtonAriaLabelFormat { get; set; } = "Remove {0}";

    /// <summary>
    /// Gets or sets the text of the button that removes a group.
    /// <para>
    /// Default value is 'Remove group'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove group")]
    [Description("Gets or sets the text of the button that removes a group.")]
    [Parameter]
    public string RemoveGroupButtonText { get; set; } = "Remove group";

    /// <summary>
    /// Gets or sets the format of the accessible name of a token's remove button; {0} is the filter.
    /// <para>
    /// Default value is 'Remove filter: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove filter: {0}")]
    [Description("Gets or sets the format of the accessible name of a token's remove button; {0} is the filter.")]
    [Parameter]
    public string RemoveTokenAriaLabelFormat { get; set; } = "Remove filter: {0}";

    /// <summary>
    /// Gets or sets the format of the suggestion that searches for the typed text; {0} is the text.
    /// <para>
    /// Default value is 'Search for {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Search for {0}")]
    [Description("Gets or sets the format of the suggestion that searches for the typed text; {0} is the text.")]
    [Parameter]
    public string SearchSuggestionTextFormat { get; set; } = "Search for {0}";

    /// <summary>
    /// Gets or sets the name shown in the token of a text search.
    /// <para>
    /// Default value is 'Search'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Search")]
    [Description("Gets or sets the name shown in the token of a text search.")]
    [Parameter]
    public string SearchTokenText { get; set; } = "Search";

    /// <summary>
    /// Gets or sets the first entry of a dropdown list with no value chosen.
    /// <para>
    /// Default value is 'Select…'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Select…")]
    [Description("Gets or sets the first entry of a dropdown list with no value chosen.")]
    [Parameter]
    public string SelectText { get; set; } = "Select…";

    /// <summary>
    /// Gets or sets the accessible name of the suggestion list.
    /// <para>
    /// Default value is 'Filter suggestions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter suggestions")]
    [Description("Gets or sets the accessible name of the suggestion list.")]
    [Parameter]
    public string SuggestionListAriaLabel { get; set; } = "Filter suggestions";

    /// <summary>
    /// Gets or sets the text shown when no suggestion matches the typed text.
    /// <para>
    /// Default value is 'No matching field'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No matching field")]
    [Description("Gets or sets the text shown when no suggestion matches the typed text.")]
    [Parameter]
    public string SuggestionListEmptyText { get; set; } = "No matching field";

    /// <summary>
    /// Gets or sets the format of the announcement after the first Backspace selects the last token; {0} is the filter.
    /// <para>
    /// Default value is '{0} is selected. Press Backspace again to remove it.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} is selected. Press Backspace again to remove it.")]
    [Description("Gets or sets the format of the announcement after the first Backspace selects the last token; {0} is the filter.")]
    [Parameter]
    public string TokenSelectedTextFormat { get; set; } = "{0} is selected. Press Backspace again to remove it.";

    /// <summary>
    /// Gets or sets the format of a token; {0} is the field and {1} the value.
    /// <para>
    /// Default value is '{0}: {1}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0}: {1}")]
    [Description("Gets or sets the format of a token; {0} is the field and {1} the value.")]
    [Parameter]
    public string TokenTextFormat { get; set; } = "{0}: {1}";

    /// <summary>
    /// Gets or sets the format of the value in a token when its operator is shown; {0} is the operator and {1} the value.
    /// <para>
    /// Default value is '{0} {1}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} {1}")]
    [Description("Gets or sets the format of the value in a token when its operator is shown; {0} is the operator and {1} the value.")]
    [Parameter]
    public string TokenValueTextFormat { get; set; } = "{0} {1}";

    /// <summary>
    /// Gets or sets the message that the builder holds changes that are not applied.
    /// <para>
    /// Default value is 'You have changes that are not applied.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("You have changes that are not applied.")]
    [Description("Gets or sets the message that the builder holds changes that are not applied.")]
    [Parameter]
    public string UnappliedChangesText { get; set; } = "You have changes that are not applied.";

    private string UndoButtonId => $"{Id}-undo";

    /// <summary>
    /// Gets or sets the text of the button that takes back the last change in the builder.
    /// <para>
    /// Default value is 'Undo'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Undo")]
    [Description("Gets or sets the text of the button that takes back the last change in the builder.")]
    [Parameter]
    public string UndoButtonText { get; set; } = "Undo";

    /// <summary>
    /// Gets or sets the format of the message for a filter on a field the page does not offer; {0} is the property's name.
    /// <para>
    /// Default value is 'The field {0} is not available.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The field {0} is not available.")]
    [Description("Gets or sets the format of the message for a filter on a field the page does not offer; {0} is the property's name.")]
    [Parameter]
    public string UnknownFieldTextFormat { get; set; } = "The field {0} is not available.";

    /// <summary>
    /// Gets or sets the filter. <see langword="null" /> is an empty filter, which matches every row.
    /// A filter never changes after it is created, so set another one to change it from code.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the filter. <b>null</b> is an empty filter, which matches every row. A filter never changes after it is created, so set another one to change it from code.")]
    [Parameter]
    public AdvancedFilterGroup? Value { get; set; }

    /// <summary>
    /// Gets or sets the format of the accessible name of the value; {0} is the field, or in the builder the condition's name, such as condition 2.1.
    /// <para>
    /// Default value is 'Value, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Value, {0}")]
    [Description("Gets or sets the format of the accessible name of the value; {0} is the field, or in the builder the condition's name, such as condition 2.1.")]
    [Parameter]
    public string ValueAriaLabelFormat { get; set; } = "Value, {0}";

    /// <summary>
    /// This event is fired when the user changes the filter. Use <c>@bind-Value</c>, and <c>@bind-Value:after</c> to load the data again.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("This event is fired when the user changes the filter. Use <b>@bind-Value</b>, and <b>@bind-Value:after</b> to load the data again.")]
    [Parameter]
    public EventCallback<AdvancedFilterGroup> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the format of the accessible name of the first value of a range; {0} is the field, or in the builder the condition's name, such as condition 2.1.
    /// <para>
    /// Default value is 'From, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("From, {0}")]
    [Description("Gets or sets the format of the accessible name of the first value of a range; {0} is the field, or in the builder the condition's name, such as condition 2.1.")]
    [Parameter]
    public string ValueFromAriaLabelFormat { get; set; } = "From, {0}";

    private string ValueId => $"{Id}-value-0";

    /// <summary>
    /// Gets or sets the message for a missing value.
    /// <para>
    /// Default value is 'Enter a value.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a value.")]
    [Description("Gets or sets the message for a missing value.")]
    [Parameter]
    public string ValueRequiredText { get; set; } = "Enter a value.";

    /// <summary>
    /// Gets or sets the format of the accessible name of the second value of a range; {0} is the field, or in the builder the condition's name, such as condition 2.1.
    /// <para>
    /// Default value is 'To, {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("To, {0}")]
    [Description("Gets or sets the format of the accessible name of the second value of a range; {0} is the field, or in the builder the condition's name, such as condition 2.1.")]
    [Parameter]
    public string ValueToAriaLabelFormat { get; set; } = "To, {0}";

    /// <summary>
    /// Gets or sets the word before the first condition of a group.
    /// <para>
    /// Default value is 'Where'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Where")]
    [Description("Gets or sets the word before the first condition of a group.")]
    [Parameter]
    public string WhereText { get; set; } = "Where";

    /// <summary>
    /// Gets or sets the text of the value true.
    /// <para>
    /// Default value is 'Yes'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Yes")]
    [Description("Gets or sets the text of the value true.")]
    [Parameter]
    public string YesText { get; set; } = "Yes";

    #endregion

    #region Nested Types

    /// <summary>
    /// The panel that is open. Only one is open at a time.
    /// </summary>
    private enum Panel
    {
        None,
        Suggestions,
        Fields,
        Value,
        Editor,
        Builder
    }

    /// <summary>
    /// A condition or group of the builder while the user works on it.
    /// </summary>
    private abstract class RuleDraft
    {
        #region Properties, Indexers

        /// <summary>
        /// Tells the rules of the builder apart, also after an undo. It is 0 for a condition outside the builder.
        /// </summary>
        public int Key { get; init; }

        #endregion
    }

    /// <summary>
    /// A group of the builder while the user works on it.
    /// </summary>
    private sealed class GroupDraft : RuleDraft
    {
        #region Properties, Indexers

        public AdvancedFilterMatch Match { get; set; }

        public List<RuleDraft> Rules { get; } = new();

        #endregion
    }

    /// <summary>
    /// A condition while the user works on it. Nothing changes in the filter until it is confirmed.
    /// </summary>
    private sealed class FilterDraft : RuleDraft
    {
        #region Methods

        #region Public Methods

        public string GetValue(int position) => position < Values.Count ? Values[position] : string.Empty;

        public void SetValue(int position, string? value)
        {
            while (Values.Count <= position)
                Values.Add(string.Empty);

            Values[position] = value ?? string.Empty;
            Error = null;
            IsEdited = true;
        }

        #endregion

        #endregion

        #region Properties, Indexers

        /// <summary>
        /// What is wrong with the values, shown after the user confirms them.
        /// </summary>
        public string? Error { get; set; }

        /// <summary>
        /// The field, or <see langword="null" /> for the search token, which looks in several.
        /// </summary>
        public AdvancedFilterField<TItem>? Field { get; set; }

        /// <summary>
        /// The place of the changed rule, or -1 for a new one.
        /// </summary>
        public int Index { get; init; }

        /// <summary>
        /// Whether the condition still is the loaded one.
        /// </summary>
        public bool IsAsLoaded => !IsEdited && Rule is AdvancedFilterCondition;

        /// <summary>
        /// Whether the user changed the condition.
        /// </summary>
        public bool IsEdited { get; set; }

        /// <summary>
        /// The operator of the changed rule, listed even when the field does not offer it.
        /// </summary>
        public FilterOperator? LoadedOperator { get; set; }

        public FilterOperator Operator { get; set; }

        /// <summary>
        /// The changed rule, or <see langword="null" /> for a new one.
        /// </summary>
        public AdvancedFilterRule? Rule { get; init; }

        /// <summary>
        /// The text of the box for a list of values as the user typed it, or <see langword="null" /> before that.
        /// </summary>
        public string? TypedLines { get; set; }

        /// <summary>
        /// The name of a loaded operator that is unknown or does not suit the field, until the user picks another one.
        /// </summary>
        public string? UnknownOperator { get; set; }

        public List<string> Values { get; } = new();

        #endregion
    }

    /// <summary>
    /// What the bar shows for one rule of the filter.
    /// </summary>
    /// <param name="Rule">The rule.</param>
    /// <param name="Name">The name in bold, or <see langword="null" /> for a group.</param>
    /// <param name="Text">The whole token as text, for accessible names and announcements.</param>
    /// <param name="Content">The token as it is shown.</param>
    /// <param name="Message">Why the rule cannot be applied, or <see langword="null" />.</param>
    /// <param name="IsEditable">Whether the token opens an editor.</param>
    private sealed record FilterToken(AdvancedFilterRule Rule, string? Name, string Text, RenderFragment Content, string? Message, bool IsEditable);

    /// <summary>
    /// What the typed text can mean.
    /// </summary>
    /// <param name="Text">The text in the list.</param>
    /// <param name="Field">The field, or <see langword="null" /> for a search.</param>
    /// <param name="Operator">The operator, when the text names one.</param>
    /// <param name="Condition">The whole filter, or <see langword="null" /> when its value is still to be asked.</param>
    /// <param name="Heading">The heading the suggestion is listed under.</param>
    /// <param name="SearchText">The text to search for.</param>
    /// <param name="Detail">The heading of the field, when another suggestion has the same text.</param>
    /// <param name="IsWhole">Whether the typed text names the field or is a value it accepts, and not only part of a word.</param>
    private sealed record Suggestion(string Text, AdvancedFilterField<TItem>? Field, FilterOperator? Operator, AdvancedFilterCondition? Condition, string? Heading = null, string? SearchText = null, string? Detail = null, bool IsWhole = false);

    #endregion
}
