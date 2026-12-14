namespace BlazorBootstrap.Demo.RCL;

/// <summary>
/// The demos' app-wide text set. It returns the English defaults until a visitor turns on Dutch on the
/// Localization page, which then applies to that visitor's session only (a scoped service: per circuit on
/// Server, per app on WebAssembly). A real app would read its own IStringLocalizer instead.
/// </summary>
public sealed class DemoBlazorBootstrapTexts : BlazorBootstrapTexts
{
    #region Methods

    /// <summary>
    /// Turns the Dutch texts on or off for this session.
    /// </summary>
    public void SetDutch(bool useDutch)
    {
        UseDutch = useDutch;
        Changed?.Invoke();
    }

    private string Dutch(string dutch, string english) => UseDutch ? dutch : english;

    #endregion

    #region Properties, Indexers

    public override string AlertCloseButtonAriaLabel => Dutch("Sluiten", base.AlertCloseButtonAriaLabel);

    public override string AutoCompleteClearButtonAriaLabel => Dutch("Wissen", base.AutoCompleteClearButtonAriaLabel);

    public override string BreadcrumbAriaLabel => Dutch("kruimelpad", base.BreadcrumbAriaLabel);

    public override string ButtonLoadingText => Dutch("Laden...", base.ButtonLoadingText);

    public override string CarouselIndicatorAriaLabelFormat => Dutch("Dia {0}", base.CarouselIndicatorAriaLabelFormat);

    public override string CarouselNextButtonText => Dutch("Volgende", base.CarouselNextButtonText);

    public override string CarouselPreviousButtonText => Dutch("Vorige", base.CarouselPreviousButtonText);

    public override string ConfirmDialogCloseButtonAriaLabel => Dutch("Sluiten", base.ConfirmDialogCloseButtonAriaLabel);

    public override string ConfirmDialogNoButtonText => Dutch("Nee", base.ConfirmDialogNoButtonText);

    public override string ConfirmDialogYesButtonText => Dutch("Ja", base.ConfirmDialogYesButtonText);

    public override string GridDetailViewToggleAriaLabel => Dutch("Rijdetails", base.GridDetailViewToggleAriaLabel);

    public override string GridEmptyText => Dutch("Geen gegevens om weer te geven", base.GridEmptyText);

    public override string GridEnumFilterSelectText => Dutch("Selecteer", base.GridEnumFilterSelectText);

    public override string GridFilterInputLabelText => Dutch("Filteren op {0}", base.GridFilterInputLabelText);

    public override string GridFilterOperatorClearText => Dutch("Wissen", base.GridFilterOperatorClearText);

    public override string GridFilterOperatorContainsText => Dutch("Bevat", base.GridFilterOperatorContainsText);

    public override string GridFilterOperatorDoesNotContainText => Dutch("Bevat niet", base.GridFilterOperatorDoesNotContainText);

    public override string GridFilterOperatorEndsWithText => Dutch("Eindigt op", base.GridFilterOperatorEndsWithText);

    public override string GridFilterOperatorEqualsText => Dutch("Gelijk aan", base.GridFilterOperatorEqualsText);

    public override string GridFilterOperatorGreaterThanOrEqualsText => Dutch("Groter dan of gelijk aan", base.GridFilterOperatorGreaterThanOrEqualsText);

    public override string GridFilterOperatorGreaterThanText => Dutch("Groter dan", base.GridFilterOperatorGreaterThanText);

    public override string GridFilterOperatorLessThanOrEqualsText => Dutch("Kleiner dan of gelijk aan", base.GridFilterOperatorLessThanOrEqualsText);

    public override string GridFilterOperatorLessThanText => Dutch("Kleiner dan", base.GridFilterOperatorLessThanText);

    public override string GridFilterOperatorNotEqualsText => Dutch("Niet gelijk aan", base.GridFilterOperatorNotEqualsText);

    public override string GridFilterOperatorStartsWithText => Dutch("Begint met", base.GridFilterOperatorStartsWithText);

    public override string GridItemsPerPageText => Dutch("Items per pagina", base.GridItemsPerPageText);

    public override string GridPaginationItemsTextFormat => Dutch("{0} - {1} van {2} items", base.GridPaginationItemsTextFormat);

    public override string ModalCloseButtonAriaLabel => Dutch("Sluiten", base.ModalCloseButtonAriaLabel);

    public override string PaginationFirstLinkText => Dutch("Eerste", base.PaginationFirstLinkText);

    public override string PaginationLastLinkText => Dutch("Laatste", base.PaginationLastLinkText);

    public override string PaginationNavigationAriaLabel => Dutch("Paginering", base.PaginationNavigationAriaLabel);

    public override string PaginationNextLinkText => Dutch("Volgende", base.PaginationNextLinkText);

    public override string PaginationNextPagesLinkText => Dutch("Volgende pagina's", base.PaginationNextPagesLinkText);

    public override string PaginationPreviousLinkText => Dutch("Vorige", base.PaginationPreviousLinkText);

    public override string PaginationPreviousPagesLinkText => Dutch("Vorige pagina's", base.PaginationPreviousPagesLinkText);

    public override string SpinnerVisuallyHiddenText => Dutch("Laden...", base.SpinnerVisuallyHiddenText);

    public override string TableEmptyText => Dutch("Geen gegevens", base.TableEmptyText);

    public override string TagInputCustomValueNotAllowedText => Dutch("Kies een waarde uit de suggesties.", base.TagInputCustomValueNotAllowedText);

    public override string TagInputDuplicateTagTextFormat => Dutch("“{0}” is al toegevoegd.", base.TagInputDuplicateTagTextFormat);

    public override string TagInputEmptyText => Dutch("Geen suggesties gevonden.", base.TagInputEmptyText);

    public override string TagInputLoadingText => Dutch("Laden...", base.TagInputLoadingText);

    public override string TagInputMaxLengthTextFormat => Dutch("Een label mag maximaal {0} tekens lang zijn.", base.TagInputMaxLengthTextFormat);

    public override string TagInputMaxTagsTextFormat => Dutch("U kunt maximaal {0} labels toevoegen.", base.TagInputMaxTagsTextFormat);

    public override string TagInputRemoveTagAriaLabelFormat => Dutch("Label verwijderen: {0}", base.TagInputRemoveTagAriaLabelFormat);

    public override string TagInputSuggestionListAriaLabel => Dutch("Suggesties", base.TagInputSuggestionListAriaLabel);

    public override string TagInputTagAddedTextFormat => Dutch("{0} toegevoegd", base.TagInputTagAddedTextFormat);

    public override string TagInputTagCountTextFormat => Dutch("{0} van {1} labels", base.TagInputTagCountTextFormat);

    public override string TagInputTagRemovedTextFormat => Dutch("{0} verwijderd", base.TagInputTagRemovedTextFormat);

    public override string TagInputTagSelectedTextFormat => Dutch("{0} geselecteerd, druk nogmaals op Backspace om het te verwijderen", base.TagInputTagSelectedTextFormat);

    public override string TagInputValuesNotAddedTextFormat => Dutch("Niet toegevoegd: {0}", base.TagInputValuesNotAddedTextFormat);

    public override string ThemeSwitcherAutoText => Dutch("Automatisch", base.ThemeSwitcherAutoText);

    public override string ThemeSwitcherDarkText => Dutch("Donker", base.ThemeSwitcherDarkText);

    public override string ThemeSwitcherLightText => Dutch("Licht", base.ThemeSwitcherLightText);

    public override string ThemeSwitcherToggleAriaLabelFormat => Dutch("Thema wisselen ({0})", base.ThemeSwitcherToggleAriaLabelFormat);

    public override string ThemeSwitcherToggleText => Dutch("Thema wisselen", base.ThemeSwitcherToggleText);

    public override string ToastCloseButtonAriaLabel => Dutch("Sluiten", base.ToastCloseButtonAriaLabel);

    /// <summary>
    /// Gets whether the Dutch texts are on for this session.
    /// </summary>
    public bool UseDutch { get; private set; }

    #endregion

    #region Events

    /// <summary>
    /// Raised when the language changes, so the Localization page can re-render its samples.
    /// </summary>
    public event Action? Changed;

    #endregion
}
