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

    public override string AdvancedFilterAddConditionButtonText => Dutch("Voorwaarde toevoegen", base.AdvancedFilterAddConditionButtonText);

    public override string AdvancedFilterAddFilterButtonText => Dutch("Filter", base.AdvancedFilterAddFilterButtonText);

    public override string AdvancedFilterAddFilterConfirmButtonText => Dutch("Filter toevoegen", base.AdvancedFilterAddFilterConfirmButtonText);

    public override string AdvancedFilterAddFilterMenuAriaLabel => Dutch("Een filter toevoegen", base.AdvancedFilterAddFilterMenuAriaLabel);

    public override string AdvancedFilterAddGroupButtonText => Dutch("Groep toevoegen", base.AdvancedFilterAddGroupButtonText);

    public override string AdvancedFilterAllText => Dutch("Alle", base.AdvancedFilterAllText);

    public override string AdvancedFilterAndText => Dutch("en", base.AdvancedFilterAndText);

    public override string AdvancedFilterAnyText => Dutch("Minstens één", base.AdvancedFilterAnyText);

    public override string AdvancedFilterApplyButtonText => Dutch("Toepassen", base.AdvancedFilterApplyButtonText);

    public override string AdvancedFilterBackButtonAriaLabelFormat => Dutch("{0}, terug naar de velden", base.AdvancedFilterBackButtonAriaLabelFormat);

    public override string AdvancedFilterBuilderMenuText => Dutch("“Of” en groepen gebruiken…", base.AdvancedFilterBuilderMenuText);

    public override string AdvancedFilterBuilderTitleText => Dutch("“Of” en groepen", base.AdvancedFilterBuilderTitleText);

    public override string AdvancedFilterCancelButtonText => Dutch("Annuleren", base.AdvancedFilterCancelButtonText);

    public override string AdvancedFilterChoiceRequiredText => Dutch("Kies ten minste één waarde.", base.AdvancedFilterChoiceRequiredText);

    public override string AdvancedFilterClearAllButtonText => Dutch("Alles wissen", base.AdvancedFilterClearAllButtonText);

    public override string AdvancedFilterConditionAriaLabelFormat => Dutch("voorwaarde {0}", base.AdvancedFilterConditionAriaLabelFormat);

    public override string AdvancedFilterConditionTextFormat => Dutch("{0} {1} {2}", base.AdvancedFilterConditionTextFormat);

    public override string AdvancedFilterDuplicateButtonAriaLabelFormat => Dutch("Kopieer {0}", base.AdvancedFilterDuplicateButtonAriaLabelFormat);

    public override string AdvancedFilterEditFilterAriaLabel => Dutch("Filter bewerken", base.AdvancedFilterEditFilterAriaLabel);

    public override string AdvancedFilterEditTokenAriaLabelFormat => Dutch("{0}, filter bewerken", base.AdvancedFilterEditTokenAriaLabelFormat);

    public override string AdvancedFilterEmptyFilterText => Dutch("Nog geen voorwaarden. Alle rijen worden getoond.", base.AdvancedFilterEmptyFilterText);

    public override string AdvancedFilterEmptyGroupText => Dutch("Deze groep is leeg en wordt genegeerd.", base.AdvancedFilterEmptyGroupText);

    public override string AdvancedFilterFieldAriaLabelFormat => Dutch("Veld, {0}", base.AdvancedFilterFieldAriaLabelFormat);

    public override string AdvancedFilterFieldSearchEmptyText => Dutch("Geen veld gevonden.", base.AdvancedFilterFieldSearchEmptyText);

    public override string AdvancedFilterFieldSearchPlaceholderText => Dutch("Velden zoeken", base.AdvancedFilterFieldSearchPlaceholderText);

    public override string AdvancedFilterFilterAddedTextFormat => Dutch("Filter toegevoegd: {0}", base.AdvancedFilterFilterAddedTextFormat);

    public override string AdvancedFilterFilterAriaLabel => Dutch("Filter", base.AdvancedFilterFilterAriaLabel);

    public override string AdvancedFilterFilterRemovedTextFormat => Dutch("Filter verwijderd: {0}", base.AdvancedFilterFilterRemovedTextFormat);

    public override string AdvancedFilterFiltersClearedText => Dutch("Alle filters verwijderd.", base.AdvancedFilterFiltersClearedText);

    public override string AdvancedFilterGroupAriaLabelFormat => Dutch("groep {0}", base.AdvancedFilterGroupAriaLabelFormat);

    public override string AdvancedFilterGroupTextFormat => Dutch("({0})", base.AdvancedFilterGroupTextFormat);

    public override string AdvancedFilterInvalidOperatorTextFormat => Dutch("“{0}” past niet bij dit veld.", base.AdvancedFilterInvalidOperatorTextFormat);

    public override string AdvancedFilterInvalidValueTextFormat => Dutch("{0} is geen geldige waarde.", base.AdvancedFilterInvalidValueTextFormat);

    public override string AdvancedFilterMatchAriaLabelFormat => Dutch("Hoe de voorwaarden samengaan, {0}", base.AdvancedFilterMatchAriaLabelFormat);

    public override string AdvancedFilterMatchTextFormat => Dutch("{0} van deze voorwaarden moet kloppen", base.AdvancedFilterMatchTextFormat);

    public override string AdvancedFilterNeedsAttentionTextFormat => Dutch("Voorwaarden die aandacht nodig hebben: {0}.", base.AdvancedFilterNeedsAttentionTextFormat);

    public override string AdvancedFilterNoneGroupTextFormat => Dutch("geen van ({0})", base.AdvancedFilterNoneGroupTextFormat);

    public override string AdvancedFilterNoneOfText => Dutch("Geen van", base.AdvancedFilterNoneOfText);

    public override string AdvancedFilterNoneText => Dutch("Geen", base.AdvancedFilterNoneText);

    public override string AdvancedFilterNoText => Dutch("Nee", base.AdvancedFilterNoText);

    public override string AdvancedFilterOperatorAriaLabelFormat => Dutch("Vergelijking, {0}", base.AdvancedFilterOperatorAriaLabelFormat);

    public override string AdvancedFilterOperatorBetweenText => Dutch("Tussen", base.AdvancedFilterOperatorBetweenText);

    public override string AdvancedFilterOperatorContainsText => Dutch("Bevat", base.AdvancedFilterOperatorContainsText);

    public override string AdvancedFilterOperatorDoesNotContainText => Dutch("Bevat niet", base.AdvancedFilterOperatorDoesNotContainText);

    public override string AdvancedFilterOperatorEndsWithText => Dutch("Eindigt op", base.AdvancedFilterOperatorEndsWithText);

    public override string AdvancedFilterOperatorEqualsText => Dutch("Is gelijk aan", base.AdvancedFilterOperatorEqualsText);

    public override string AdvancedFilterOperatorGreaterThanOrEqualsText => Dutch("Groter dan of gelijk aan", base.AdvancedFilterOperatorGreaterThanOrEqualsText);

    public override string AdvancedFilterOperatorGreaterThanText => Dutch("Groter dan", base.AdvancedFilterOperatorGreaterThanText);

    public override string AdvancedFilterOperatorInText => Dutch("Is een van", base.AdvancedFilterOperatorInText);

    public override string AdvancedFilterOperatorIsEmptyText => Dutch("Is leeg", base.AdvancedFilterOperatorIsEmptyText);

    public override string AdvancedFilterOperatorIsNotEmptyText => Dutch("Is niet leeg", base.AdvancedFilterOperatorIsNotEmptyText);

    public override string AdvancedFilterOperatorLessThanOrEqualsText => Dutch("Kleiner dan of gelijk aan", base.AdvancedFilterOperatorLessThanOrEqualsText);

    public override string AdvancedFilterOperatorLessThanText => Dutch("Kleiner dan", base.AdvancedFilterOperatorLessThanText);

    public override string AdvancedFilterOperatorNotEqualsText => Dutch("Is niet gelijk aan", base.AdvancedFilterOperatorNotEqualsText);

    public override string AdvancedFilterOperatorNotInText => Dutch("Is geen van", base.AdvancedFilterOperatorNotInText);

    public override string AdvancedFilterOperatorStartsWithText => Dutch("Begint met", base.AdvancedFilterOperatorStartsWithText);

    public override string AdvancedFilterOrText => Dutch("of", base.AdvancedFilterOrText);

    public override string AdvancedFilterPlaceholderText => Dutch("Typ om te filteren", base.AdvancedFilterPlaceholderText);

    public override string AdvancedFilterRangeOrderText => Dutch("De eerste waarde mag niet groter zijn dan de tweede.", base.AdvancedFilterRangeOrderText);

    public override string AdvancedFilterRangeRequiredText => Dutch("Vul beide waarden in.", base.AdvancedFilterRangeRequiredText);

    public override string AdvancedFilterRangeTextFormat => Dutch("{0} en {1}", base.AdvancedFilterRangeTextFormat);

    public override string AdvancedFilterRemoveButtonAriaLabelFormat => Dutch("Verwijder {0}", base.AdvancedFilterRemoveButtonAriaLabelFormat);

    public override string AdvancedFilterRemoveGroupButtonText => Dutch("Verwijder groep", base.AdvancedFilterRemoveGroupButtonText);

    public override string AdvancedFilterRemoveTokenAriaLabelFormat => Dutch("Filter verwijderen: {0}", base.AdvancedFilterRemoveTokenAriaLabelFormat);

    public override string AdvancedFilterSearchSuggestionTextFormat => Dutch("Zoeken naar {0}", base.AdvancedFilterSearchSuggestionTextFormat);

    public override string AdvancedFilterSearchTokenText => Dutch("Zoeken", base.AdvancedFilterSearchTokenText);

    public override string AdvancedFilterSelectText => Dutch("Kies…", base.AdvancedFilterSelectText);

    public override string AdvancedFilterSuggestionListAriaLabel => Dutch("Filtersuggesties", base.AdvancedFilterSuggestionListAriaLabel);

    public override string AdvancedFilterSuggestionListEmptyText => Dutch("Geen veld gevonden", base.AdvancedFilterSuggestionListEmptyText);

    public override string AdvancedFilterTokenSelectedTextFormat => Dutch("{0} is geselecteerd. Druk nogmaals op Backspace om het te verwijderen.", base.AdvancedFilterTokenSelectedTextFormat);

    public override string AdvancedFilterTokenTextFormat => Dutch("{0}: {1}", base.AdvancedFilterTokenTextFormat);

    public override string AdvancedFilterTokenValueTextFormat => Dutch("{0} {1}", base.AdvancedFilterTokenValueTextFormat);

    public override string AdvancedFilterUnappliedChangesText => Dutch("U hebt wijzigingen die nog niet zijn toegepast.", base.AdvancedFilterUnappliedChangesText);

    public override string AdvancedFilterUndoButtonText => Dutch("Ongedaan maken", base.AdvancedFilterUndoButtonText);

    public override string AdvancedFilterUnknownFieldTextFormat => Dutch("Het veld {0} is niet beschikbaar.", base.AdvancedFilterUnknownFieldTextFormat);

    public override string AdvancedFilterValueAriaLabelFormat => Dutch("Waarde, {0}", base.AdvancedFilterValueAriaLabelFormat);

    public override string AdvancedFilterValueFromAriaLabelFormat => Dutch("Van, {0}", base.AdvancedFilterValueFromAriaLabelFormat);

    public override string AdvancedFilterValueRequiredText => Dutch("Vul een waarde in.", base.AdvancedFilterValueRequiredText);

    public override string AdvancedFilterValueToAriaLabelFormat => Dutch("Tot, {0}", base.AdvancedFilterValueToAriaLabelFormat);

    public override string AdvancedFilterWhereText => Dutch("Waar", base.AdvancedFilterWhereText);

    public override string AdvancedFilterYesText => Dutch("Ja", base.AdvancedFilterYesText);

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
