namespace BlazorBootstrap;

public class ModalOption
{
    #region Fields and Constants

    private string? footerButtonText;

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets the footer button text the app set, or <see langword="null" /> when it was not set.
    /// </summary>
    internal string? ExplicitFooterButtonText => footerButtonText;

    /// <summary>
    /// Gets or sets the footer button color.
    /// </summary>
    public ButtonColor FooterButtonColor { get; set; } = ButtonColor.Secondary;

    /// <summary>
    /// Gets or sets the footer button custom CSS class.
    /// </summary>
    public string FooterButtonCSSClass { get; set; } = default!;

    /// <summary>
    /// Gets or sets the footer button text. Default text is `OK`.
    /// When not set, the app-wide <see cref="BlazorBootstrapTexts.ModalOptionFooterButtonText" /> is used.
    /// </summary>
    public string FooterButtonText
    {
        get => footerButtonText ?? BlazorBootstrapTexts.Default.ModalOptionFooterButtonText;
        set => footerButtonText = value;
    }

    /// <summary>
    /// Gets or sets the IsVerticallyCentered.
    /// </summary>
    public bool IsVerticallyCentered { get; set; }

    /// <summary>
    /// Gets or sets the modal message.
    /// </summary>
    public string Message { get; set; } = default!;

    /// <summary>
    /// Shows or hides the footer button. Default value is `true`.
    /// </summary>
    public bool ShowFooterButton { get; set; } = true;

    /// <summary>
    /// Gets or sets the modal size.
    /// </summary>
    public ModalSize Size { get; set; }

    /// <summary>
    /// Gets or sets the modal title.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Gets or sets the modal type. Default value is `ModalType.None`.
    /// </summary>
    public ModalType Type { get; set; } = ModalType.None;

    #endregion
}
