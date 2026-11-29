namespace BlazorBootstrap;

/// <summary>
/// Built-in texts of the Blazor Bootstrap components: visible labels, accessible names, and messages.
/// <para>
/// Every member returns its English default. To localize the components for a whole app, derive from this class,
/// override the members you translate (for example by reading your own <c>IStringLocalizer</c>), and register it with
/// <c>AddBlazorBootstrapTexts&lt;TTexts&gt;()</c>. A value set on a component instance always wins over this set.
/// </para>
/// </summary>
[AddedVersion("4.2.0")]
public class BlazorBootstrapTexts
{
    #region Properties, Indexers

    /// <summary>
    /// Gets the English defaults, used when no app-wide set is registered.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the English defaults, used when no app-wide set is registered.")]
    public static BlazorBootstrapTexts Default { get; } = new();

    #endregion
}
