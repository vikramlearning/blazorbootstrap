namespace BlazorBootstrap;

public partial class Breadcrumb : BlazorBootstrapComponentBase
{
    #region Methods

    protected override ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
            if (BreadcrumbService is not null)
                BreadcrumbService.OnNotify -= OnNotify;

        return base.DisposeAsyncCore(disposing);
    }

    protected override void OnInitialized()
    {
        if (BreadcrumbService is not null)
            BreadcrumbService.OnNotify += OnNotify;

        base.OnInitialized();
    }

    private void OnNotify(List<BreadcrumbItem> items)
    {
        if (items is null)
            return;

        Items ??= new List<BreadcrumbItem>();

        Items = items;

        StateHasChanged();
    }

    #endregion

    #region Properties, Indexers

    [Inject] 
    private BreadcrumbService BreadcrumbService { get; set; } = default!;

    /// <summary>
    /// Gets or sets the accessible name of the breadcrumb navigation landmark.
    /// <para>
    /// Default value is 'breadcrumb'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("breadcrumb")]
    [Description("Gets or sets the accessible name of the breadcrumb navigation landmark.")]
    [Parameter]
    public string AriaLabel { get; set; } = "breadcrumb";

        private string ariaLabel => GetText(nameof(AriaLabel), AriaLabel, t => t.BreadcrumbAriaLabel);

    /// <summary>
    /// Gets or sets the items.
    /// </summary>
    /// <remarks>
    /// Default value is <see langword="null"/>.
    /// </remarks>
    [AddedVersion("1.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the items.")]
    [Parameter]
    public List<BreadcrumbItem>? Items { get; set; }

    #endregion
}
