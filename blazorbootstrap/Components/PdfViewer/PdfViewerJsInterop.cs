namespace BlazorBootstrap;

public class PdfViewerJsInterop : JsInteropBase
{
    #region Constructors

    public PdfViewerJsInterop(IJSRuntime jsRuntime)
        : base(jsRuntime, "./_content/Blazor.Bootstrap/blazor.bootstrap.pdf.js")
    {
    }

    #endregion

    #region Methods

    public async Task DownloadPdfAsync(object objRef, string elementId, string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or empty.", nameof(url));

        await SafeInvokeVoidAsync("downloadPdf", objRef, elementId, url);
    }

    public async Task FirstPageAsync(object objRef, string elementId)
    {
        await SafeInvokeVoidAsync("firstPage", objRef, elementId);
    }

    public async Task GotoPageAsync(object objRef, string elementId, int gotoPageNum)
    {
        await SafeInvokeVoidAsync("gotoPage", objRef, elementId, gotoPageNum);
    }

    public async Task InitializeAsync(object objRef, string elementId, double scale, double rotation, string url, string password)
    {
        await SafeInvokeVoidAsync("initialize", objRef, elementId, scale, rotation, url, password);
    }

    /// <summary>Loads the document, with the texts of the password prompts the script shows.</summary>
    [AddedVersion("4.2.0")]
    [Description("Loads the document, with the texts of the password prompts the script shows.")]
    public async Task InitializeAsync(object objRef, string elementId, double scale, double rotation, string url, string password, string passwordPromptText, string incorrectPasswordPromptText)
    {
        await SafeInvokeVoidAsync("initialize", objRef, elementId, scale, rotation, url, password, passwordPromptText, incorrectPasswordPromptText);
    }

    public async Task LastPageAsync(object objRef, string elementId)
    {
        await SafeInvokeVoidAsync("lastPage", objRef, elementId);
    }

    public async Task NextPageAsync(object objRef, string elementId)
    {
        await SafeInvokeVoidAsync("nextPage", objRef, elementId);
    }

    public async Task PreviousPageAsync(object objRef, string elementId)
    {
        await SafeInvokeVoidAsync("previousPage", objRef, elementId);
    }

    public async Task PrintAsync(object objRef, string elementId, string url)
    {
        await SafeInvokeVoidAsync("print", objRef, elementId, url);
    }

    public async Task RotateAsync(object objRef, string elementId, double rotation)
    {
        await SafeInvokeVoidAsync("rotate", objRef, elementId, rotation);
    }

    public async Task ZoomInOutAsync(object objRef, string elementId, double scale)
    {
        await SafeInvokeVoidAsync("zoomInOut", objRef, elementId, scale);
    }
    #endregion
}
