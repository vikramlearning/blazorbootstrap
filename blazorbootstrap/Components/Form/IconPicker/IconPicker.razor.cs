namespace BlazorBootstrap;

/// <summary>
/// Lets users select an icon from a searchable catalog.
/// </summary>
/// <typeparam name="TValue">The type of the selection. Supports IconName, nullable IconName and string.</typeparam>
[AddedVersion("4.1.0")]
public partial class IconPicker<TValue> : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private const int PageSize = 48;

    private static readonly bool isStringValue = typeof(TValue) == typeof(string);

    private IconPickerItem[] availableItems = Array.Empty<IconPickerItem>();

    private string?[] categories = Array.Empty<string?>();

    private IconPickerItem[] filteredItems = Array.Empty<IconPickerItem>();

    private IGrouping<string?, IconPickerItem>[] visibleGroups = Array.Empty<IGrouping<string?, IconPickerItem>>();

    private int categoryIndex = -1;

    private int pageIndex;

    private int resultsVersion;

    private string search = string.Empty;

    private string? selectedCss;

    private string? selectedKey;

    private string? selectedText;

    private bool isOpen;

    private bool focusSearch;

    private Dropdown? dropdown;

    private EditContext? observedEditContext;

    private FieldIdentifier fieldIdentifier;

    #endregion

    #region Methods

    protected override void OnParametersSet()
    {
        if (!isStringValue && typeof(TValue) != typeof(IconName) && typeof(TValue) != typeof(IconName?))
            throw new InvalidOperationException($"{typeof(TValue)} is not supported by IconPicker. Use IconName, IconName?, or string.");

        UpdateValidation();

        if (!IsEditable && isOpen)
            OnDropdownHidden();

        var items = Items is null
            ? IconPickerCatalog.DefaultCssItems
            : Items.Where(item => item is not null && (isStringValue || IconPickerCatalog.GetIconName(item).HasValue))
                .GroupBy(item => item.Category)
                .SelectMany(group => group)
                .ToArray();

        if (!ReferenceEquals(items, availableItems) && !items.SequenceEqual(availableItems))
        {
            availableItems = items;
            var itemCategories = items.SelectMany(item => item.AdditionalCategories.Prepend(item.Category)).Distinct();
            categories = Items is null
                ? itemCategories.OrderBy(category => category is null).ThenBy(category => category, StringComparer.Ordinal).ToArray()
                : itemCategories.ToArray();
            categoryIndex = -1;
            if (isOpen)
                FilterItems();
        }

        UpdateSelection();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (isOpen)
        {
            var shouldFocusSearch = focusSearch;
            focusSearch = false;
            await SafeInvokeVoidAsync("window.blazorBootstrap.iconPicker.update", Element, shouldFocusSearch);
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            UnsubscribeValidation();

        base.Dispose(disposing);
    }

    protected override ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
            UnsubscribeValidation();

        return base.DisposeAsyncCore(disposing);
    }

    private void OnDropdownShown()
    {
        if (!IsEditable)
            return;

        isOpen = true;
        focusSearch = true;
        search = string.Empty;
        categoryIndex = -1;
        filteredItems = availableItems;
        var selectedIndex = selectedKey is null ? -1 : Array.FindIndex(filteredItems, IsSelected);
        SetPage(selectedIndex < 0 ? 0 : selectedIndex / PageSize);
    }

    private void OnDropdownHidden()
    {
        isOpen = false;
        focusSearch = false;
        filteredItems = Array.Empty<IconPickerItem>();
        visibleGroups = Array.Empty<IGrouping<string?, IconPickerItem>>();
    }

    private void FilterItems()
    {
        var category = SelectedCategory;
        var terms = search.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var comparer = CultureInfo.CurrentCulture.CompareInfo;
        filteredItems = availableItems.Where(item =>
            (categoryIndex == -1 || item.Category == category ||
                (category is not null && item.AdditionalCategories.Contains(category))) &&
            terms.All(term => item.Matches(term, comparer))).ToArray();
        SetPage(0);
    }

    private void SetPage(int index)
    {
        if (index < 0 || (index > 0 && index >= PageCount))
            return;

        pageIndex = index;
        var category = SelectedCategory;
        visibleGroups = filteredItems.Skip(pageIndex * PageSize).Take(PageSize)
            .GroupBy(item => category ?? item.Category)
            .ToArray();
        resultsVersion++;
    }

    private string GetCategoryText(string? category) => category is null
        ? UncategorizedText
        : CategoryTextSelector?.Invoke(category) ?? category;

    private void UpdateSelection()
    {
        var defaultItem = Value is IconName name ? IconPickerCatalog.Find(name) : null;
        selectedCss = Value is string css && !string.IsNullOrWhiteSpace(css) ? css : defaultItem?.CssClasses;
        selectedKey = selectedCss is null ? null : defaultItem?.CssKey ?? IconPickerItem.GetCssKey(selectedCss);
        selectedText = null;
        if (selectedKey is null)
            return;

        var selectedItem = Items is null ? null : availableItems.FirstOrDefault(IsSelected);
        selectedText = selectedItem?.Text ?? defaultItem?.Text ?? IconPickerCatalog.Find(selectedKey)?.Text ?? CustomIconText;
    }

    private bool IsSelected(IconPickerItem item) => isStringValue || Items is null
        ? selectedKey == item.CssKey
        : Value is IconName name && IconPickerCatalog.GetIconName(item) == name;

    private async Task SelectAsync(IconPickerItem item)
    {
        if (!IsEditable || !isOpen || !availableItems.Contains(item))
            return;

        // Preserve an existing value when it renders the chosen icon, including enum aliases in the default catalog.
        if (IsSelected(item))
        {
            await CloseAsync();
            return;
        }

        if (isStringValue)
            await SetValueAsync((TValue)(object)item.CssClasses);
        else if (IconPickerCatalog.GetIconName(item) is { } name)
            await SetValueAsync((TValue)(object)name);
    }

    private Task ClearAsync() => IsEditable && isOpen && AllowClear && selectedCss is not null
        ? SetValueAsync(default!)
        : Task.CompletedTask;

    private async Task SetValueAsync(TValue value)
    {
        var context = observedEditContext;
        var field = fieldIdentifier;

        Value = value;
        UpdateSelection();
        await CloseAsync();
        await ValueChanged.InvokeAsync(value);
        context?.NotifyFieldChanged(field);
    }

    private async Task CloseAsync()
    {
        OnDropdownHidden();
        if (dropdown is not null)
        {
            await dropdown.HideAsync();
            await SafeInvokeVoidAsync("window.blazorBootstrap.focusInputElement", Id);
        }
    }

    private void UpdateValidation()
    {
        var context = ValueExpression is null ? null : EditContext;
        if (observedEditContext != context)
        {
            UnsubscribeValidation();
            observedEditContext = context;
            if (observedEditContext is not null)
                observedEditContext.OnValidationStateChanged += OnValidationStateChanged;
        }

        if (context is not null)
            fieldIdentifier = FieldIdentifier.Create(ValueExpression!);
    }

    private void UnsubscribeValidation()
    {
        if (observedEditContext is not null)
            observedEditContext.OnValidationStateChanged -= OnValidationStateChanged;

        observedEditContext = null;
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs args) => _ = InvokeAsync(StateHasChanged);

    #endregion

    #region Properties, Indexers

    private bool IsEditable => !Disabled && !ReadOnly;

    private string MenuId => $"{Id}-menu";

    private string SelectionId => $"{Id}-selection";

    private string SelectionText => selectedText ?? Placeholder;

    private bool HasCategories => categories.Any(category => category is not null);

    private string? SelectedCategory => categoryIndex >= 0 && categoryIndex < categories.Length ? categories[categoryIndex] : null;

    private int PageCount => (filteredItems.Length + PageSize - 1) / PageSize;

    private bool IsInvalid => observedEditContext?.GetValidationMessages(fieldIdentifier).Any() == true;

    private string DescribedBy => AdditionalAttributes?.TryGetValue("aria-describedby", out var description) == true
        ? $"{SelectionId} {description}"
        : SelectionId;

    private string TriggerClass => BuildClassNames("form-select bb-icon-picker-trigger",
        ("bb-icon-picker-default", Items is null),
        (observedEditContext?.FieldCssClass(fieldIdentifier), true),
        ("bb-icon-picker-invalid", IsInvalid));

    [CascadingParameter]
    private EditContext? EditContext { get; set; }

    /// <summary>
    /// Gets or sets the label for the unfiltered category option.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("All categories")]
    [Description("The label for the unfiltered category option.")]
    [Parameter]
    public string AllCategoriesText { get; set; } = "All categories";

    /// <summary>
    /// Gets or sets whether the current selection can be cleared.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue(false)]
    [Description("Whether the current selection can be cleared.")]
    [Parameter]
    public bool AllowClear { get; set; }

    /// <summary>
    /// Gets or sets the accessible name of the picker trigger and dropdown.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Icon picker")]
    [Description("The accessible name of the picker trigger and dropdown.")]
    [Parameter]
    public string AriaLabel { get; set; } = "Icon picker";

    /// <summary>
    /// Gets or sets the accessible name of the category filter.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Category")]
    [Description("The accessible name of the category filter.")]
    [Parameter]
    public string CategoryLabel { get; set; } = "Category";

    /// <summary>
    /// Gets or sets an optional formatter for category names. Returning null displays the original name.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue(null)]
    [Description("An optional formatter for category names. Category filtering uses the original names.")]
    [Parameter]
    public Func<string, string?>? CategoryTextSelector { get; set; }

    /// <summary>
    /// Gets or sets the visible label of the clear button.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Clear selection")]
    [Description("The visible label of the clear button.")]
    [Parameter]
    public string ClearButtonText { get; set; } = "Clear selection";

    /// <summary>
    /// Gets or sets the fallback label for saved custom CSS without a catalog entry.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Custom icon")]
    [Description("The fallback label for saved custom CSS without a catalog entry.")]
    [Parameter]
    public string CustomIconText { get; set; } = "Custom icon";

    /// <summary>
    /// Gets or sets whether the picker is disabled.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue(false)]
    [Description("Whether the picker is disabled.")]
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the text shown when the catalog is empty or no icons match the filters.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("No icons found")]
    [Description("The text shown when the catalog is empty or no icons match the filters.")]
    [Parameter]
    public string EmptyText { get; set; } = "No icons found";

    /// <summary>
    /// Gets or sets the catalog. A null catalog uses the Bootstrap icons.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue(null)]
    [Description("The catalog. A null catalog uses the Bootstrap icons.")]
    [Parameter]
    public IEnumerable<IconPickerItem>? Items { get; set; }

    /// <summary>
    /// Gets or sets the accessible label of the next-page button.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Next page")]
    [Description("The accessible label of the next-page button.")]
    [Parameter]
    public string NextPageLabel { get; set; } = "Next page";

    /// <summary>
    /// Gets or sets the page indicator format. Use {0} for the current page and {1} for the page count.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("{0} / {1}")]
    [Description("The page indicator format. Use {0} for the current page and {1} for the page count.")]
    [Parameter]
    public string PageLabelFormat { get; set; } = "{0} / {1}";

    /// <summary>
    /// Gets or sets the prompt shown when no icon is selected.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Select an icon")]
    [Description("The prompt shown when no icon is selected.")]
    [Parameter]
    public string Placeholder { get; set; } = "Select an icon";

    /// <summary>
    /// Gets or sets the accessible label of the previous-page button.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Previous page")]
    [Description("The accessible label of the previous-page button.")]
    [Parameter]
    public string PreviousPageLabel { get; set; } = "Previous page";

    /// <summary>
    /// Gets or sets whether users can view the selection without changing it.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue(false)]
    [Description("Whether the selection can be viewed without changing it.")]
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>
    /// Gets or sets the visible and accessible prompt for the search field.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Search icons")]
    [Description("The visible and accessible prompt for the search field.")]
    [Parameter]
    public string SearchPlaceholder { get; set; } = "Search icons";

    /// <summary>
    /// Gets or sets the label for items without a category.
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("Uncategorized")]
    [Description("The label for items without a category.")]
    [Parameter]
    public string UncategorizedText { get; set; } = "Uncategorized";

    /// <summary>
    /// Gets or sets the selected icon.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("The selected icon.")]
    [Parameter]
    public TValue Value { get; set; } = default!;

    /// <summary>
    /// Fires when the user changes or clears the selection.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Fires when the user changes or clears the selection.")]
    [Parameter]
    public EventCallback<TValue> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the expression that identifies the bound form field for validation.
    /// </summary>
    /// <remarks>
    /// Blazor supplies this expression when you use <c>@bind-Value</c> with a property.
    /// Set it explicitly to enable field validation when you supply <see cref="Value"/> and <see cref="ValueChanged"/>.
    /// </remarks>
    [AddedVersion("4.1.0")]
    [DefaultValue(null)]
    [Description("The expression that identifies the bound form field.")]
    [Parameter]
    public Expression<Func<TValue>>? ValueExpression { get; set; }

    #endregion
}
