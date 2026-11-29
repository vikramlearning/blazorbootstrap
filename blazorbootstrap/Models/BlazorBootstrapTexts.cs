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
    /// Gets the accessible name of the Alert close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the Alert close button.")]
    public virtual string AlertCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the accessible name of the ConfirmDialog close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the ConfirmDialog close button.")]
    public virtual string ConfirmDialogCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the text of the ConfirmDialog No button, used when ConfirmDialogOptions.NoButtonText is not set.
    /// <para>
    /// Default value is 'No'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No")]
    [Description("Text of the ConfirmDialog No button, used when ConfirmDialogOptions.NoButtonText is not set.")]
    public virtual string ConfirmDialogNoButtonText => "No";

    /// <summary>
    /// Gets the text of the ConfirmDialog Yes button, used when ConfirmDialogOptions.YesButtonText is not set.
    /// <para>
    /// Default value is 'Yes'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Yes")]
    [Description("Text of the ConfirmDialog Yes button, used when ConfirmDialogOptions.YesButtonText is not set.")]
    public virtual string ConfirmDialogYesButtonText => "Yes";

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

    /// <summary>
    /// Gets the accessible name of the Offcanvas close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the Offcanvas close button.")]
    public virtual string OffcanvasCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the accessible name of the close button of Toast, SimpleToast, and the toasts that Toasts renders.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the close button of Toast, SimpleToast, and the toasts that Toasts renders.")]
    public virtual string ToastCloseButtonAriaLabel => "Close";

    #endregion
}
