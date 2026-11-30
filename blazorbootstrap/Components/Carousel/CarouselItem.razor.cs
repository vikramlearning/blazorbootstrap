namespace BlazorBootstrap;

public partial class CarouselItem : BlazorBootstrapComponentBase
{
    #region Methods

    protected override async Task OnInitializedAsync()
    {
        Id = IdUtility.GetNextId(); // Required
        Parent.AddItem(this);
        await base.OnInitializedAsync();
    }

    #endregion

    #region Properties, Indexers

    protected override string? ClassNames =>
        BuildClassNames(
            Class,
            (BootstrapClass.CarouselItem, true),
            (BootstrapClass.Active, Active)
        );

    /// <summary>
    /// Gets or sets the active state.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(false)]
    [Description("Gets or sets the active state.")]
    [Parameter]
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the content to be rendered within the component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the content to be rendered within the component.")]
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// The amount of time to delay between automatically cycling an item. When not set, the Carousel's Interval applies.
    /// <para>
    /// Default value is the Carousel's <see cref="Carousel.Interval" /> (5000 milliseconds unless the Carousel sets it).
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue("The Carousel's Interval")]
    [Description("The amount of time to delay between automatically cycling an item. When not set, the Carousel's <b>Interval</b> applies.")]
    [Parameter]
    public int Interval { get; set; } = 5000;

    // An item without its own Interval uses the Carousel's, since Bootstrap lets an item's value override the Carousel's.
    private int itemInterval => IsParameterSupplied(nameof(Interval)) ? Interval : Parent?.Interval ?? Interval;

    /// <summary>
    /// Gets or sets the aria-label.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the aria-label.")]
    [Parameter]
    public string? Label { get; set; }

    [CascadingParameter(Name = "Carousel")] 
    public Carousel Parent { get; set; } = default!;

    #endregion
}
