namespace BlazorBootstrap;

public class ThemeSwitcherJsInterop : JsInteropBase
{
    #region Constructors

    public ThemeSwitcherJsInterop(IJSRuntime jsRuntime)
        : base(jsRuntime, "./_content/Blazor.Bootstrap/blazor.bootstrap.theme-switcher.js")
    {
    }

    #endregion

    #region Methods

    /// <summary>Removes a disposed ThemeSwitcher from the script, so the script no longer calls it.</summary>
    [AddedVersion("4.2.0")]
    [Description("Removes a disposed ThemeSwitcher from the script, so the script no longer calls it.")]
    public async Task DisposeThemeSwitcherAsync(string elementId)
    {
        await SafeInvokeVoidAsync("disposeTheme", elementId);
    }

    /// <summary>Applies the saved theme and registers the switcher under its <see cref="BlazorBootstrapComponentBase.Id" />, so it can be removed when disposed.</summary>
    public async Task InitializeAsync(DotNetObjectReference<ThemeSwitcher>? objRef)
    {
        // A disposed reference has no Value; it is passed on as before, so the call behaves as it did without an id.
        string? elementId;
        try
        {
            elementId = objRef?.Value?.Id;
        }
        catch (ObjectDisposedException)
        {
            elementId = null;
        }

        await InitializeAsync(objRef, elementId!);
    }

    /// <summary>Applies the saved theme and registers the switcher under its element id, so it can be removed when disposed.</summary>
    [AddedVersion("4.2.0")]
    [Description("Applies the saved theme and registers the switcher under its element id, so it can be removed when disposed.")]
    public async Task InitializeAsync(DotNetObjectReference<ThemeSwitcher>? objRef, string elementId)
    {
        await SafeInvokeVoidAsync("initializeTheme", objRef, elementId);
    }

    internal Task SetAutoThemeAsync(DotNetObjectReference<ThemeSwitcher>? objRef) => SetThemeAsync(objRef, "system");

    internal Task SetDarkThemeAsync(DotNetObjectReference<ThemeSwitcher>? objRef) => SetThemeAsync(objRef, "dark");

    internal Task SetLightThemeAsync(DotNetObjectReference<ThemeSwitcher>? objRef) => SetThemeAsync(objRef, "light");

    internal async Task SetThemeAsync(DotNetObjectReference<ThemeSwitcher>? objRef, string themeName)
    {
        await SafeInvokeVoidAsync("setTheme", objRef, themeName);
    }

    #endregion
}
