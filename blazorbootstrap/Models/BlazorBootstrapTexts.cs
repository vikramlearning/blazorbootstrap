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
    /// Gets the accessible name of the Breadcrumb navigation landmark.
    /// <para>
    /// Default value is 'breadcrumb'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("breadcrumb")]
    [Description("Accessible name of the Breadcrumb navigation landmark.")]
    public virtual string BreadcrumbAriaLabel => "breadcrumb";

    /// <summary>
    /// Gets the accessible-name format of a Carousel indicator button whose item has no Label; {0} is the 1-based slide number.
    /// <para>
    /// Default value is 'Slide {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Slide {0}")]
    [Description("Accessible-name format of a Carousel indicator button whose item has no Label; {0} is the 1-based slide number.")]
    public virtual string CarouselIndicatorAriaLabelFormat => "Slide {0}";

    /// <summary>
    /// Gets the screen-reader text of the Carousel next control.
    /// <para>
    /// Default value is 'Next'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next")]
    [Description("Screen-reader text of the Carousel next control.")]
    public virtual string CarouselNextButtonText => "Next";

    /// <summary>
    /// Gets the screen-reader text of the Carousel previous control.
    /// <para>
    /// Default value is 'Previous'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous")]
    [Description("Screen-reader text of the Carousel previous control.")]
    public virtual string CarouselPreviousButtonText => "Previous";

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
    /// Gets the accessible name of the selected-files list of FileInput and DragAndDropFileInput.
    /// <para>
    /// Default value is 'Selected files'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Selected files")]
    [Description("Accessible name of the selected-files list of FileInput and DragAndDropFileInput.")]
    public virtual string FileInputSelectedFilesAriaLabel => "Selected files";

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
    /// Gets the text of the Pagination first link, and its accessible name when it shows an icon.
    /// <para>
    /// Default value is 'First'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("First")]
    [Description("Text of the Pagination first link, and its accessible name when it shows an icon.")]
    public virtual string PaginationFirstLinkText => "First";

    /// <summary>
    /// Gets the text of the Pagination last link, and its accessible name when it shows an icon.
    /// <para>
    /// Default value is 'Last'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Last")]
    [Description("Text of the Pagination last link, and its accessible name when it shows an icon.")]
    public virtual string PaginationLastLinkText => "Last";

    /// <summary>
    /// Gets the accessible name of the Pagination navigation landmark.
    /// <para>
    /// Default value is 'Pagination links'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Pagination links")]
    [Description("Accessible name of the Pagination navigation landmark.")]
    public virtual string PaginationNavigationAriaLabel => "Pagination links";

    /// <summary>
    /// Gets the text of the Pagination next link, and its accessible name when it shows an icon.
    /// <para>
    /// Default value is 'Next'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next")]
    [Description("Text of the Pagination next link, and its accessible name when it shows an icon.")]
    public virtual string PaginationNextLinkText => "Next";

    /// <summary>
    /// Gets the accessible name of the Pagination link to the next set of pages.
    /// <para>
    /// Default value is 'Next pages'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next pages")]
    [Description("Accessible name of the Pagination link to the next set of pages.")]
    public virtual string PaginationNextPagesLinkText => "Next pages";

    /// <summary>
    /// Gets the text of the Pagination previous link, and its accessible name when it shows an icon.
    /// <para>
    /// Default value is 'Previous'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous")]
    [Description("Text of the Pagination previous link, and its accessible name when it shows an icon.")]
    public virtual string PaginationPreviousLinkText => "Previous";

    /// <summary>
    /// Gets the accessible name of the Pagination link to the previous set of pages.
    /// <para>
    /// Default value is 'Previous pages'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous pages")]
    [Description("Accessible name of the Pagination link to the previous set of pages.")]
    public virtual string PaginationPreviousPagesLinkText => "Previous pages";

    /// <summary>
    /// Gets the title and accessible name of the Sidebar2 toggle button on small screens.
    /// <para>
    /// Default value is 'Navigation menu'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Navigation menu")]
    [Description("Title and accessible name of the Sidebar2 toggle button on small screens.")]
    public virtual string Sidebar2TogglerTitle => "Navigation menu";

    /// <summary>
    /// Gets the title and accessible name of the Sidebar toggle button on small screens.
    /// <para>
    /// Default value is 'Navigation menu'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Navigation menu")]
    [Description("Title and accessible name of the Sidebar toggle button on small screens.")]
    public virtual string SidebarTogglerTitle => "Navigation menu";

    /// <summary>
    /// Gets the text of the ThemeSwitcher Auto (system) theme item.
    /// <para>
    /// Default value is 'Auto'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Auto")]
    [Description("Text of the ThemeSwitcher Auto (system) theme item.")]
    public virtual string ThemeSwitcherAutoText => "Auto";

    /// <summary>
    /// Gets the text of the ThemeSwitcher Dark theme item.
    /// <para>
    /// Default value is 'Dark'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Dark")]
    [Description("Text of the ThemeSwitcher Dark theme item.")]
    public virtual string ThemeSwitcherDarkText => "Dark";

    /// <summary>
    /// Gets the text of the ThemeSwitcher Light theme item.
    /// <para>
    /// Default value is 'Light'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Light")]
    [Description("Text of the ThemeSwitcher Light theme item.")]
    public virtual string ThemeSwitcherLightText => "Light";

    /// <summary>
    /// Gets the accessible-name format of the ThemeSwitcher toggle button; {0} is the text of the chosen theme.
    /// <para>
    /// Default value is 'Toggle theme ({0})'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle theme ({0})")]
    [Description("Accessible-name format of the ThemeSwitcher toggle button; {0} is the text of the chosen theme.")]
    public virtual string ThemeSwitcherToggleAriaLabelFormat => "Toggle theme ({0})";

    /// <summary>
    /// Gets the visible text of the ThemeSwitcher toggle button on small screens.
    /// <para>
    /// Default value is 'Toggle theme'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle theme")]
    [Description("Visible text of the ThemeSwitcher toggle button on small screens.")]
    public virtual string ThemeSwitcherToggleText => "Toggle theme";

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
