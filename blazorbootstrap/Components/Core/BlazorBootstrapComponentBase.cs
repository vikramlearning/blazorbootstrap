namespace BlazorBootstrap;

public abstract class BlazorBootstrapComponentBase : ComponentBase, IDisposable, IAsyncDisposable
{
    #region Fields and Constants

    private bool isAsyncDisposed;

    private bool isDisposed;

    private bool isJsRuntimeAvailable = true;

    // The [DefaultValue] of each text parameter, by component type and parameter name (see GetParameterDefault).
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(Type Type, string Name), (bool Found, string? Value)> parameterDefaults = new();

    // Blazor matches parameter names case-insensitively.
    private readonly HashSet<string> suppliedParameterNames = new(StringComparer.OrdinalIgnoreCase);

    private BlazorBootstrapTexts? texts;

    internal Queue<Func<Task>> queuedTasks = new();

    #endregion

    #region Methods

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        // Remember which parameters the parent supplied in this render, so built-in texts can tell
        // an explicit value from the English default (rules.md: Localizable user-facing text).
        suppliedParameterNames.Clear();

        foreach (var parameter in parameters)
            suppliedParameterNames.Add(parameter.Name);

        return base.SetParametersAsync(parameters);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // process queued tasks
        while (queuedTasks.TryDequeue(out var taskToExecute))
            await taskToExecute.Invoke();

        IsRenderComplete = true;
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        Id ??= IdUtility.GetNextId();
    }

    protected async Task SafeInvokeVoidAsync(string identifier, params object?[] args)
    {
        if (!isJsRuntimeAvailable)
            return;

        try
        {
            await JSRuntime.InvokeVoidAsync(identifier, args);
        }
        catch (TaskCanceledException)
        {
            // Component/DOM likely got removed (navigation, conditional render, etc.)
            // Treat as benign for focus/value updates; do not mark JS runtime as unavailable.
        }
        catch (JSDisconnectedException)
        {
            // JS runtime no longer available (more common on Server, but safe here too).
            isJsRuntimeAvailable = false;
        }
    }

    /// <summary>
    /// Invokes a JS function that returns a value. When the call is cancelled or the JS runtime has disconnected,
    /// returns <paramref name="fallback" /> instead of throwing, like <see cref="SafeInvokeVoidAsync" />.
    /// </summary>
    private protected async Task<T> SafeInvokeAsync<T>(string identifier, T fallback, params object?[] args)
    {
        if (!isJsRuntimeAvailable)
            return fallback;

        try
        {
            return await JSRuntime.InvokeAsync<T>(identifier, args);
        }
        catch (TaskCanceledException)
        {
            return fallback;
        }
        catch (JSDisconnectedException)
        {
            isJsRuntimeAvailable = false;
            return fallback;
        }
    }

    /// <summary>
    /// Resolves a built-in format text from an options object like <see cref="GetText(string?, Func{BlazorBootstrapTexts, string?})" />
    /// and formats it with the current culture. A malformed format falls back to the app-wide format, then to English.
    /// </summary>
    private protected string FormatText(string? explicitValue, Func<BlazorBootstrapTexts, string?> appText, params object?[] args) =>
        FormatTextCore(CultureInfo.CurrentCulture, GetText(explicitValue, appText), appText, args);

    /// <summary>
    /// Resolves a built-in format text like <see cref="GetText(string, string?, Func{BlazorBootstrapTexts, string?})" />
    /// and formats it with the current culture. A malformed format falls back to the app-wide format, then to English.
    /// </summary>
    private protected string FormatText(string parameterName, string? parameterValue, Func<BlazorBootstrapTexts, string?> appText, params object?[] args) =>
        FormatText(CultureInfo.CurrentCulture, parameterName, parameterValue, appText, args);

    /// <summary>
    /// Resolves a built-in format text like <see cref="GetText(string, string?, Func{BlazorBootstrapTexts, string?})" />
    /// and formats it with <paramref name="provider" />, for a component with its own culture.
    /// A malformed format falls back to the app-wide format, then to English.
    /// </summary>
    private protected string FormatText(IFormatProvider provider, string parameterName, string? parameterValue, Func<BlazorBootstrapTexts, string?> appText, params object?[] args) =>
        FormatTextCore(provider, GetText(parameterName, parameterValue, appText), appText, args);

    /// <summary>
    /// Resolves a built-in text from an options object: the explicit value when it is not blank,
    /// then the app-wide <see cref="BlazorBootstrapTexts" />, then the English default.
    /// </summary>
    private protected string GetText(string? explicitValue, Func<BlazorBootstrapTexts, string?> appText)
    {
        if (!string.IsNullOrWhiteSpace(explicitValue))
            return explicitValue!;

        var appValue = appText(Texts);

        if (!string.IsNullOrWhiteSpace(appValue))
            return appValue!;

        return appText(BlazorBootstrapTexts.Default) ?? string.Empty;
    }

    /// <summary>
    /// Resolves a built-in text: the parameter value when it is not blank and was either supplied by the parent
    /// or set in code to something other than the English default, then the app-wide <see cref="BlazorBootstrapTexts" />,
    /// then the English default.
    /// </summary>
    private protected string GetText(string parameterName, string? parameterValue, Func<BlazorBootstrapTexts, string?> appText)
    {
        if (!string.IsNullOrWhiteSpace(parameterValue)
            && (suppliedParameterNames.Contains(parameterName)
                || !string.Equals(parameterValue, GetParameterDefault(parameterName, appText), StringComparison.Ordinal)))
            return parameterValue!;

        return GetText(null, appText);
    }

    /// <summary>
    /// Gets whether the parent supplied <paramref name="parameterName" /> in the latest parameter set, so a component can
    /// tell a value set on it from its default.
    /// </summary>
    private protected bool IsParameterSupplied(string parameterName) => suppliedParameterNames.Contains(parameterName);

    private string FormatTextCore(IFormatProvider provider, string format, Func<BlazorBootstrapTexts, string?> appText, object?[] args)
    {
        if (TryFormat(provider, format, args, out var text))
            return text;

        // A malformed instance format falls back to the app-wide format first, so the text keeps the app's language.
        var appFormat = appText(Texts);
        if (!string.IsNullOrWhiteSpace(appFormat) && appFormat != format && TryFormat(provider, appFormat!, args, out text))
            return text;

        var englishFormat = appText(BlazorBootstrapTexts.Default) ?? string.Empty;

        return TryFormat(provider, englishFormat, args, out text) ? text : englishFormat;
    }

    /// <summary>
    /// Gets the English default of a text parameter from its <see cref="DefaultValueAttribute" />, so a value set in code
    /// is compared with the parameter's own default rather than with the app-wide member's (they can drift apart);
    /// without the attribute, the member's English default is used.
    /// </summary>
    private string? GetParameterDefault(string parameterName, Func<BlazorBootstrapTexts, string?> appText)
    {
        var (found, value) = parameterDefaults.GetOrAdd((GetType(), parameterName), static key =>
        {
            var property = key.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault(p => p.Name == key.Name);
            var attribute = property?.GetCustomAttribute<DefaultValueAttribute>();

            return attribute is null ? (false, null) : (true, attribute.Value as string);
        });

        return found ? value : appText(BlazorBootstrapTexts.Default);
    }

    private static bool TryFormat(IFormatProvider provider, string format, object?[] args, out string text)
    {
        try
        {
            text = string.Format(provider, format, args);
            return true;
        }
        catch (FormatException)
        {
            text = string.Empty;
            return false;
        }
    }

    public static string BuildClassNames(params (string? cssClass, bool when)[] cssClassList)
    {
        var list = new HashSet<string>();

        if (cssClassList is not null && cssClassList.Any())
            foreach (var (cssClass, when) in cssClassList)
            {
                if (!string.IsNullOrWhiteSpace(cssClass) && when)
                    list.Add(cssClass);
            }

        if (list.Any())
            return string.Join(" ", list);
        else
            return string.Empty;
    }

    public static string BuildClassNames(string? userDefinedCssClass, params (string? cssClass, bool when)[] cssClassList)
    {
        var list = new HashSet<string>();

        if (cssClassList is not null && cssClassList.Any())
            foreach (var (cssClass, when) in cssClassList)
            {
                if (!string.IsNullOrWhiteSpace(cssClass) && when)
                    list.Add(cssClass);
            }

        if (!string.IsNullOrWhiteSpace(userDefinedCssClass))
            list.Add(userDefinedCssClass.Trim());

        if (list.Any())
            return string.Join(" ", list);
        else
            return string.Empty;
    }

    public static string BuildStyleNames(string? userDefinedCssStyle, params (string? cssStyle, bool when)[] cssStyleList)
    {
        var list = new HashSet<string>();

        if (cssStyleList is not null && cssStyleList.Any())
            foreach (var (cssStyle, when) in cssStyleList)
            {
                if (!string.IsNullOrWhiteSpace(cssStyle) && when)
                    list.Add(cssStyle);
            }

        if (!string.IsNullOrWhiteSpace(userDefinedCssStyle))
            list.Add(userDefinedCssStyle.Trim());

        if (list.Any())
            return string.Join(';', list);
        else
            return string.Empty;
    }

    /// <inheritdoc />
    /// <see href="https://learn.microsoft.com/en-us/dotnet/api/system.idisposable?view=net-8.0" />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    /// <see href="https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/implementing-disposeasync#implement-both-dispose-and-async-dispose-patterns" />
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore(true).ConfigureAwait(false);

        Dispose(false);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!isDisposed)
        {
            if (disposing)
            {
                // cleanup
            }

            isDisposed = true;
        }
    }

    protected virtual ValueTask DisposeAsyncCore(bool disposing)
    {
        if (!isAsyncDisposed)
        {
            if (disposing)
            {
                // cleanup
            }

            isAsyncDisposed = true;
        }

        return ValueTask.CompletedTask;
    }

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets additional attributes that will be applied to the component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("1.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets additional attributes that will be applied to the component.")]
    [ParameterTypeName("Dictionary<string, object>")]
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    /// Gets or sets the CSS class name(s) to apply to the component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("1.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the CSS class name(s) to apply to the component.")]
    [ParameterTypeName("string?")]
    [Parameter]
    public string? Class { get; set; }

    protected virtual string? ClassNames => Class;

    /// <summary>
    /// Gets or sets the associated <see cref="ElementReference" />.
    /// <para>
    /// May be <see langword="null" />, if accessed before the component is rendered.
    /// </para>
    /// </summary>
    [DisallowNull]
    public ElementReference Element { get; set; }

    /// <summary>
    /// Gets or sets the ID. If not set, a unique ID will be generated.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("1.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the ID. If not set, a unique ID will be generated.")]
    [ParameterTypeName("string?")]
    [Parameter] 
    public string? Id { get; set; }

    protected bool IsRenderComplete { get; private set; }

    protected bool IsJsRuntimeAvailable => isJsRuntimeAvailable;

    [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;

    [Inject] private IServiceProvider ServiceProvider { get; set; } = default!;

    /// <summary>
    /// Gets or sets the CSS style string that defines the inline styles for the component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("1.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the CSS style string that defines the inline styles for the component.")]
    [ParameterTypeName("string?")]
    [Parameter]
    public string? Style { get; set; }

    protected virtual string? StyleNames => Style;

    /// <summary>
    /// Gets the app-wide texts registered in DI, or the English defaults when none are registered.
    /// </summary>
    private protected BlazorBootstrapTexts Texts =>
        texts ??= ServiceProvider?.GetService(typeof(BlazorBootstrapTexts)) as BlazorBootstrapTexts ?? BlazorBootstrapTexts.Default;

    #endregion

    #region Other

    ~BlazorBootstrapComponentBase()
    {
        Dispose(false);
    }

    #endregion
}
