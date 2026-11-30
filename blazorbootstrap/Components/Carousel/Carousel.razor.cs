namespace BlazorBootstrap;

public partial class Carousel : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    /// <summary>
    /// Represents active <see cref="CarouselItem" /> index.
    /// </summary>
    private int activeIndex = 0;

    /// <summary>
    /// Determines whether the default active <see cref="CarouselItem" /> set.
    /// </summary>
    private bool isDefaultActiveCarouselItemSet = false;

    private List<CarouselItem> items = new();

    private DotNetObjectReference<Carousel>? objRef;

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            try
            {
                if (IsRenderComplete)
                    await SafeInvokeVoidAsync(CarouselInterop.Dispose, Id);
            }
            catch (JSDisconnectedException)
            {
                // do nothing
            }

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            CarouselOptions options = new() { Interval = Interval, Keyboard = Keyboard, Ride = Autoplay.ToCarouselAutoPlayString(), Touch = Touch };
            await SafeInvokeVoidAsync(CarouselInterop.Initialize, Id, options, objRef);
            StateHasChanged(); // Required
        }

        // Set active tab
        if (firstRender && !isDefaultActiveCarouselItemSet)
            await ShowItemByIndexAsync(activeIndex);

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override async Task OnInitializedAsync()
    {
        objRef ??= DotNetObjectReference.Create(this);

        await base.OnInitializedAsync();
    }

    [JSInvokable]
    public async Task bslide(CarouselEventArgs args)
    {
        activeIndex = args.To;
        StateHasChanged(); // Required: autoplay, keyboard, swipe and indicator clicks are Bootstrap-driven and raise no Blazor event
        await Onslide.InvokeAsync(args);
    }

    [JSInvokable]
    public async Task bsSlid(CarouselEventArgs args) => await Onslid.InvokeAsync(args);

    /// <summary>
    /// Shows <see cref="CarouselItem" /> by index.
    /// </summary>
    /// <param name="index"></param>
    [AddedVersion("3.0.0")]
    [Description("Shows <b>CarouselItem</b> by index.")]
    public ValueTask ShowItemByIndexAsync(int index)
    {
        if (!isDefaultActiveCarouselItemSet)
            isDefaultActiveCarouselItemSet = true;

        return new(SafeInvokeVoidAsync(CarouselInterop.To, Id, index));
    }

    internal void AddItem(CarouselItem carouselItem)
    {
        items.Add(carouselItem);

        if (carouselItem.Active)
            activeIndex = items.Count - 1;
    }

    /// <summary>
    /// Shows next <see cref="CarouselItem" />.
    /// </summary>
    [AddedVersion("3.0.0")]
    [Description("Shows next <b>CarouselItem</b>.")]
    public ValueTask PauseCarouselAsync() => new(SafeInvokeVoidAsync(CarouselInterop.Pause, Id));

    /// <summary>
    /// Shows next <see cref="CarouselItem" />.
    /// </summary>
    [AddedVersion("3.0.0")]
    [Description("Shows next <b>CarouselItem</b>.")]
    public ValueTask ShowNextItemAsync()
    {
        var nextIndex = activeIndex + 1;
        activeIndex = nextIndex > items.Count - 1 ? 0 : nextIndex;

        return new(SafeInvokeVoidAsync(CarouselInterop.Next, Id));
    }

    /// <summary>
    /// Shows previous <see cref="CarouselItem" />.
    /// </summary>
    [AddedVersion("3.0.0")]
    [Description("Shows previous <b>CarouselItem</b>.")]
    public ValueTask ShowPreviousItemAsync()
    {
        var previousIndex = activeIndex - 1;
        activeIndex = previousIndex < 0 ? items.Count - 1 : previousIndex;

        return new(SafeInvokeVoidAsync(CarouselInterop.Previous, Id));
    }

    #endregion

    #region Properties, Indexers

    protected override string? ClassNames =>
        BuildClassNames(
            Class,
            (BootstrapClass.Carousel, true),
            (BootstrapClass.CarouselSlide, true),
            (BootstrapClass.CarouselFade, Crossfade)
        );

    /// <summary>
    /// Controls the autoplay behavior of the carousel.
    /// <para>
    /// Default value is <see cref="CarouselAutoPlay.None" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(CarouselAutoPlay.None)]
    [Description("Controls the autoplay behavior of the carousel.")]
    [Parameter]
    public CarouselAutoPlay Autoplay { get; set; } = CarouselAutoPlay.None;

    /// <summary>
    /// Gets or sets the content to be rendered within the component.
    /// <para>
    /// Default value is <see langword="null"/>.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the content to be rendered within the component.")]
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Determines whether to use a crossfade effect when transitioning between slides.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(false)]
    [Description("Determines whether to use a crossfade effect when transitioning between slides.")]
    [Parameter]
    public bool Crossfade { get; set; }

    private bool HasItems => items.Any();

    /// <summary>
    /// Gets or sets the accessible-name format of an indicator button whose item has no Label. {0} is the 1-based slide number.
    /// <para>
    /// Default value is 'Slide {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Slide {0}")]
    [Description("Gets or sets the accessible-name format of an indicator button whose item has no Label. {0} is the 1-based slide number.")]
    [Parameter]
    public string IndicatorAriaLabelFormat { get; set; } = "Slide {0}";

    /// <summary>
    /// The amount of time to delay between automatically cycling an item. Items without their own Interval use this value.
    /// <para>
    /// Default value is 5000 milliseconds.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(5000)]
    [Description("The amount of time to delay between automatically cycling an item. Items without their own <b>Interval</b> use this value.")]
    [Parameter]
    public int Interval { get; set; } = 5000;

    private int ItemCount => items.Count;

    /// <summary>
    /// Whether the carousel should react to keyboard events.
    /// <para>
    /// Default value is <see langword="true" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(true)]
    [Description("Whether the carousel should react to keyboard events.")]
    [Parameter]
    public bool Keyboard { get; set; } = true;

    /// <summary>
    /// Gets or sets the screen-reader text of the next control.
    /// <para>
    /// Default value is 'Next'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next")]
    [Description("Gets or sets the screen-reader text of the next control.")]
    [Parameter]
    public string NextButtonText { get; set; } = "Next";

    private string nextButtonText => GetText(nameof(NextButtonText), NextButtonText, t => t.CarouselNextButtonText);

    /// <summary>
    /// Fired when the carousel has completed its slide transition.
    /// </summary>
    [AddedVersion("3.0.0")]
    [Description("Fired when the carousel has completed its slide transition.")]
    [Parameter]
    public EventCallback<CarouselEventArgs> Onslid { get; set; }

    /// <summary>
    /// Fires immediately when the slide instance method is invoked.
    /// </summary>
    [AddedVersion("3.0.0")]
    [Description("Fires immediately when the slide instance method is invoked.")]
    [Parameter]
    public EventCallback<CarouselEventArgs> Onslide { get; set; }

    /// <summary>
    /// Gets or sets the screen-reader text of the previous control.
    /// <para>
    /// Default value is 'Previous'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous")]
    [Description("Gets or sets the screen-reader text of the previous control.")]
    [Parameter]
    public string PreviousButtonText { get; set; } = "Previous";

    private string previousButtonText => GetText(nameof(PreviousButtonText), PreviousButtonText, t => t.CarouselPreviousButtonText);

    /// <summary>
    /// Indicates whether to show indicators (dots) below the carousel to navigate between slides.
    /// <para>
    /// Default value is <see langword="false" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(false)]
    [Description("Indicates whether to show indicators (dots) below the carousel to navigate between slides.")]
    [Parameter]
    public bool ShowIndicators { get; set; }

    /// <summary>
    /// Specifies whether to display the previous and next controls (arrows) for navigating slides.
    /// <para>
    /// Default value is <see langword="true" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(true)]
    [Description("Specifies whether to display the previous and next controls (arrows) for navigating slides.")]
    [Parameter]
    public bool ShowPreviousNextControls { get; set; } = true;

    /// <summary>
    /// Carousels support swiping left/right on touchscreen devices to move between slides.
    /// This can be disabled by setting the <see cref="Touch" /> parameter to <see langword="false" />.
    /// <para>
    /// Default value is <see langword="true" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.0.0")]
    [DefaultValue(true)]
    [Description("Carousels support swiping left/right on touchscreen devices to move between slides. This can be disabled by setting the <b>Touch</b> parameter to <b>false</b>.")]
    [Parameter]
    public bool Touch { get; set; } = true;

    #endregion
}
