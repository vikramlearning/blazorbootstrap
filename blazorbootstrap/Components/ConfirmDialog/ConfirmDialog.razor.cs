namespace BlazorBootstrap;

public partial class ConfirmDialog : BlazorBootstrapComponentBase
{
    #region Fields and Constants

    private Type? childComponent;
    private string? closeButtonAriaLabel;
    private string? dialogCssClass;
    private bool dismissable;
    private bool focusYesButtonPending;
    private string? headerCssClass;
    private bool isVisible;
    private string? message1;
    private string? message2;
    private string? modalSize;
    private string? noButtonColor;
    private string? noButtonText;
    private Dictionary<string, object>? parameters;
    private string? scrollable;
    private bool showBackdrop;
    private TaskCompletionSource<bool>? taskCompletionSource;
    private string? title;
    private string? verticallyCentered;
    private ElementReference yesButtonElement;
    private string? yesButtonColor;
    private string? yesButtonText;

    #endregion

    #region Methods

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // Focus the Yes button once per show, and only while it is rendered (an empty Yes text hides it).
        if (focusYesButtonPending && isVisible && !string.IsNullOrWhiteSpace(yesButtonText))
        {
            focusYesButtonPending = false;

            try
            {
                await yesButtonElement.FocusAsync();
            }
            catch (Exception ex) when (ex is JSException or InvalidOperationException)
            {
                // The button was not rendered after all (for example the dialog changed again before this render
                // completed); a missed focus must not end the circuit.
            }
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    /// <summary>
    /// Shows confirm dialog.
    /// </summary>
    /// <param name="title">title for the confirm dialog</param>
    /// <param name="message1">message1 for the confirmation dialog.</param>
    /// <param name="confirmDialogOptions">options for the confirmation dialog.</param>
    /// <returns>bool</returns>
    [AddedVersion("1.1.0")]
    [Description("Shows confirm dialog.")]
    public Task<bool> ShowAsync(string title, string message1, ConfirmDialogOptions? confirmDialogOptions = null) => Show(title, message1, null, null, null, confirmDialogOptions!);

    /// <summary>
    /// Shows confirm dialog.
    /// </summary>
    /// <param name="title">title for the confirm dialog</param>
    /// <param name="message1">message1 for the confirmation dialog.</param>
    /// <param name="message2">message2 for the confirmation dialog. This is optional.</param>
    /// <param name="confirmDialogOptions">options for the confirmation dialog.</param>
    /// <returns>bool</returns>
    [AddedVersion("1.1.0")]
    [Description("Shows confirm dialog.")]
    public Task<bool> ShowAsync(string title, string message1, string message2, ConfirmDialogOptions? confirmDialogOptions = null) => Show(title, message1, message2, null, null, confirmDialogOptions!);

    /// <summary>
    /// Shows confirm dialog.
    /// </summary>
    /// <typeparam name="T">Component</typeparam>
    /// <param name="title"></param>
    /// <param name="parameters"></param>
    /// <param name="confirmDialogOptions"></param>
    /// <returns>bool</returns>
    [AddedVersion("1.1.0")]
    [Description("Shows confirm dialog.")]
    public Task<bool> ShowAsync<T>(string title, Dictionary<string, object>? parameters = null, ConfirmDialogOptions? confirmDialogOptions = null) where T : ComponentBase => Show(title, null, null, typeof(T), parameters, confirmDialogOptions!);

    /// <summary>
    /// Hides confirm dialog.
    /// </summary>
    private void Hide()
    {
        isVisible = false;
        focusYesButtonPending = false;
        showBackdrop = false;

        StateHasChanged();

        Task.Run(async () => await SafeInvokeVoidAsync("window.blazorBootstrap.confirmDialog.hide", Id));
    }

    private void OnNoClick()
    {
        Hide();
        taskCompletionSource?.TrySetResult(false);
    }

    private void OnYesClick()
    {
        Hide();
        taskCompletionSource?.TrySetResult(true);
    }

    private Task<bool> Show(string title, string? message1, string? message2, Type? type, Dictionary<string, object>? parameters, ConfirmDialogOptions confirmDialogOptions)
    {
        taskCompletionSource = new TaskCompletionSource<bool>();
        var task = taskCompletionSource.Task;

        this.title = title;
        this.message1 = message1;
        this.message2 = message2;

        childComponent = type;
        this.parameters = parameters;

        confirmDialogOptions ??= new ConfirmDialogOptions();

        closeButtonAriaLabel = GetText(confirmDialogOptions.ExplicitCloseButtonAriaLabel, t => t.ConfirmDialogCloseButtonAriaLabel);
        dialogCssClass = confirmDialogOptions.DialogCssClass;
        dismissable = confirmDialogOptions.Dismissable;
        headerCssClass = confirmDialogOptions.HeaderCssClass;
        scrollable = confirmDialogOptions.IsScrollable ? "modal-dialog-scrollable" : "";
        verticallyCentered = confirmDialogOptions.IsVerticallyCentered ? "modal-dialog-centered" : "";
        noButtonColor = $"{BootstrapClass.Button} {confirmDialogOptions.NoButtonColor.ToButtonColorClass()}";
        // An explicit empty text hides the button, as before; only an unset text comes from the app-wide set.
        noButtonText = confirmDialogOptions.ExplicitNoButtonText ?? GetText(null, t => t.ConfirmDialogNoButtonText);
        modalSize = confirmDialogOptions.Size.ToDialogSizeClass();
        yesButtonColor = $"{BootstrapClass.Button} {confirmDialogOptions.YesButtonColor.ToButtonColorClass()}";
        yesButtonText = confirmDialogOptions.ExplicitYesButtonText ?? GetText(null, t => t.ConfirmDialogYesButtonText);
        focusYesButtonPending = confirmDialogOptions.AutoFocusYesButton;
        isVisible = true;
        showBackdrop = true;

        StateHasChanged();

        Task.Run(async () => await SafeInvokeVoidAsync("window.blazorBootstrap.confirmDialog.show", Id));

        return task;
    }

    #endregion

    #region Properties, Indexers

    protected override string? ClassNames =>
        BuildClassNames(Class,
            (BootstrapClass.Modal, true),
            (BootstrapClass.ConfirmationModal, true),
            (BootstrapClass.ModalFade, true));

    protected override string? StyleNames =>
        BuildStyleNames(Style,
            ("display:block", showBackdrop),
            ("display:none", !showBackdrop));

    #endregion
}
