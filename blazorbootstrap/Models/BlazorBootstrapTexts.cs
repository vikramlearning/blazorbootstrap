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

    /// <summary>
    /// Gets the accessible name of the <see cref="Modal" /> header close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the Modal header close button.")]
    public virtual string ModalCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the footer button text of a modal shown through <see cref="ModalService" />, used when <see cref="ModalOption.FooterButtonText" /> is not set.
    /// <para>
    /// Default value is 'OK'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("OK")]
    [Description("Footer button text of a modal shown through ModalService.")]
    public virtual string ModalOptionFooterButtonText => "OK";

    #endregion
}
