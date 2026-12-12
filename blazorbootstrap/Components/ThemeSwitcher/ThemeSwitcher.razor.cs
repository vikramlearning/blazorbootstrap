namespace BlazorBootstrap;

public partial class ThemeSwitcher : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private string chosenTheme = "system";

    /// <summary>The first render's call that registers this switcher with the script; dispose waits for it.</summary>
    private Task? initializeTask;

    private DotNetObjectReference<ThemeSwitcher>? objRef;

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override async ValueTask DisposeAsyncCore(bool disposing)
    {
        if (disposing)
        {
            // A switcher removed while its first-render call is still loading the script waits for that call, so the reference
            // isn't disposed while the call still has to send it (that threw ObjectDisposedException and ended a Server circuit).
            // Then remove it from the script before its reference goes away, so the script no longer calls it.
            if (initializeTask is { } pending)
            {
                try
                {
                    await pending;
                }
                catch (JSException)
                {
                    // The call already failed, and OnAfterRenderAsync reported it.
                }

                await ThemeSwitcherJsInterop.DisposeThemeSwitcherAsync(Id!);
            }

            objRef?.Dispose();
        }

        await base.DisposeAsyncCore(disposing);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            initializeTask = ThemeSwitcherJsInterop.InitializeAsync(objRef, Id!);
            await initializeTask;
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override Task OnInitializedAsync()
    {
        objRef ??= DotNetObjectReference.Create(this);

        return base.OnInitializedAsync();
    }

    /// <summary>
    /// Called by the theme switcher script with the chosen theme (light, dark, or system), so the toggle's accessible name follows it.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Called by the theme switcher script with the chosen theme (light, dark, or system), so the toggle's accessible name follows it.")]
    [JSInvokable]
    public Task OnChosenThemeChangedJS(string chosenTheme)
    {
        this.chosenTheme = chosenTheme;
        StateHasChanged();

        return Task.CompletedTask;
    }

    [JSInvokable]
    public async Task OnThemeChangedJS(string themeName)
    {
        if (OnThemeChanged.HasDelegate)
            await OnThemeChanged.InvokeAsync(themeName);
    }

    internal Task SetAutoTheme() => ThemeSwitcherJsInterop.SetAutoThemeAsync(objRef);

    internal Task SetDarkTheme() => ThemeSwitcherJsInterop.SetDarkThemeAsync(objRef);

    internal Task SetLightTheme() => ThemeSwitcherJsInterop.SetLightThemeAsync(objRef);

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the text of the Auto (system) theme item.
    /// <para>
    /// Default value is 'Auto'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Auto")]
    [Description("Gets or sets the text of the Auto (system) theme item.")]
    [Parameter]
    public string AutoText { get; set; } = "Auto";

    private string autoText => GetText(nameof(AutoText), AutoText, t => t.ThemeSwitcherAutoText);

    protected override string? ClassNames => BuildClassNames(Class, (BootstrapClass.Dropdown, true));

    /// <summary>
    /// Gets or sets the text of the Dark theme item.
    /// <para>
    /// Default value is 'Dark'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Dark")]
    [Description("Gets or sets the text of the Dark theme item.")]
    [Parameter]
    public string DarkText { get; set; } = "Dark";

    private string darkText => GetText(nameof(DarkText), DarkText, t => t.ThemeSwitcherDarkText);

    protected string? DropdownMenuClassNames =>
        BuildClassNames(
            (BootstrapClass.DropdownMenu, true),
            (Position.ToDropdownMenuPositionClass(), true)
        );

    /// <summary>
    /// Gets or sets the text of the Light theme item.
    /// <para>
    /// Default value is 'Light'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Light")]
    [Description("Gets or sets the text of the Light theme item.")]
    [Parameter]
    public string LightText { get; set; } = "Light";

    private string lightText => GetText(nameof(LightText), LightText, t => t.ThemeSwitcherLightText);

    /// <summary>
    /// Fired when the theme is changed.
    /// </summary>
    [AddedVersion("3.2.0")]
    [Description("Fired when the theme is changed.")]
    [Parameter]
    public EventCallback<string> OnThemeChanged { get; set; }

    /// <summary>
    /// Gets or sets the dropdown menu position.
    /// <para>
    /// Default value is <see cref="DropdownMenuPosition.Start" />.
    /// </para>
    /// </summary>
    [AddedVersion("3.2.0")]
    [DefaultValue(DropdownMenuPosition.Start)]
    [Description("Gets or sets the dropdown menu position.")]
    [Parameter]
    public DropdownMenuPosition Position { get; set; } = DropdownMenuPosition.Start;

    [Inject] 
    private ThemeSwitcherJsInterop ThemeSwitcherJsInterop { get; set; } = default!;

    /// <summary>
    /// Gets or sets the accessible-name format of the toggle button. {0} is the text of the chosen theme.
    /// <para>
    /// Default value is 'Toggle theme ({0})'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle theme ({0})")]
    [Description("Gets or sets the accessible-name format of the toggle button. {0} is the text of the chosen theme.")]
    [Parameter]
    public string ToggleAriaLabelFormat { get; set; } = "Toggle theme ({0})";

    private string toggleAriaLabel => FormatText(nameof(ToggleAriaLabelFormat), ToggleAriaLabelFormat, t => t.ThemeSwitcherToggleAriaLabelFormat,
        chosenTheme switch { "light" => lightText, "dark" => darkText, _ => autoText });

    /// <summary>
    /// Gets or sets the visible text of the toggle button on small screens.
    /// <para>
    /// Default value is 'Toggle theme'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle theme")]
    [Description("Gets or sets the visible text of the toggle button on small screens.")]
    [Parameter]
    public string ToggleText { get; set; } = "Toggle theme";

    private string toggleText => GetText(nameof(ToggleText), ToggleText, t => t.ThemeSwitcherToggleText);

    #endregion
}
