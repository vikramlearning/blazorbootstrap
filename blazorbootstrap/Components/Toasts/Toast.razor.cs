namespace BlazorBootstrap;

public partial class Toast : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private string? customIconName;

    /// <summary>
    /// Set once the toast has been shown through JS interop (only ever in interactive rendering), so disposal releases
    /// its script state, also when it is removed while that first call is in flight. Never set while prerendering,
    /// when JS interop throws.
    /// </summary>
    private bool isShowRequested;

    private DotNetObjectReference<Toast> objRef = default!;

    /// <summary>
    /// Identifies this component's toast element to the script, which keeps it from ShowAsync until dispose. Unlike
    /// <c>Id</c>, it is never shared with another toast, so dispose and hide reach this component's own element.
    /// </summary>
    private readonly string scriptKey = IdUtility.GetNextId();

    /// <summary>
    /// Stops the auto-hide progress-bar loop when the toast is disposed. Only cancelled, never disposed: it has no timer
    /// or linked tokens to release, and the loop may still read its token after disposal (the toast can be disposed
    /// while its first ShowAsync call is in flight).
    /// </summary>
    private readonly CancellationTokenSource progressCancellation = new();

    private ProgressBar toastProgressBar = default!;

    private double toastProgressBarWidth = 100;

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            progressCancellation.Cancel();

            if (isShowRequested)
            {
                // A failure here (the script missing or failing, or ShowAsync called by the app while prerendering) must not
                // escape disposal, where it would end a Server circuit.
                try
                {
                    await SafeInvokeVoidAsync("window.blazorBootstrap.toasts.dispose", Id, scriptKey);
                }
                catch (JSException)
                {
                }
                catch (InvalidOperationException)
                {
                }
            }

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await ShowAsync();

        // Before the progress-bar loop below, which runs for about Delay.
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender && AutoHide && Delay > 0 && !progressCancellation.IsCancellationRequested)
        {
            // A Delay under 100 ms empties the bar on the first tick.
            var decrementWidth = Math.Min((double)10000 / Delay, 100);
            var cancellationToken = progressCancellation.Token;
            using var periodicTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));

            while (true)
            {
                try
                {
                    if (!await periodicTimer.WaitForNextTickAsync(cancellationToken))
                        break;
                }
                catch (OperationCanceledException)
                {
                    // The toast was disposed.
                    break;
                }

                if (toastProgressBarWidth == 0)
                    break;

                if (toastProgressBarWidth - decrementWidth < 0)
                    toastProgressBarWidth = 0;
                else
                    toastProgressBarWidth -= decrementWidth;

                StateHasChanged();
            }
        }
    }

    protected override async Task OnInitializedAsync()
    {
        objRef ??= DotNetObjectReference.Create(this);

        customIconName = ToastMessage.CustomIconName;

        await base.OnInitializedAsync();
    }

    [JSInvokable]
    public async Task bsHiddenToast() => await Hidden.InvokeAsync(new ToastEventArgs(ToastMessage.Id, Id!));

    [JSInvokable]
    public async Task bsHideToast() => await Hiding.InvokeAsync(new ToastEventArgs(ToastMessage.Id, Id!));

    [JSInvokable]
    public async Task bsShownToast() => await Shown.InvokeAsync(new ToastEventArgs(ToastMessage.Id, Id!));

    [JSInvokable]
    public async Task bsShowToast() => await Showing.InvokeAsync(new ToastEventArgs(ToastMessage.Id, Id!));

    /// <summary>
    /// Hides an element’s toast.
    /// </summary>
    public async Task HideAsync() => await SafeInvokeVoidAsync("window.blazorBootstrap.toasts.hide", Id, scriptKey);

    /// <summary>
    /// Reveals an element’s toast.
    /// </summary>
    public async Task ShowAsync()
    {
        isShowRequested = true;
        await SafeInvokeVoidAsync("window.blazorBootstrap.toasts.show", Id, AutoHide, Delay, objRef, scriptKey);
    }

    private string GetIconClass() =>
        ToastMessage.Type switch
        {
            ToastType.Primary => TextColor.Primary.ToTextColorClass(),
            ToastType.Secondary => TextColor.Secondary.ToTextColorClass(),
            ToastType.Success => TextColor.Success.ToTextColorClass(),
            ToastType.Danger => TextColor.Danger.ToTextColorClass(),
            ToastType.Warning => TextColor.Warning.ToTextColorClass(),
            ToastType.Info => TextColor.Info.ToTextColorClass(),
            ToastType.Light => TextColor.Light.ToTextColorClass(),
            ToastType.Dark => TextColor.Dark.ToTextColorClass(),
            _ => ""
        };

    private ProgressColor GetProgressColor() =>
        ToastMessage.Type switch
        {
            ToastType.Primary => ProgressColor.Primary,
            ToastType.Secondary => ProgressColor.Secondary,
            ToastType.Success => ProgressColor.Success,
            ToastType.Danger => ProgressColor.Danger,
            ToastType.Warning => ProgressColor.Warning,
            ToastType.Info => ProgressColor.Info,
            ToastType.Dark => ProgressColor.Dark,
            _ => ProgressColor.Primary
        };

    private IconName GetToastIconName() =>
        string.IsNullOrWhiteSpace(ToastMessage.CustomIconName)
        && ToastMessage.IconName != IconName.None
            ? ToastMessage.IconName
            : ToastMessage.Type switch
              {
                  ToastType.Primary => IconName.LightbulbFill,
                  ToastType.Secondary => IconName.ExclamationTriangleFill,
                  ToastType.Success => IconName.CheckCircleFill,
                  ToastType.Danger => IconName.Fire,
                  ToastType.Warning => IconName.ExclamationTriangleFill,
                  ToastType.Info => IconName.InfoCircleFill,
                  ToastType.Light => IconName.ExclamationTriangleFill,
                  ToastType.Dark => IconName.ExclamationTriangleFill,
                  _ => IconName.BellFill
              };

    #endregion

    #region Properties, Indexers

    protected override string? ClassNames =>
        BuildClassNames(Class, (BootstrapClass.Toast, true));

    /// <summary>
    /// Gets or sets the auto hide state.
    /// <para>
    /// Default value is <see langword="false"/>.
    /// </para>
    /// </summary>
    [Parameter]
    public bool AutoHide { get; set; }

    /// <summary>
    /// Gets or sets the accessible name of the close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Gets or sets the accessible name of the close button.")]
    [Parameter]
    public string CloseButtonAriaLabel { get; set; } = "Close";

    private string closeButtonAriaLabel => GetText(nameof(CloseButtonAriaLabel), CloseButtonAriaLabel, t => t.ToastCloseButtonAriaLabel);

    /// <summary>
    /// Gets or sets the delay in milliseconds before hiding the toast.
    /// <para>
    /// Default value is 5000.
    /// </para>
    /// </summary>
    [Parameter]
    public int Delay { get; set; } = 5000;

    /// <summary>
    /// This event is fired when the toast has finished being hidden from the user.
    /// </summary>
    [Parameter]
    public EventCallback<ToastEventArgs> Hidden { get; set; }

    /// <summary>
    /// This event is fired immediately when the hide instance method has been called.
    /// </summary>
    [Parameter]
    public EventCallback<ToastEventArgs> Hiding { get; set; }

    private string iconClass => $"{GetIconClass()} me-2".Trim();

    private IconName iconName => GetToastIconName();

    private ProgressColor progressColor => GetProgressColor();

    /// <summary>
    /// If <see langword="true" />, shows the close button.
    /// <para>
    /// Default value is <see langword="true"/>.
    /// </para>
    /// </summary>
    [Parameter]
    public bool ShowCloseButton { get; set; } = true;

    /// <summary>
    /// This event fires immediately when the show instance method is called.
    /// </summary>
    [Parameter]
    public EventCallback<ToastEventArgs> Showing { get; set; }

    /// <summary>
    /// This event is fired when the toast has been made visible to the user.
    /// </summary>
    [Parameter]
    public EventCallback<ToastEventArgs> Shown { get; set; }

    /// <summary>
    /// Gets or sets the toast message.
    /// <para>
    /// Default value is <see langword="null"/>.
    /// </para>
    /// </summary>
    [Parameter]
    public ToastMessage ToastMessage { get; set; } = default!;

    #endregion
}
