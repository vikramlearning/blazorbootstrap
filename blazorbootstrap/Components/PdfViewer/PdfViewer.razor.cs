namespace BlazorBootstrap;

public partial class PdfViewer : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private int defaultZoomLevel = 8;

    private int maxZoomLevel = 17;

    private int minZoomLevel = 1;

    private DotNetObjectReference<PdfViewer>? objRef;

    private Orientation? oldOrientation;

    private int pageNumber = 0;

    private int pagesCount = 0;

    private double rotation = 0;

    private double scale = 1.0;
    private int zoomLevel = 8;

    private string zoomPercentage = "100%";

    #endregion

    #region Methods

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await PdfViewerJsInterop!.InitializeAsync(objRef!, Id!, scale, rotation, Url!, Password!, passwordPromptText, incorrectPasswordPromptText);

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override async Task OnInitializedAsync()
    {
        objRef ??= DotNetObjectReference.Create(this);

        rotation = Orientation == Orientation.Portrait ? 0 : -90;

        await base.OnInitializedAsync();
    }

    protected override async Task OnParametersSetAsync()
    {
        if (IsRenderComplete)
            if (!Orientation.Equals(oldOrientation))
            {
                oldOrientation = Orientation;
                rotation = Orientation == Orientation.Portrait ? 0 : -90;
                await PdfViewerJsInterop!.RotateAsync(objRef!, Id!, rotation);
            }

        await base.OnParametersSetAsync();
    }

    /// <summary>
    /// Asynchronously sets the zoom level of the PDF viewer to the specified percentage.
    /// </summary>
    /// <remarks>The zoom percentage is converted to a scale factor for rendering the PDF document. Ensure
    /// that the provided zoom percentage is within valid bounds to avoid unexpected display behavior.</remarks>
    /// <param name="zoomPercentage">The desired zoom percentage to apply to the PDF viewer. Must be a valid value defined by the
    /// PdfViewerZoomPercentage enumeration.</param>
    /// <returns>A task that represents the asynchronous operation of updating the zoom level.</returns>
    [AddedVersion("4.0.0")]
    [Description("Asynchronously sets the zoom level of the PDF viewer to the specified percentage.")]
    public async Task SetZoomPercentageAsync(PdfViewerZoomPercentage zoomPercentage)
    {
        zoomLevel = (int)zoomPercentage;
        var zp = GetZoomPercentage(zoomLevel);
        this.zoomPercentage = $"{zp}%";
        scale = 0.01 * zp;
        await PdfViewerJsInterop!.ZoomInOutAsync(objRef!, Id!, scale);
    }

    [JSInvokable]
    public void DocumentLoaded(PdfViewerModel pdfViewerModel)
    {
        if (pdfViewerModel is null) return;

        pageNumber = pdfViewerModel.PageNumber;
        pagesCount = pdfViewerModel.PagesCount;

        StateHasChanged();

        if (OnDocumentLoaded.HasDelegate)
            OnDocumentLoaded.InvokeAsync(new PdfViewerEventArgs(pageNumber, pagesCount));
    }

    [JSInvokable]
    public void DocumentLoadError(string errorMessage)
    {
        if(string.IsNullOrEmpty(errorMessage)) return;

        if (OnDocumentLoadError.HasDelegate)
            OnDocumentLoadError.InvokeAsync(errorMessage);
    }

    [JSInvokable]
    public void SetPdfViewerMetaData(PdfViewerModel pdfViewerModel)
    {
        if (pdfViewerModel is null) return;

        pageNumber = pdfViewerModel.PageNumber;
        pagesCount = pdfViewerModel.PagesCount;

        if (OnPageChanged.HasDelegate)
            OnPageChanged.InvokeAsync(new PdfViewerEventArgs(pageNumber, pagesCount));
    }

    private async Task DownloadPdf()
    {
        await PdfViewerJsInterop!.DownloadPdfAsync(objRef!, Id!, Url!);
    }

    private async Task FirstPageAsync() => await PdfViewerJsInterop!.FirstPageAsync(objRef!, Id!);

    private int GetZoomPercentage(int zoomLevel) =>
        zoomLevel switch
        {
            1 => 25,
            2 => 33,
            3 => 50,
            4 => 67,
            5 => 75,
            6 => 80,
            7 => 90,
            8 => 100,
            9 => 110,
            10 => 125,
            11 => 150,
            12 => 175,
            13 => 200,
            14 => 250,
            15 => 300,
            16 => 400,
            17 => 500,
            _ => 100
        };

    private async Task LastPageAsync() => await PdfViewerJsInterop!.LastPageAsync(objRef!, Id!);

    private async Task NextPageAsync() => await PdfViewerJsInterop!.NextPageAsync(objRef!, Id!);

    private async Task PageNumberChangedAsync(int value)
    {
        if (value < 1 || value > pagesCount)
            pageNumber = 1;
        else
            pageNumber = value;

        await PdfViewerJsInterop!.GotoPageAsync(objRef!, Id!, pageNumber);
    }

    private async Task PreviousPageAsync() => await PdfViewerJsInterop!.PreviousPageAsync(objRef!, Id!);

    private async Task PrintAsync() => await PdfViewerJsInterop!.PrintAsync(objRef!, Id!, Url!);

    private async Task ResetZoomAsync()
    {
        zoomLevel = defaultZoomLevel;
        var zp = GetZoomPercentage(defaultZoomLevel);
        zoomPercentage = $"{zp}%";
        scale = 0.01 * zp;
        await PdfViewerJsInterop!.ZoomInOutAsync(objRef!, Id!, scale);
    }

    private async Task RotateClockwiseAsync()
    {
        rotation += 90;
        rotation = rotation.Equals(360) ? 0 : rotation;
        await PdfViewerJsInterop!.RotateAsync(objRef!, Id!, rotation);

        // Orientation
        SetOrientation();
    }

    private async Task RotateCounterclockwiseAsync()
    {
        rotation -= 90;
        rotation = rotation.Equals(-360) ? 0 : rotation;
        await PdfViewerJsInterop!.RotateAsync(objRef!, Id!, rotation);

        // Orientation
        SetOrientation();
    }

    private void SetOrientation()
    {
        if (rotation == 0)
            oldOrientation = Orientation = Orientation.Portrait;
        else if (rotation == -90)
            oldOrientation = Orientation = Orientation.Landscape;
    }

    private async Task SwitchOrientationAsync()
    {
        oldOrientation = Orientation;
        Orientation = Orientation == Orientation.Portrait ? Orientation.Landscape : Orientation.Portrait;
        rotation = Orientation == Orientation.Portrait ? 0 : -90;
        await PdfViewerJsInterop!.RotateAsync(objRef!, Id!, rotation);
    }

    private async Task ZoomInAsync()
    {
        if (zoomLevel == maxZoomLevel)
            return;

        zoomLevel += 1;
        var zp = GetZoomPercentage(zoomLevel);
        zoomPercentage = $"{zp}%";
        scale = 0.01 * zp;
        await PdfViewerJsInterop!.ZoomInOutAsync(objRef!, Id!, scale);
    }

    private async Task ZoomOutAsync()
    {
        if (zoomLevel == minZoomLevel)
            return;

        zoomLevel -= 1;
        var zp = GetZoomPercentage(zoomLevel);
        zoomPercentage = $"{zp}%";
        scale = 0.01 * zp;
        await PdfViewerJsInterop!.ZoomInOutAsync(objRef!, Id!, scale);
    }

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the accessible name and tooltip of the toolbar button that opens the menu of more actions.
    /// <para>
    /// Default value is 'More actions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.1.0")]
    [DefaultValue("More actions")]
    [Description("Gets or sets the accessible name and tooltip of the toolbar button that opens the menu of more actions.")]
    [Parameter]
    public string MoreActionsText { get; set; } = "More actions";

    private string moreActionsText => GetText(nameof(MoreActionsText), MoreActionsText, t => t.PdfViewerMoreActionsText);

    /// <summary>
    /// This event fires immediately after the PDF document is loaded.
    /// </summary>
    [AddedVersion("1.0.0")]
    [Description("This event fires immediately after the PDF document is loaded.")]
    [Parameter]
    public EventCallback<PdfViewerEventArgs> OnDocumentLoaded { get; set; }

    /// <summary>
    /// This event fires if there is an error loading the PDF document.
    /// </summary>
    [AddedVersion("1.11.0")]
    [Description("This event fires if there is an error loading the PDF document.")]
    [Parameter]
    public EventCallback<string> OnDocumentLoadError { get; set; }

    /// <summary>
    /// This event fires immediately after the page is changed.
    /// </summary>
    [AddedVersion("1.11.0")]
    [Description("This event fires immediately after the page is changed.")]
    [Parameter]
    public EventCallback<PdfViewerEventArgs> OnPageChanged { get; set; }

    /// <summary>
    /// Gets or sets the preferred orientation for the PDF viewer.
    /// <para>
    /// Default value is <see cref="Orientation.Portrait" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(Orientation.Portrait)]
    [Description("Gets or sets the preferred orientation for the PDF viewer.")]
    [Parameter]
    public Orientation Orientation { get; set; } = Orientation.Portrait;

    /// <summary>
    /// Gets or sets the password used for the PDF document if it is password-protected.
    /// <para>
    /// Default value is <see langword="null"/>.
    /// </para>
    /// </summary>
    [AddedVersion("3.5.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the password used for the PDF document if it is password-protected.")]
    [Parameter]
    public string? Password { get; set; }

    /// <summary>
    /// Provides JavaScript interop functionality for the PDF viewer.
    /// </summary>
    [Inject]
    private PdfViewerJsInterop? PdfViewerJsInterop { get; set; }

    /// <summary>
    /// Gets or sets the URL of the PDF document to be displayed.
    /// PDF Viewer component supports base64 string as a URL.
    /// <para>
    /// Default value is <see langword="null"/>.
    /// </para>
    /// </summary>
    [AddedVersion("1.11.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the URL of the PDF document to be displayed. PDF Viewer component supports <b>base64 string</b> as a URL.")]
    [Parameter]
    public string? Url { get; set; }

    /// <summary>
    /// Gets or sets the tooltip of the previous page button.
    /// <para>
    /// Default value is 'Previous Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous Page")]
    [Description("Gets or sets the tooltip of the previous page button.")]
    [Parameter]
    public string PreviousPageTitle { get; set; } = "Previous Page";

    private string previousPageTitle => GetText(nameof(PreviousPageTitle), PreviousPageTitle, t => t.PdfViewerPreviousPageTitle);

    /// <summary>
    /// Gets or sets the tooltip of the next page button.
    /// <para>
    /// Default value is 'Next Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next Page")]
    [Description("Gets or sets the tooltip of the next page button.")]
    [Parameter]
    public string NextPageTitle { get; set; } = "Next Page";

    private string nextPageTitle => GetText(nameof(NextPageTitle), NextPageTitle, t => t.PdfViewerNextPageTitle);

    /// <summary>
    /// Gets or sets the placeholder of the page number field.
    /// <para>
    /// Default value is 'Enter page number'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter page number")]
    [Description("Gets or sets the placeholder of the page number field.")]
    [Parameter]
    public string PageNumberPlaceholder { get; set; } = "Enter page number";

    private string pageNumberPlaceholder => GetText(nameof(PageNumberPlaceholder), PageNumberPlaceholder, t => t.PdfViewerPageNumberPlaceholder);

    /// <summary>
    /// Gets or sets the format of the page count next to the page number field. {0} is the page count.
    /// <para>
    /// Default value is 'of {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("of {0}")]
    [Description("Gets or sets the format of the page count next to the page number field. {0} is the page count.")]
    [Parameter]
    public string PageCountTextFormat { get; set; } = "of {0}";

    /// <summary>
    /// Gets or sets the tooltip of the zoom out button.
    /// <para>
    /// Default value is 'Zoom Out'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom Out")]
    [Description("Gets or sets the tooltip of the zoom out button.")]
    [Parameter]
    public string ZoomOutTitle { get; set; } = "Zoom Out";

    private string zoomOutTitle => GetText(nameof(ZoomOutTitle), ZoomOutTitle, t => t.PdfViewerZoomOutTitle);

    /// <summary>
    /// Gets or sets the tooltip of the zoom in button.
    /// <para>
    /// Default value is 'Zoom In'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom In")]
    [Description("Gets or sets the tooltip of the zoom in button.")]
    [Parameter]
    public string ZoomInTitle { get; set; } = "Zoom In";

    private string zoomInTitle => GetText(nameof(ZoomInTitle), ZoomInTitle, t => t.PdfViewerZoomInTitle);

    /// <summary>
    /// Gets or sets the text of the rotate clockwise menu item.
    /// <para>
    /// Default value is 'Rotate Clockwise'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rotate Clockwise")]
    [Description("Gets or sets the text of the rotate clockwise menu item.")]
    [Parameter]
    public string RotateClockwiseText { get; set; } = "Rotate Clockwise";

    private string rotateClockwiseText => GetText(nameof(RotateClockwiseText), RotateClockwiseText, t => t.PdfViewerRotateClockwiseText);

    /// <summary>
    /// Gets or sets the text of the rotate counterclockwise menu item.
    /// <para>
    /// Default value is 'Rotate Counterclockwise'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rotate Counterclockwise")]
    [Description("Gets or sets the text of the rotate counterclockwise menu item.")]
    [Parameter]
    public string RotateCounterclockwiseText { get; set; } = "Rotate Counterclockwise";

    private string rotateCounterclockwiseText => GetText(nameof(RotateCounterclockwiseText), RotateCounterclockwiseText, t => t.PdfViewerRotateCounterclockwiseText);

    /// <summary>
    /// Gets or sets the text of the switch orientation menu item.
    /// <para>
    /// Default value is 'Switch Orientation'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Switch Orientation")]
    [Description("Gets or sets the text of the switch orientation menu item.")]
    [Parameter]
    public string SwitchOrientationText { get; set; } = "Switch Orientation";

    private string switchOrientationText => GetText(nameof(SwitchOrientationText), SwitchOrientationText, t => t.PdfViewerSwitchOrientationText);

    /// <summary>
    /// Gets or sets the text of the first page menu item.
    /// <para>
    /// Default value is 'Go to First Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Go to First Page")]
    [Description("Gets or sets the text of the first page menu item.")]
    [Parameter]
    public string FirstPageText { get; set; } = "Go to First Page";

    private string firstPageText => GetText(nameof(FirstPageText), FirstPageText, t => t.PdfViewerFirstPageText);

    /// <summary>
    /// Gets or sets the text of the last page menu item.
    /// <para>
    /// Default value is 'Go to Last Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Go to Last Page")]
    [Description("Gets or sets the text of the last page menu item.")]
    [Parameter]
    public string LastPageText { get; set; } = "Go to Last Page";

    private string lastPageText => GetText(nameof(LastPageText), LastPageText, t => t.PdfViewerLastPageText);

    /// <summary>
    /// Gets or sets the text of the reset zoom menu item.
    /// <para>
    /// Default value is 'Reset Zoom'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Reset Zoom")]
    [Description("Gets or sets the text of the reset zoom menu item.")]
    [Parameter]
    public string ResetZoomText { get; set; } = "Reset Zoom";

    private string resetZoomText => GetText(nameof(ResetZoomText), ResetZoomText, t => t.PdfViewerResetZoomText);

    /// <summary>
    /// Gets or sets the text of the download menu item.
    /// <para>
    /// Default value is 'Download'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Download")]
    [Description("Gets or sets the text of the download menu item.")]
    [Parameter]
    public string DownloadText { get; set; } = "Download";

    private string downloadText => GetText(nameof(DownloadText), DownloadText, t => t.PdfViewerDownloadText);

    /// <summary>
    /// Gets or sets the prompt shown after a wrong password for a protected PDF.
    /// <para>
    /// Default value is 'Incorrect password. Please try again:'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Incorrect password. Please try again:")]
    [Description("Gets or sets the prompt shown after a wrong password for a protected PDF.")]
    [Parameter]
    public string IncorrectPasswordPromptText { get; set; } = "Incorrect password. Please try again:";

    private string incorrectPasswordPromptText => GetText(nameof(IncorrectPasswordPromptText), IncorrectPasswordPromptText, t => t.PdfViewerIncorrectPasswordPromptText);

    /// <summary>
    /// Gets or sets the prompt that asks for the password of a protected PDF.
    /// <para>
    /// Default value is 'This PDF is password protected. Enter password:'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("This PDF is password protected. Enter password:")]
    [Description("Gets or sets the prompt that asks for the password of a protected PDF.")]
    [Parameter]
    public string PasswordPromptText { get; set; } = "This PDF is password protected. Enter password:";

    private string passwordPromptText => GetText(nameof(PasswordPromptText), PasswordPromptText, t => t.PdfViewerPasswordPromptText);

    #endregion
}
