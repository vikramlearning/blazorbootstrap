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
    /// Gets the accessible name of the AutoComplete button that clears the input.
    /// <para>
    /// Default value is 'Clear'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Clear")]
    [Description("Accessible name of the AutoComplete button that clears the input.")]
    public virtual string AutoCompleteClearButtonAriaLabel => "Clear";

    /// <summary>
    /// Gets the text shown when AutoComplete finds no match.
    /// <para>
    /// Default value is 'No records found.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No records found.")]
    [Description("Text shown when AutoComplete finds no match.")]
    public virtual string AutoCompleteEmptyText => "No records found.";

    /// <summary>
    /// Gets the text shown while AutoComplete loads suggestions.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Text shown while AutoComplete loads suggestions.")]
    public virtual string AutoCompleteLoadingText => "Loading...";

    /// <summary>
    /// Gets the screen-reader text of the Avatar away status.
    /// <para>
    /// Default value is 'Away'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Away")]
    [Description("Screen-reader text of the Avatar away status.")]
    public virtual string AvatarAwayText => "Away";

    /// <summary>
    /// Gets the screen-reader text of the Avatar busy status.
    /// <para>
    /// Default value is 'Busy'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Busy")]
    [Description("Screen-reader text of the Avatar busy status.")]
    public virtual string AvatarBusyText => "Busy";

    /// <summary>
    /// Gets the accessible-name format of the AvatarGroup overflow item; {0} is the hidden count.
    /// <para>
    /// Default value is '{0} more'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} more")]
    [Description("Accessible-name format of the AvatarGroup overflow item; {0} is the hidden count.")]
    public virtual string AvatarGroupOverflowTextFormat => "{0} more";

    /// <summary>
    /// Gets the screen-reader text of the Avatar offline status.
    /// <para>
    /// Default value is 'Offline'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Offline")]
    [Description("Screen-reader text of the Avatar offline status.")]
    public virtual string AvatarOfflineText => "Offline";

    /// <summary>
    /// Gets the screen-reader text of the Avatar online status.
    /// <para>
    /// Default value is 'Online'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Online")]
    [Description("Screen-reader text of the Avatar online status.")]
    public virtual string AvatarOnlineText => "Online";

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
    /// Gets the text shown next to the Button spinner while it is loading.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Text shown next to the Button spinner while it is loading.")]
    public virtual string ButtonLoadingText => "Loading...";

    /// <summary>
    /// Gets the name of the Calendar agenda view.
    /// <para>
    /// Default value is 'Agenda'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Agenda")]
    [Description("Name of the Calendar agenda view.")]
    public virtual string CalendarAgendaText => "Agenda";

    /// <summary>
    /// Gets the text of all-day Calendar events and the all-day row.
    /// <para>
    /// Default value is 'All day'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("All day")]
    [Description("Text of all-day Calendar events and the all-day row.")]
    public virtual string CalendarAllDayText => "All day";

    /// <summary>
    /// Gets the accessible name of the Calendar more-events popup close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the Calendar more-events popup close button.")]
    public virtual string CalendarCloseText => "Close";

    /// <summary>
    /// Gets the name of the Calendar day view.
    /// <para>
    /// Default value is 'Day'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Day")]
    [Description("Name of the Calendar day view.")]
    public virtual string CalendarDayText => "Day";

    /// <summary>
    /// Gets the text shown when a Calendar view has no events.
    /// <para>
    /// Default value is 'No events'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No events")]
    [Description("Text shown when a Calendar view has no events.")]
    public virtual string CalendarEmptyText => "No events";

    /// <summary>
    /// Gets the name of the Calendar month view.
    /// <para>
    /// Default value is 'Month'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Month")]
    [Description("Name of the Calendar month view.")]
    public virtual string CalendarMonthText => "Month";

    /// <summary>
    /// Gets the format of the Calendar more-events link; {0} is the hidden count.
    /// <para>
    /// Default value is '+{0} more'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("+{0} more")]
    [Description("Format of the Calendar more-events link; {0} is the hidden count.")]
    public virtual string CalendarMoreTextFormat => "+{0} more";

    /// <summary>
    /// Gets the accessible name of the Calendar and date picker next buttons.
    /// <para>
    /// Default value is 'Next'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next")]
    [Description("Accessible name of the Calendar and date picker next buttons.")]
    public virtual string CalendarNextText => "Next";

    /// <summary>
    /// Gets the accessible name of the Calendar and date picker previous buttons.
    /// <para>
    /// Default value is 'Previous'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous")]
    [Description("Accessible name of the Calendar and date picker previous buttons.")]
    public virtual string CalendarPreviousText => "Previous";

    /// <summary>
    /// Gets the text of the Calendar today button.
    /// <para>
    /// Default value is 'Today'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Today")]
    [Description("Text of the Calendar today button.")]
    public virtual string CalendarTodayText => "Today";

    /// <summary>
    /// Gets the accessible name of the Calendar view switch.
    /// <para>
    /// Default value is 'View'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("View")]
    [Description("Accessible name of the Calendar view switch.")]
    public virtual string CalendarViewText => "View";

    /// <summary>
    /// Gets the heading of the Calendar week-number column.
    /// <para>
    /// Default value is 'Wk'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Wk")]
    [Description("Heading of the Calendar week-number column.")]
    public virtual string CalendarWeekNumberText => "Wk";

    /// <summary>
    /// Gets the name of the Calendar week view.
    /// <para>
    /// Default value is 'Week'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Week")]
    [Description("Name of the Calendar week view.")]
    public virtual string CalendarWeekText => "Week";

    /// <summary>
    /// Gets the name of the Calendar work week view.
    /// <para>
    /// Default value is 'Work week'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Work week")]
    [Description("Name of the Calendar work week view.")]
    public virtual string CalendarWorkWeekText => "Work week";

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
    /// Gets the visible text of the DragAndDropFileInput drop area.
    /// <para>
    /// Default value is 'Drop files here or tap to browse'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Drop files here or tap to browse")]
    [Description("Visible text of the DragAndDropFileInput drop area.")]
    public virtual string DragAndDropFileInputDropAreaText => "Drop files here or tap to browse";

    /// <summary>
    /// Gets the accessible name of the FileInput and DragAndDropFileInput file field.
    /// <para>
    /// Default value is 'Select files'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Select files")]
    [Description("Accessible name of the FileInput and DragAndDropFileInput file field.")]
    public virtual string FileInputAriaLabel => "Select files";

    /// <summary>
    /// Gets the message template shown when a file type is not allowed; {FileName} is the file name.
    /// <para>
    /// Default value is '{FileName}: the file extension is not allowed.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{FileName}: the file extension is not allowed.")]
    [Description("Message template shown when a file type is not allowed; {FileName} is the file name.")]
    public virtual string FileInputInvalidFileTypeErrorMessage => "{FileName}: the file extension is not allowed.";

    /// <summary>
    /// Gets the message template shown when the file count limit is reached; {FileName} is the file name.
    /// <para>
    /// Default value is '{FileName}: the maximum number of files has been reached.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{FileName}: the maximum number of files has been reached.")]
    [Description("Message template shown when the file count limit is reached; {FileName} is the file name.")]
    public virtual string FileInputMaxFileCountErrorMessage => "{FileName}: the maximum number of files has been reached.";

    /// <summary>
    /// Gets the message template shown when a file is too large; {FileName} is the file name.
    /// <para>
    /// Default value is '{FileName}: the file exceeds the maximum allowed size.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{FileName}: the file exceeds the maximum allowed size.")]
    [Description("Message template shown when a file is too large; {FileName} is the file name.")]
    public virtual string FileInputMaxFileSizeErrorMessage => "{FileName}: the file exceeds the maximum allowed size.";

    /// <summary>
    /// Gets the accessible-name format of the button that removes a selected file in FileInput and DragAndDropFileInput; {0} is the file name (the validation messages use {FileName} instead).
    /// <para>
    /// Default value is 'Remove {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove {0}")]
    [Description("Accessible-name format of the button that removes a selected file in FileInput and DragAndDropFileInput; {0} is the file name (the validation messages use {FileName} instead).")]
    public virtual string FileInputRemoveFileAriaLabelFormat => "Remove {0}";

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
    /// Gets the message shown when several files are selected while only one is allowed.
    /// <para>
    /// Default value is 'Only one file can be selected.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Only one file can be selected.")]
    [Description("Message shown when several files are selected while only one is allowed.")]
    public virtual string FileInputSingleFileErrorMessage => "Only one file can be selected.";

    /// <summary>
    /// Gets the text of the Grid column chooser button and the accessible name of its list.
    /// <para>
    /// Default value is 'Columns'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Columns")]
    [Description("Text of the Grid column chooser button and the accessible name of its list.")]
    public virtual string GridColumnChooserButtonText => "Columns";

    /// <summary>
    /// Gets the note shown in the Grid column chooser when only one column is visible.
    /// <para>
    /// Default value is 'At least one column stays visible.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("At least one column stays visible.")]
    [Description("Note shown in the Grid column chooser when only one column is visible.")]
    public virtual string GridColumnChooserLastColumnText => "At least one column stays visible.";

    /// <summary>
    /// Gets the accessible name and tooltip format of the Grid column chooser move-down button; {0} is the column.
    /// <para>
    /// Default value is 'Move {0} down'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Move {0} down")]
    [Description("Accessible name and tooltip format of the Grid column chooser move-down button; {0} is the column.")]
    public virtual string GridColumnChooserMoveDownText => "Move {0} down";

    /// <summary>
    /// Gets the status announced after a Grid column moves; {0} is the column, {1} its position, {2} the column count.
    /// <para>
    /// Default value is '{0} moved to position {1} of {2}.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} moved to position {1} of {2}.")]
    [Description("Status announced after a Grid column moves; {0} is the column, {1} its position, {2} the column count.")]
    public virtual string GridColumnChooserMovedText => "{0} moved to position {1} of {2}.";

    /// <summary>
    /// Gets the accessible name and tooltip format of the Grid column chooser move-up button; {0} is the column.
    /// <para>
    /// Default value is 'Move {0} up'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Move {0} up")]
    [Description("Accessible name and tooltip format of the Grid column chooser move-up button; {0} is the column.")]
    public virtual string GridColumnChooserMoveUpText => "Move {0} up";

    /// <summary>
    /// Gets the text shown when the Grid column chooser search matches no column.
    /// <para>
    /// Default value is 'No columns match'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No columns match")]
    [Description("Text shown when the Grid column chooser search matches no column.")]
    public virtual string GridColumnChooserNoMatchText => "No columns match";

    /// <summary>
    /// Gets the text of the Grid column chooser reset button.
    /// <para>
    /// Default value is 'Reset to default'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Reset to default")]
    [Description("Text of the Grid column chooser reset button.")]
    public virtual string GridColumnChooserResetText => "Reset to default";

    /// <summary>
    /// Gets the placeholder and accessible name of the Grid column chooser search field.
    /// <para>
    /// Default value is 'Search columns'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Search columns")]
    [Description("Placeholder and accessible name of the Grid column chooser search field.")]
    public virtual string GridColumnChooserSearchPlaceholderText => "Search columns";

    /// <summary>
    /// Gets the accessible name of the Grid button that shows or hides a row's detail view.
    /// <para>
    /// Default value is 'Row details'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Row details")]
    [Description("Accessible name of the Grid button that shows or hides a row's detail view.")]
    public virtual string GridDetailViewToggleAriaLabel => "Row details";

    /// <summary>
    /// Gets the text shown when the Grid has no rows.
    /// <para>
    /// Default value is 'No records to display'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No records to display")]
    [Description("Text shown when the Grid has no rows.")]
    public virtual string GridEmptyText => "No records to display";

    /// <summary>
    /// Gets the placeholder text of the Grid enum filter.
    /// <para>
    /// Default value is 'Select'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Select")]
    [Description("Placeholder text of the Grid enum filter.")]
    public virtual string GridEnumFilterSelectText => "Select";

    /// <summary>
    /// Gets the text of the Grid export button.
    /// <para>
    /// Default value is 'Export CSV'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Export CSV")]
    [Description("Text of the Grid export button.")]
    public virtual string GridExportButtonText => "Export CSV";

    /// <summary>
    /// Gets the status shown when the Grid export fails.
    /// <para>
    /// Default value is 'The rows could not be exported. Try again.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The rows could not be exported. Try again.")]
    [Description("Status shown when the Grid export fails.")]
    public virtual string GridExportErrorText => "The rows could not be exported. Try again.";

    /// <summary>
    /// Gets the status shown when the Grid has no rows to export.
    /// <para>
    /// Default value is 'There are no rows to export.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("There are no rows to export.")]
    [Description("Status shown when the Grid has no rows to export.")]
    public virtual string GridExportNoDataText => "There are no rows to export.";

    /// <summary>
    /// Gets the accessible-name format of a Grid column filter; {0} is the column.
    /// <para>
    /// Default value is 'Filter by {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Filter by {0}")]
    [Description("Accessible-name format of a Grid column filter; {0} is the column.")]
    public virtual string GridFilterInputLabelText => "Filter by {0}";

    /// <summary>
    /// Gets the name of the Grid filter operator that clears the filter.
    /// <para>
    /// Default value is 'Clear'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Clear")]
    [Description("Name of the Grid filter operator that clears the filter.")]
    public virtual string GridFilterOperatorClearText => "Clear";

    /// <summary>
    /// Gets the name of the Grid Contains filter operator.
    /// <para>
    /// Default value is 'Contains'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Contains")]
    [Description("Name of the Grid Contains filter operator.")]
    public virtual string GridFilterOperatorContainsText => "Contains";

    /// <summary>
    /// Gets the name of the Grid Does not contain filter operator.
    /// <para>
    /// Default value is 'Does not contain'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Does not contain")]
    [Description("Name of the Grid Does not contain filter operator.")]
    public virtual string GridFilterOperatorDoesNotContainText => "Does not contain";

    /// <summary>
    /// Gets the name of the Grid Ends with filter operator.
    /// <para>
    /// Default value is 'Ends with'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Ends with")]
    [Description("Name of the Grid Ends with filter operator.")]
    public virtual string GridFilterOperatorEndsWithText => "Ends with";

    /// <summary>
    /// Gets the name of the Grid Equals filter operator.
    /// <para>
    /// Default value is 'Equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Equals")]
    [Description("Name of the Grid Equals filter operator.")]
    public virtual string GridFilterOperatorEqualsText => "Equals";

    /// <summary>
    /// Gets the name of the Grid Greater than or equals filter operator.
    /// <para>
    /// Default value is 'Greater than or equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Greater than or equals")]
    [Description("Name of the Grid Greater than or equals filter operator.")]
    public virtual string GridFilterOperatorGreaterThanOrEqualsText => "Greater than or equals";

    /// <summary>
    /// Gets the name of the Grid Greater than filter operator.
    /// <para>
    /// Default value is 'Greater than'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Greater than")]
    [Description("Name of the Grid Greater than filter operator.")]
    public virtual string GridFilterOperatorGreaterThanText => "Greater than";

    /// <summary>
    /// Gets the name of the Grid Less than or equals filter operator.
    /// <para>
    /// Default value is 'Less than or equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Less than or equals")]
    [Description("Name of the Grid Less than or equals filter operator.")]
    public virtual string GridFilterOperatorLessThanOrEqualsText => "Less than or equals";

    /// <summary>
    /// Gets the name of the Grid Less than filter operator.
    /// <para>
    /// Default value is 'Less than'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Less than")]
    [Description("Name of the Grid Less than filter operator.")]
    public virtual string GridFilterOperatorLessThanText => "Less than";

    /// <summary>
    /// Gets the name of the Grid Not equals filter operator.
    /// <para>
    /// Default value is 'Not equals'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Not equals")]
    [Description("Name of the Grid Not equals filter operator.")]
    public virtual string GridFilterOperatorNotEqualsText => "Not equals";

    /// <summary>
    /// Gets the name of the Grid Starts with filter operator.
    /// <para>
    /// Default value is 'Starts with'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Starts with")]
    [Description("Name of the Grid Starts with filter operator.")]
    public virtual string GridFilterOperatorStartsWithText => "Starts with";

    /// <summary>
    /// Gets the text and accessible name of the Grid page-size selector.
    /// <para>
    /// Default value is 'Items per page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Items per page")]
    [Description("Text and accessible name of the Grid page-size selector.")]
    public virtual string GridItemsPerPageText => "Items per page";

    /// <summary>
    /// Gets the grid paging summary format; {0} is the first row, {1} the last row, {2} the total.
    /// <para>
    /// Default value is '{0} - {1} of {2} items'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} - {1} of {2} items")]
    [Description("Grid paging summary format; {0} is the first row, {1} the last row, {2} the total.")]
    public virtual string GridPaginationItemsTextFormat => "{0} - {1} of {2} items";

    /// <summary>
    /// Gets the accessible name of the Grid select-all checkbox.
    /// <para>
    /// Default value is 'Select all rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Select all rows")]
    [Description("Accessible name of the Grid select-all checkbox.")]
    public virtual string GridSelectAllRowsText => "Select all rows";

    /// <summary>
    /// Gets the accessible name of a Grid row selection checkbox.
    /// <para>
    /// Default value is 'Select row'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Select row")]
    [Description("Accessible name of a Grid row selection checkbox.")]
    public virtual string GridSelectRowText => "Select row";

    /// <summary>
    /// Gets the accessible-name format of the sort button of a Grid column without header text; {0} is the column position.
    /// <para>
    /// Default value is 'Sort column {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Sort column {0}")]
    [Description("Accessible-name format of the sort button of a Grid column without header text; {0} is the column position.")]
    public virtual string GridUnnamedSortColumnText => "Sort column {0}";

    /// <summary>
    /// Gets the accessible name of the MindMap selected node path.
    /// <para>
    /// Default value is 'Selected node path'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Selected node path")]
    [Description("Accessible name of the MindMap selected node path.")]
    public virtual string MindMapPathLabel => "Selected node path";

    /// <summary>
    /// Gets the accessible name of the MindMap search field.
    /// <para>
    /// Default value is 'Find a node'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Find a node")]
    [Description("Accessible name of the MindMap search field.")]
    public virtual string MindMapSearchLabel => "Find a node";

    /// <summary>
    /// Gets the format of the MindMap search result count; {0} is the count.
    /// <para>
    /// Default value is '{0} matches'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} matches")]
    [Description("Format of the MindMap search result count; {0} is the count.")]
    public virtual string MindMapSearchMatchesTextFormat => "{0} matches";

    /// <summary>
    /// Gets the text shown when the MindMap search finds nothing.
    /// <para>
    /// Default value is 'No matches'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No matches")]
    [Description("Text shown when the MindMap search finds nothing.")]
    public virtual string MindMapSearchNoMatchesText => "No matches";

    /// <summary>
    /// Gets the text shown when the MindMap search finds one node.
    /// <para>
    /// Default value is '1 match'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("1 match")]
    [Description("Text shown when the MindMap search finds one node.")]
    public virtual string MindMapSearchOneMatchText => "1 match";

    /// <summary>
    /// Gets the placeholder of the MindMap search field.
    /// <para>
    /// Default value is 'Find a node…'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Find a node…")]
    [Description("Placeholder of the MindMap search field.")]
    public virtual string MindMapSearchPlaceholder => "Find a node…";

    /// <summary>
    /// Gets the accessible name and tooltip of the MindMap zoom-in button.
    /// <para>
    /// Default value is 'Zoom in'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom in")]
    [Description("Accessible name and tooltip of the MindMap zoom-in button.")]
    public virtual string MindMapZoomInText => "Zoom in";

    /// <summary>
    /// Gets the accessible name and tooltip of the MindMap zoom-out button.
    /// <para>
    /// Default value is 'Zoom out'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom out")]
    [Description("Accessible name and tooltip of the MindMap zoom-out button.")]
    public virtual string MindMapZoomOutText => "Zoom out";

    /// <summary>
    /// Gets the text of the MindMap reset-zoom button.
    /// <para>
    /// Default value is 'Reset zoom'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Reset zoom")]
    [Description("Text of the MindMap reset-zoom button.")]
    public virtual string MindMapZoomResetText => "Reset zoom";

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
    /// Gets the accessible name of the Navbar offcanvas close button.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the Navbar offcanvas close button.")]
    public virtual string NavbarOffcanvasCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the accessible name of the Navbar toggler button.
    /// <para>
    /// Default value is 'Toggle navigation'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle navigation")]
    [Description("Accessible name of the Navbar toggler button.")]
    public virtual string NavbarTogglerAriaLabel => "Toggle navigation";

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
    /// Gets the text of the PdfViewer download menu item.
    /// <para>
    /// Default value is 'Download'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Download")]
    [Description("Text of the PdfViewer download menu item.")]
    public virtual string PdfViewerDownloadText => "Download";

    /// <summary>
    /// Gets the text of the PdfViewer first page menu item.
    /// <para>
    /// Default value is 'Go to First Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Go to First Page")]
    [Description("Text of the PdfViewer first page menu item.")]
    public virtual string PdfViewerFirstPageText => "Go to First Page";

    /// <summary>
    /// Gets the PdfViewer prompt shown after a wrong password for a protected PDF.
    /// <para>
    /// Default value is 'Incorrect password. Please try again:'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Incorrect password. Please try again:")]
    [Description("PdfViewer prompt shown after a wrong password for a protected PDF.")]
    public virtual string PdfViewerIncorrectPasswordPromptText => "Incorrect password. Please try again:";

    /// <summary>
    /// Gets the text of the PdfViewer last page menu item.
    /// <para>
    /// Default value is 'Go to Last Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Go to Last Page")]
    [Description("Text of the PdfViewer last page menu item.")]
    public virtual string PdfViewerLastPageText => "Go to Last Page";

    /// <summary>
    /// Gets the accessible name and tooltip of the PdfViewer more-actions menu button.
    /// <para>
    /// Default value is 'More actions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("More actions")]
    [Description("Accessible name and tooltip of the PdfViewer more-actions menu button.")]
    public virtual string PdfViewerMoreActionsText => "More actions";

    /// <summary>
    /// Gets the tooltip of the PdfViewer next page button.
    /// <para>
    /// Default value is 'Next Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Next Page")]
    [Description("Tooltip of the PdfViewer next page button.")]
    public virtual string PdfViewerNextPageTitle => "Next Page";

    /// <summary>
    /// Gets the format of the PdfViewer page count; {0} is the page count.
    /// <para>
    /// Default value is 'of {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("of {0}")]
    [Description("Format of the PdfViewer page count; {0} is the page count.")]
    public virtual string PdfViewerPageCountTextFormat => "of {0}";

    /// <summary>
    /// Gets the placeholder of the PdfViewer page number field.
    /// <para>
    /// Default value is 'Enter page number'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter page number")]
    [Description("Placeholder of the PdfViewer page number field.")]
    public virtual string PdfViewerPageNumberPlaceholder => "Enter page number";

    /// <summary>
    /// Gets the PdfViewer prompt that asks for the password of a protected PDF.
    /// <para>
    /// Default value is 'This PDF is password protected. Enter password:'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("This PDF is password protected. Enter password:")]
    [Description("PdfViewer prompt that asks for the password of a protected PDF.")]
    public virtual string PdfViewerPasswordPromptText => "This PDF is password protected. Enter password:";

    /// <summary>
    /// Gets the tooltip of the PdfViewer previous page button.
    /// <para>
    /// Default value is 'Previous Page'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Previous Page")]
    [Description("Tooltip of the PdfViewer previous page button.")]
    public virtual string PdfViewerPreviousPageTitle => "Previous Page";

    /// <summary>
    /// Gets the text of the PdfViewer reset zoom menu item.
    /// <para>
    /// Default value is 'Reset Zoom'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Reset Zoom")]
    [Description("Text of the PdfViewer reset zoom menu item.")]
    public virtual string PdfViewerResetZoomText => "Reset Zoom";

    /// <summary>
    /// Gets the text of the PdfViewer rotate clockwise menu item.
    /// <para>
    /// Default value is 'Rotate Clockwise'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rotate Clockwise")]
    [Description("Text of the PdfViewer rotate clockwise menu item.")]
    public virtual string PdfViewerRotateClockwiseText => "Rotate Clockwise";

    /// <summary>
    /// Gets the text of the PdfViewer rotate counterclockwise menu item.
    /// <para>
    /// Default value is 'Rotate Counterclockwise'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rotate Counterclockwise")]
    [Description("Text of the PdfViewer rotate counterclockwise menu item.")]
    public virtual string PdfViewerRotateCounterclockwiseText => "Rotate Counterclockwise";

    /// <summary>
    /// Gets the text of the PdfViewer switch orientation menu item.
    /// <para>
    /// Default value is 'Switch Orientation'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Switch Orientation")]
    [Description("Text of the PdfViewer switch orientation menu item.")]
    public virtual string PdfViewerSwitchOrientationText => "Switch Orientation";

    /// <summary>
    /// Gets the tooltip of the PdfViewer zoom in button.
    /// <para>
    /// Default value is 'Zoom In'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom In")]
    [Description("Tooltip of the PdfViewer zoom in button.")]
    public virtual string PdfViewerZoomInTitle => "Zoom In";

    /// <summary>
    /// Gets the tooltip of the PdfViewer zoom out button.
    /// <para>
    /// Default value is 'Zoom Out'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Zoom Out")]
    [Description("Tooltip of the PdfViewer zoom out button.")]
    public virtual string PdfViewerZoomOutTitle => "Zoom Out";

    /// <summary>
    /// Gets the screen-reader text of the Preload overlay.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Screen-reader text of the Preload overlay.")]
    public virtual string PreloadVisuallyHiddenText => "Loading...";

    /// <summary>
    /// Gets the accessible-name format of a RatingInput item; {0} is the value and {1} the maximum.
    /// <para>
    /// Default value is '{0} of {1}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} of {1}")]
    [Description("Accessible-name format of a RatingInput item; {0} is the value and {1} the maximum.")]
    public virtual string RatingInputItemLabelFormat => "{0} of {1}";

    /// <summary>
    /// Gets the text shown for a Ribbon tab without a title.
    /// <para>
    /// Default value is 'No Title'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No Title")]
    [Description("Text shown for a Ribbon tab without a title.")]
    public virtual string RibbonEmptyTitleText => "No Title";

    /// <summary>
    /// Gets the table menu item that adds a column to the left in RichTextEditor.
    /// <para>
    /// Default value is 'Add column to the left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add column to the left")]
    [Description("Table menu item that adds a column to the left in RichTextEditor.")]
    public virtual string RichTextEditorAddColumnLeftText => "Add column to the left";

    /// <summary>
    /// Gets the table menu item that adds a column to the right in RichTextEditor.
    /// <para>
    /// Default value is 'Add column to the right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add column to the right")]
    [Description("Table menu item that adds a column to the right in RichTextEditor.")]
    public virtual string RichTextEditorAddColumnRightText => "Add column to the right";

    /// <summary>
    /// Gets the table menu item that adds a row above in RichTextEditor.
    /// <para>
    /// Default value is 'Add row above'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add row above")]
    [Description("Table menu item that adds a row above in RichTextEditor.")]
    public virtual string RichTextEditorAddRowAboveText => "Add row above";

    /// <summary>
    /// Gets the table menu item that adds a row below in RichTextEditor.
    /// <para>
    /// Default value is 'Add row below'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Add row below")]
    [Description("Table menu item that adds a row below in RichTextEditor.")]
    public virtual string RichTextEditorAddRowBelowText => "Add row below";

    /// <summary>
    /// Gets the tooltip and accessible name of the Align center toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Align center'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align center")]
    [Description("Tooltip and accessible name of the Align center toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorAlignCenterButtonTitle => "Align center";

    /// <summary>
    /// Gets the tooltip and accessible name of the Align justify toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Align justify'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align justify")]
    [Description("Tooltip and accessible name of the Align justify toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorAlignJustifyButtonTitle => "Align justify";

    /// <summary>
    /// Gets the tooltip and accessible name of the Align left toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Align left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align left")]
    [Description("Tooltip and accessible name of the Align left toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorAlignLeftButtonTitle => "Align left";

    /// <summary>
    /// Gets the accessible name of the alignment toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Alignment'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alignment")]
    [Description("Accessible name of the alignment toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorAlignmentGroupAriaLabel => "Alignment";

    /// <summary>
    /// Gets the tooltip and accessible name of the Align right toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Align right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Align right")]
    [Description("Tooltip and accessible name of the Align right toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorAlignRightButtonTitle => "Align right";

    /// <summary>
    /// Gets the validation message of the image alternative text field in RichTextEditor.
    /// <para>
    /// Default value is 'Provide alternative text or mark this image as decorative.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Provide alternative text or mark this image as decorative.")]
    [Description("Validation message of the image alternative text field in RichTextEditor.")]
    public virtual string RichTextEditorAlternativeTextInvalidText => "Provide alternative text or mark this image as decorative.";

    /// <summary>
    /// Gets the label of the image alternative text field in RichTextEditor.
    /// <para>
    /// Default value is 'Alternative text'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alternative text")]
    [Description("Label of the image alternative text field in RichTextEditor.")]
    public virtual string RichTextEditorAlternativeTextLabelText => "Alternative text";

    /// <summary>
    /// Gets the accessible name of the apply highlight color button in RichTextEditor.
    /// <para>
    /// Default value is 'Apply highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply highlight color")]
    [Description("Accessible name of the apply highlight color button in RichTextEditor.")]
    public virtual string RichTextEditorApplyHighlightColorAriaLabel => "Apply highlight color";

    /// <summary>
    /// Gets the tooltip of the apply highlight color button in RichTextEditor.
    /// <para>
    /// Default value is 'Apply selected highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply selected highlight color")]
    [Description("Tooltip of the apply highlight color button in RichTextEditor.")]
    public virtual string RichTextEditorApplyHighlightColorTitle => "Apply selected highlight color";

    /// <summary>
    /// Gets the accessible name of the apply text color button in RichTextEditor.
    /// <para>
    /// Default value is 'Apply text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply text color")]
    [Description("Accessible name of the apply text color button in RichTextEditor.")]
    public virtual string RichTextEditorApplyTextColorAriaLabel => "Apply text color";

    /// <summary>
    /// Gets the tooltip of the apply text color button in RichTextEditor.
    /// <para>
    /// Default value is 'Apply selected text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Apply selected text color")]
    [Description("Tooltip of the apply text color button in RichTextEditor.")]
    public virtual string RichTextEditorApplyTextColorTitle => "Apply selected text color";

    /// <summary>
    /// Gets the accessible name of the RichTextEditor.
    /// <para>
    /// Default value is 'Rich text editor'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rich text editor")]
    [Description("Accessible name of the RichTextEditor.")]
    public virtual string RichTextEditorAriaLabel => "Rich text editor";

    /// <summary>
    /// Gets the name of the automatic text color in RichTextEditor.
    /// <para>
    /// Default value is 'Automatic'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Automatic")]
    [Description("Name of the automatic text color in RichTextEditor.")]
    public virtual string RichTextEditorAutomaticColorText => "Automatic";

    /// <summary>
    /// Gets the tooltip and accessible name of the Blockquote toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Blockquote'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blockquote")]
    [Description("Tooltip and accessible name of the Blockquote toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorBlockquoteButtonTitle => "Blockquote";

    /// <summary>
    /// Gets the footer name of a block quote in RichTextEditor.
    /// <para>
    /// Default value is 'Block quote'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Block quote")]
    [Description("Footer name of a block quote in RichTextEditor.")]
    public virtual string RichTextEditorBlockQuoteText => "Block quote";

    /// <summary>
    /// Gets the accessible name of the blocks and view toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Blocks and view'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blocks and view")]
    [Description("Accessible name of the blocks and view toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorBlocksGroupAriaLabel => "Blocks and view";

    /// <summary>
    /// Gets the name of the blue color in RichTextEditor.
    /// <para>
    /// Default value is 'Blue'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Blue")]
    [Description("Name of the blue color in RichTextEditor.")]
    public virtual string RichTextEditorBlueColorText => "Blue";

    /// <summary>
    /// Gets the tooltip and accessible name of the Bold toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Bold'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Bold")]
    [Description("Tooltip and accessible name of the Bold toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorBoldButtonTitle => "Bold";

    /// <summary>
    /// Gets the text of the dialog cancel buttons in RichTextEditor.
    /// <para>
    /// Default value is 'Cancel'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Cancel")]
    [Description("Text of the dialog cancel buttons in RichTextEditor.")]
    public virtual string RichTextEditorCancelButtonText => "Cancel";

    /// <summary>
    /// Gets the label of the image caption field in RichTextEditor.
    /// <para>
    /// Default value is 'Caption (optional)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Caption (optional)")]
    [Description("Label of the image caption field in RichTextEditor.")]
    public virtual string RichTextEditorCaptionLabelText => "Caption (optional)";

    /// <summary>
    /// Gets the name of the caption block style in RichTextEditor.
    /// <para>
    /// Default value is 'Caption'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Caption")]
    [Description("Name of the caption block style in RichTextEditor.")]
    public virtual string RichTextEditorCaptionText => "Caption";

    /// <summary>
    /// Gets the name of centered alignment, in the footer and the image alignment list in RichTextEditor.
    /// <para>
    /// Default value is 'Centered'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Centered")]
    [Description("Name of centered alignment, in the footer and the image alignment list in RichTextEditor.")]
    public virtual string RichTextEditorCenteredText => "Centered";

    /// <summary>
    /// Gets the footer character count format; {0} is the count in RichTextEditor.
    /// <para>
    /// Default value is '{0} characters'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} characters")]
    [Description("Footer character count format; {0} is the count in RichTextEditor.")]
    public virtual string RichTextEditorCharacterCountTextFormat => "{0} characters";

    /// <summary>
    /// Gets the name and tooltip of the highlight color menu button in RichTextEditor.
    /// <para>
    /// Default value is 'Choose highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose highlight color")]
    [Description("Name and tooltip of the highlight color menu button in RichTextEditor.")]
    public virtual string RichTextEditorChooseHighlightColorText => "Choose highlight color";

    /// <summary>
    /// Gets the name and tooltip of the text color menu button in RichTextEditor.
    /// <para>
    /// Default value is 'Choose text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose text color")]
    [Description("Name and tooltip of the text color menu button in RichTextEditor.")]
    public virtual string RichTextEditorChooseTextColorText => "Choose text color";

    /// <summary>
    /// Gets the tooltip and accessible name of the Clear formatting toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Clear formatting'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Clear formatting")]
    [Description("Tooltip and accessible name of the Clear formatting toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorClearFormattingButtonTitle => "Clear formatting";

    /// <summary>
    /// Gets the accessible name of the dialog close buttons in RichTextEditor.
    /// <para>
    /// Default value is 'Close'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close")]
    [Description("Accessible name of the dialog close buttons in RichTextEditor.")]
    public virtual string RichTextEditorCloseButtonAriaLabel => "Close";

    /// <summary>
    /// Gets the tooltip and accessible name of the Code block toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Code block'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Code block")]
    [Description("Tooltip and accessible name of the Code block toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorCodeBlockButtonTitle => "Code block";

    /// <summary>
    /// Gets the footer name of a code block in RichTextEditor.
    /// <para>
    /// Default value is 'Code block'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Code block")]
    [Description("Footer name of a code block in RichTextEditor.")]
    public virtual string RichTextEditorCodeBlockText => "Code block";

    /// <summary>
    /// Gets the label of the table columns field in RichTextEditor.
    /// <para>
    /// Default value is 'Columns'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Columns")]
    [Description("Label of the table columns field in RichTextEditor.")]
    public virtual string RichTextEditorColumnsLabelText => "Columns";

    /// <summary>
    /// Gets the label of the decorative image checkbox in RichTextEditor.
    /// <para>
    /// Default value is 'Decorative image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Decorative image")]
    [Description("Label of the decorative image checkbox in RichTextEditor.")]
    public virtual string RichTextEditorDecorativeImageText => "Decorative image";

    /// <summary>
    /// Gets the table menu item that deletes the column in RichTextEditor.
    /// <para>
    /// Default value is 'Delete column'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete column")]
    [Description("Table menu item that deletes the column in RichTextEditor.")]
    public virtual string RichTextEditorDeleteColumnText => "Delete column";

    /// <summary>
    /// Gets the table menu item that deletes the row in RichTextEditor.
    /// <para>
    /// Default value is 'Delete row'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete row")]
    [Description("Table menu item that deletes the row in RichTextEditor.")]
    public virtual string RichTextEditorDeleteRowText => "Delete row";

    /// <summary>
    /// Gets the table menu item that deletes the table in RichTextEditor.
    /// <para>
    /// Default value is 'Delete table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Delete table")]
    [Description("Table menu item that deletes the table in RichTextEditor.")]
    public virtual string RichTextEditorDeleteTableText => "Delete table";

    /// <summary>
    /// Gets the tooltip shown over the toolbar while the editor is disabled in RichTextEditor.
    /// <para>
    /// Default value is 'Editing is disabled'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Editing is disabled")]
    [Description("Tooltip shown over the toolbar while the editor is disabled in RichTextEditor.")]
    public virtual string RichTextEditorDisabledToolbarTooltipText => "Editing is disabled";

    /// <summary>
    /// Gets the title of the image dialog when editing in RichTextEditor.
    /// <para>
    /// Default value is 'Edit image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Edit image")]
    [Description("Title of the image dialog when editing in RichTextEditor.")]
    public virtual string RichTextEditorEditImageDialogTitle => "Edit image";

    /// <summary>
    /// Gets the title of the link dialog when editing in RichTextEditor.
    /// <para>
    /// Default value is 'Edit link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Edit link")]
    [Description("Title of the link dialog when editing in RichTextEditor.")]
    public virtual string RichTextEditorEditLinkDialogTitle => "Edit link";

    /// <summary>
    /// Gets the name of the figure render option in RichTextEditor.
    /// <para>
    /// Default value is 'Figure with optional caption'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Figure with optional caption")]
    [Description("Name of the figure render option in RichTextEditor.")]
    public virtual string RichTextEditorFigureOptionText => "Figure with optional caption";

    /// <summary>
    /// Gets the tooltip and accessible name of the Fullscreen toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Fullscreen'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Fullscreen")]
    [Description("Tooltip and accessible name of the Fullscreen toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorFullscreenButtonTitle => "Fullscreen";

    /// <summary>
    /// Gets the name of the green color in RichTextEditor.
    /// <para>
    /// Default value is 'Green'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Green")]
    [Description("Name of the green color in RichTextEditor.")]
    public virtual string RichTextEditorGreenColorText => "Green";

    /// <summary>
    /// Gets the name of the Heading 1 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 1'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 1")]
    [Description("Name of the Heading 1 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading1Text => "Heading 1";

    /// <summary>
    /// Gets the name of the Heading 2 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 2'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 2")]
    [Description("Name of the Heading 2 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading2Text => "Heading 2";

    /// <summary>
    /// Gets the name of the Heading 3 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 3'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 3")]
    [Description("Name of the Heading 3 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading3Text => "Heading 3";

    /// <summary>
    /// Gets the name of the Heading 4 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 4'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 4")]
    [Description("Name of the Heading 4 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading4Text => "Heading 4";

    /// <summary>
    /// Gets the name of the Heading 5 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 5'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 5")]
    [Description("Name of the Heading 5 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading5Text => "Heading 5";

    /// <summary>
    /// Gets the name of the Heading 6 block style in RichTextEditor.
    /// <para>
    /// Default value is 'Heading 6'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Heading 6")]
    [Description("Name of the Heading 6 block style in RichTextEditor.")]
    public virtual string RichTextEditorHeading6Text => "Heading 6";

    /// <summary>
    /// Gets the label of the image height field in RichTextEditor.
    /// <para>
    /// Default value is 'Height (px)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Height (px)")]
    [Description("Label of the image height field in RichTextEditor.")]
    public virtual string RichTextEditorHeightLabelText => "Height (px)";

    /// <summary>
    /// Gets the accessible name of the highlight color toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Highlight color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Highlight color")]
    [Description("Accessible name of the highlight color toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorHighlightColorGroupAriaLabel => "Highlight color";

    /// <summary>
    /// Gets the accessible name of the history toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'History'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("History")]
    [Description("Accessible name of the history toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorHistoryGroupAriaLabel => "History";

    /// <summary>
    /// Gets the label of the image alignment list in RichTextEditor.
    /// <para>
    /// Default value is 'Alignment'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Alignment")]
    [Description("Label of the image alignment list in RichTextEditor.")]
    public virtual string RichTextEditorImageAlignmentLabelText => "Alignment";

    /// <summary>
    /// Gets the message shown when the file content does not match its image type in RichTextEditor.
    /// <para>
    /// Default value is 'The selected file content does not match its image type.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected file content does not match its image type.")]
    [Description("Message shown when the file content does not match its image type in RichTextEditor.")]
    public virtual string RichTextEditorImageContentMismatchText => "The selected file content does not match its image type.";

    /// <summary>
    /// Gets the message shown when the selected file has an unexpected content type in RichTextEditor.
    /// <para>
    /// Default value is 'The selected file does not have the expected image content type.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected file does not have the expected image content type.")]
    [Description("Message shown when the selected file has an unexpected content type in RichTextEditor.")]
    public virtual string RichTextEditorImageContentTypeInvalidText => "The selected file does not have the expected image content type.";

    /// <summary>
    /// Gets the label of the image file field in RichTextEditor.
    /// <para>
    /// Default value is 'Image file'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image file")]
    [Description("Label of the image file field in RichTextEditor.")]
    public virtual string RichTextEditorImageFileLabelText => "Image file";

    /// <summary>
    /// Gets the message shown when the insert position is lost in RichTextEditor.
    /// <para>
    /// Default value is 'Close this dialog, place the cursor where the image belongs, then open Image again.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Close this dialog, place the cursor where the image belongs, then open Image again.")]
    [Description("Message shown when the insert position is lost in RichTextEditor.")]
    public virtual string RichTextEditorImageInsertPositionLostText => "Close this dialog, place the cursor where the image belongs, then open Image again.";

    /// <summary>
    /// Gets the alternative text of the image preview in RichTextEditor.
    /// <para>
    /// Default value is 'Image preview'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image preview")]
    [Description("Alternative text of the image preview in RichTextEditor.")]
    public virtual string RichTextEditorImagePreviewAltText => "Image preview";

    /// <summary>
    /// Gets the accessible name of the scrollable image settings area in RichTextEditor.
    /// <para>
    /// Default value is 'Scrollable image settings'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Scrollable image settings")]
    [Description("Accessible name of the scrollable image settings area in RichTextEditor.")]
    public virtual string RichTextEditorImageSettingsAriaLabel => "Scrollable image settings";

    /// <summary>
    /// Gets the message shown for an invalid image size in RichTextEditor.
    /// <para>
    /// Default value is 'Enter whole-number width and height values greater than zero.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter whole-number width and height values greater than zero.")]
    [Description("Message shown for an invalid image size in RichTextEditor.")]
    public virtual string RichTextEditorImageSizeInvalidText => "Enter whole-number width and height values greater than zero.";

    /// <summary>
    /// Gets the label of the image title field in RichTextEditor.
    /// <para>
    /// Default value is 'Image title (optional)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image title (optional)")]
    [Description("Label of the image title field in RichTextEditor.")]
    public virtual string RichTextEditorImageTitleLabelText => "Image title (optional)";

    /// <summary>
    /// Gets the message shown when the selected image is too large in RichTextEditor.
    /// <para>
    /// Default value is 'The selected image exceeds the maximum allowed size.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected image exceeds the maximum allowed size.")]
    [Description("Message shown when the selected image is too large in RichTextEditor.")]
    public virtual string RichTextEditorImageTooLargeText => "The selected image exceeds the maximum allowed size.";

    /// <summary>
    /// Gets the message shown when the selected image type is not allowed in RichTextEditor.
    /// <para>
    /// Default value is 'The selected image type is not allowed.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The selected image type is not allowed.")]
    [Description("Message shown when the selected image type is not allowed in RichTextEditor.")]
    public virtual string RichTextEditorImageTypeNotAllowedText => "The selected image type is not allowed.";

    /// <summary>
    /// Gets the status announced after an image uploads in RichTextEditor.
    /// <para>
    /// Default value is 'Image uploaded. Review its accessibility options, then insert it.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image uploaded. Review its accessibility options, then insert it.")]
    [Description("Status announced after an image uploads in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadedStatusText => "Image uploaded. Review its accessibility options, then insert it.";

    /// <summary>
    /// Gets the message shown when the image upload fails in RichTextEditor.
    /// <para>
    /// Default value is 'The image could not be uploaded.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The image could not be uploaded.")]
    [Description("Message shown when the image upload fails in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadFailedText => "The image could not be uploaded.";

    /// <summary>
    /// Gets the message shown when no image upload handler is configured in RichTextEditor.
    /// <para>
    /// Default value is 'An image upload handler is not configured.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("An image upload handler is not configured.")]
    [Description("Message shown when no image upload handler is configured in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadHandlerMissingText => "An image upload handler is not configured.";

    /// <summary>
    /// Gets the help text format of the image file field; {0} is the allowed types and {1} the maximum size in MB in RichTextEditor.
    /// <para>
    /// Default value is 'Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.")]
    [Description("Help text format of the image file field; {0} is the allowed types and {1} the maximum size in MB in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadHelpTextFormat => "Selecting a file uploads it through the host application's configured handler. Allowed types: {0}. Maximum size: {1} MB.";

    /// <summary>
    /// Gets the accessible name of the image upload progress bar in RichTextEditor.
    /// <para>
    /// Default value is 'Image upload in progress'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image upload in progress")]
    [Description("Accessible name of the image upload progress bar in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadProgressAriaLabel => "Image upload in progress";

    /// <summary>
    /// Gets the message shown when the upload returns a URL that is not permitted in RichTextEditor.
    /// <para>
    /// Default value is 'The upload did not return a permitted HTTPS image URL.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The upload did not return a permitted HTTPS image URL.")]
    [Description("Message shown when the upload returns a URL that is not permitted in RichTextEditor.")]
    public virtual string RichTextEditorImageUploadUrlNotPermittedText => "The upload did not return a permitted HTTPS image URL.";

    /// <summary>
    /// Gets the help text of the image URL field in RichTextEditor.
    /// <para>
    /// Default value is 'Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.")]
    [Description("Help text of the image URL field in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlHelpText => "Only HTTPS URLs are accepted. Extensionless URLs are verified by loading the image.";

    /// <summary>
    /// Gets the message shown for an invalid image URL in RichTextEditor.
    /// <para>
    /// Default value is 'Enter a valid permitted HTTPS image URL with an allowed extension.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid permitted HTTPS image URL with an allowed extension.")]
    [Description("Message shown for an invalid image URL in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlInvalidText => "Enter a valid permitted HTTPS image URL with an allowed extension.";

    /// <summary>
    /// Gets the label of the image URL field in RichTextEditor.
    /// <para>
    /// Default value is 'HTTPS image URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("HTTPS image URL")]
    [Description("Label of the image URL field in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlLabelText => "HTTPS image URL";

    /// <summary>
    /// Gets the message shown when an image URL cannot be loaded in RichTextEditor.
    /// <para>
    /// Default value is 'The image could not be loaded from this URL.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The image could not be loaded from this URL.")]
    [Description("Message shown when an image URL cannot be loaded in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlLoadFailedText => "The image could not be loaded from this URL.";

    /// <summary>
    /// Gets the message shown for an image URL the security policy blocks in RichTextEditor.
    /// <para>
    /// Default value is 'This image URL is not permitted by the current security policy.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("This image URL is not permitted by the current security policy.")]
    [Description("Message shown for an image URL the security policy blocks in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlNotPermittedText => "This image URL is not permitted by the current security policy.";

    /// <summary>
    /// Gets the text of the image URL tab in RichTextEditor.
    /// <para>
    /// Default value is 'Image URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Image URL")]
    [Description("Text of the image URL tab in RichTextEditor.")]
    public virtual string RichTextEditorImageUrlTabText => "Image URL";

    /// <summary>
    /// Gets the tooltip and accessible name of the Indent toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Indent'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Indent")]
    [Description("Tooltip and accessible name of the Indent toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorIndentButtonTitle => "Indent";

    /// <summary>
    /// Gets the name of inline image alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Inline'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Inline")]
    [Description("Name of inline image alignment in RichTextEditor.")]
    public virtual string RichTextEditorInlineText => "Inline";

    /// <summary>
    /// Gets the accessible name of the insert content toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Insert content'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert content")]
    [Description("Accessible name of the insert content toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorInsertGroupAriaLabel => "Insert content";

    /// <summary>
    /// Gets the tooltip and accessible name of the Insert horizontal rule toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Insert horizontal rule'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert horizontal rule")]
    [Description("Tooltip and accessible name of the Insert horizontal rule toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorInsertHorizontalRuleButtonTitle => "Insert horizontal rule";

    /// <summary>
    /// Gets the tooltip and accessible name of the Insert image toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Tooltip and accessible name of the Insert image toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorInsertImageButtonTitle => "Insert image";

    /// <summary>
    /// Gets the title of the image dialog when inserting in RichTextEditor.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Title of the image dialog when inserting in RichTextEditor.")]
    public virtual string RichTextEditorInsertImageDialogTitle => "Insert image";

    /// <summary>
    /// Gets the submit button text of the image dialog when inserting in RichTextEditor.
    /// <para>
    /// Default value is 'Insert image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert image")]
    [Description("Submit button text of the image dialog when inserting in RichTextEditor.")]
    public virtual string RichTextEditorInsertImageSubmitText => "Insert image";

    /// <summary>
    /// Gets the tooltip and accessible name of the Insert link toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Tooltip and accessible name of the Insert link toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorInsertLinkButtonTitle => "Insert link";

    /// <summary>
    /// Gets the title of the link dialog when inserting in RichTextEditor.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Title of the link dialog when inserting in RichTextEditor.")]
    public virtual string RichTextEditorInsertLinkDialogTitle => "Insert link";

    /// <summary>
    /// Gets the submit button text of the link dialog when inserting in RichTextEditor.
    /// <para>
    /// Default value is 'Insert link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert link")]
    [Description("Submit button text of the link dialog when inserting in RichTextEditor.")]
    public virtual string RichTextEditorInsertLinkSubmitText => "Insert link";

    /// <summary>
    /// Gets the tooltip and accessible name of the Insert table toolbar button and table menu in RichTextEditor.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Tooltip and accessible name of the Insert table toolbar button and table menu in RichTextEditor.")]
    public virtual string RichTextEditorInsertTableButtonTitle => "Insert table";

    /// <summary>
    /// Gets the title of the table dialog in RichTextEditor.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Title of the table dialog in RichTextEditor.")]
    public virtual string RichTextEditorInsertTableDialogTitle => "Insert table";

    /// <summary>
    /// Gets the submit button text of the table dialog in RichTextEditor.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Submit button text of the table dialog in RichTextEditor.")]
    public virtual string RichTextEditorInsertTableSubmitText => "Insert table";

    /// <summary>
    /// Gets the heading of the insert section of the table menu in RichTextEditor.
    /// <para>
    /// Default value is 'Insert table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Insert table")]
    [Description("Heading of the insert section of the table menu in RichTextEditor.")]
    public virtual string RichTextEditorInsertTableText => "Insert table";

    /// <summary>
    /// Gets the tooltip and accessible name of the Italic toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Italic'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Italic")]
    [Description("Tooltip and accessible name of the Italic toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorItalicButtonTitle => "Italic";

    /// <summary>
    /// Gets the footer name of justified alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Justified'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Justified")]
    [Description("Footer name of justified alignment in RichTextEditor.")]
    public virtual string RichTextEditorJustifiedText => "Justified";

    /// <summary>
    /// Gets the footer name of left alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Left aligned'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Left aligned")]
    [Description("Footer name of left alignment in RichTextEditor.")]
    public virtual string RichTextEditorLeftAlignedText => "Left aligned";

    /// <summary>
    /// Gets the name of left image alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Left'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Left")]
    [Description("Name of left image alignment in RichTextEditor.")]
    public virtual string RichTextEditorLeftText => "Left";

    /// <summary>
    /// Gets the validation message of the link text field in RichTextEditor.
    /// <para>
    /// Default value is 'Enter the text to display for this link.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter the text to display for this link.")]
    [Description("Validation message of the link text field in RichTextEditor.")]
    public virtual string RichTextEditorLinkTextInvalidText => "Enter the text to display for this link.";

    /// <summary>
    /// Gets the label of the link text field in RichTextEditor.
    /// <para>
    /// Default value is 'Link text'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Link text")]
    [Description("Label of the link text field in RichTextEditor.")]
    public virtual string RichTextEditorLinkTextLabelText => "Link text";

    /// <summary>
    /// Gets the browser validation message of an empty link text field in RichTextEditor.
    /// <para>
    /// Default value is 'Link text is required.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Link text is required.")]
    [Description("Browser validation message of an empty link text field in RichTextEditor.")]
    public virtual string RichTextEditorLinkTextRequiredText => "Link text is required.";

    /// <summary>
    /// Gets the validation message of the link URL field in RichTextEditor.
    /// <para>
    /// Default value is 'Enter a valid URL permitted by this editor.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid URL permitted by this editor.")]
    [Description("Validation message of the link URL field in RichTextEditor.")]
    public virtual string RichTextEditorLinkUrlInvalidText => "Enter a valid URL permitted by this editor.";

    /// <summary>
    /// Gets the label of the link URL field in RichTextEditor.
    /// <para>
    /// Default value is 'URL'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("URL")]
    [Description("Label of the link URL field in RichTextEditor.")]
    public virtual string RichTextEditorLinkUrlLabelText => "URL";

    /// <summary>
    /// Gets the browser validation message of a link URL outside the allowed domains in RichTextEditor.
    /// <para>
    /// Default value is 'Enter a valid URL from an allowed domain.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a valid URL from an allowed domain.")]
    [Description("Browser validation message of a link URL outside the allowed domains in RichTextEditor.")]
    public virtual string RichTextEditorLinkUrlNotAllowedText => "Enter a valid URL from an allowed domain.";

    /// <summary>
    /// Gets the footer name of a list item in RichTextEditor.
    /// <para>
    /// Default value is 'List item'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("List item")]
    [Description("Footer name of a list item in RichTextEditor.")]
    public virtual string RichTextEditorListItemText => "List item";

    /// <summary>
    /// Gets the accessible name of the lists and indentation toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Lists and indentation'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Lists and indentation")]
    [Description("Accessible name of the lists and indentation toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorListsGroupAriaLabel => "Lists and indentation";

    /// <summary>
    /// Gets the label of the lock aspect ratio checkbox in RichTextEditor.
    /// <para>
    /// Default value is 'Lock aspect ratio'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Lock aspect ratio")]
    [Description("Label of the lock aspect ratio checkbox in RichTextEditor.")]
    public virtual string RichTextEditorLockAspectRatioText => "Lock aspect ratio";

    /// <summary>
    /// Gets the message shown when the maximum image size is not positive in RichTextEditor.
    /// <para>
    /// Default value is 'The maximum image size must be greater than zero.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The maximum image size must be greater than zero.")]
    [Description("Message shown when the maximum image size is not positive in RichTextEditor.")]
    public virtual string RichTextEditorMaxImageFileSizeInvalidText => "The maximum image size must be greater than zero.";

    /// <summary>
    /// Gets the name of the no highlight choice in RichTextEditor.
    /// <para>
    /// Default value is 'No highlight'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No highlight")]
    [Description("Name of the no highlight choice in RichTextEditor.")]
    public virtual string RichTextEditorNoHighlightText => "No highlight";

    /// <summary>
    /// Gets the label of the open in a new tab checkbox in RichTextEditor.
    /// <para>
    /// Default value is 'Open link in a new tab'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Open link in a new tab")]
    [Description("Label of the open in a new tab checkbox in RichTextEditor.")]
    public virtual string RichTextEditorOpenInNewTabText => "Open link in a new tab";

    /// <summary>
    /// Gets the name of the orange color in RichTextEditor.
    /// <para>
    /// Default value is 'Orange'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Orange")]
    [Description("Name of the orange color in RichTextEditor.")]
    public virtual string RichTextEditorOrangeColorText => "Orange";

    /// <summary>
    /// Gets the tooltip and accessible name of the Numbered list toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Numbered list'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Numbered list")]
    [Description("Tooltip and accessible name of the Numbered list toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorOrderedListButtonTitle => "Numbered list";

    /// <summary>
    /// Gets the tooltip and accessible name of the Outdent toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Outdent'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Outdent")]
    [Description("Tooltip and accessible name of the Outdent toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorOutdentButtonTitle => "Outdent";

    /// <summary>
    /// Gets the name of the paragraph block style, in the block menu and the footer in RichTextEditor.
    /// <para>
    /// Default value is 'Paragraph'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Paragraph")]
    [Description("Name of the paragraph block style, in the block menu and the footer in RichTextEditor.")]
    public virtual string RichTextEditorParagraphText => "Paragraph";

    /// <summary>
    /// Gets the name of the pink color in RichTextEditor.
    /// <para>
    /// Default value is 'Pink'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Pink")]
    [Description("Name of the pink color in RichTextEditor.")]
    public virtual string RichTextEditorPinkColorText => "Pink";

    /// <summary>
    /// Gets the message shown when inserting before previewing in RichTextEditor.
    /// <para>
    /// Default value is 'Preview an image before inserting it.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Preview an image before inserting it.")]
    [Description("Message shown when inserting before previewing in RichTextEditor.")]
    public virtual string RichTextEditorPreviewBeforeInsertText => "Preview an image before inserting it.";

    /// <summary>
    /// Gets the text of the image preview button in RichTextEditor.
    /// <para>
    /// Default value is 'Preview'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Preview")]
    [Description("Text of the image preview button in RichTextEditor.")]
    public virtual string RichTextEditorPreviewButtonText => "Preview";

    /// <summary>
    /// Gets the tooltip and accessible name of the Print toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Print'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Print")]
    [Description("Tooltip and accessible name of the Print toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorPrintButtonTitle => "Print";

    /// <summary>
    /// Gets the name of the red color in RichTextEditor.
    /// <para>
    /// Default value is 'Red'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Red")]
    [Description("Name of the red color in RichTextEditor.")]
    public virtual string RichTextEditorRedColorText => "Red";

    /// <summary>
    /// Gets the tooltip and accessible name of the Redo toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Redo'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Redo")]
    [Description("Tooltip and accessible name of the Redo toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorRedoButtonTitle => "Redo";

    /// <summary>
    /// Gets the label of the image render-as list in RichTextEditor.
    /// <para>
    /// Default value is 'Render as'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Render as")]
    [Description("Label of the image render-as list in RichTextEditor.")]
    public virtual string RichTextEditorRenderAsLabelText => "Render as";

    /// <summary>
    /// Gets the label of the responsive image checkbox in RichTextEditor.
    /// <para>
    /// Default value is 'Responsive image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Responsive image")]
    [Description("Label of the responsive image checkbox in RichTextEditor.")]
    public virtual string RichTextEditorResponsiveImageText => "Responsive image";

    /// <summary>
    /// Gets the footer name of right alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Right aligned'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Right aligned")]
    [Description("Footer name of right alignment in RichTextEditor.")]
    public virtual string RichTextEditorRightAlignedText => "Right aligned";

    /// <summary>
    /// Gets the name of right image alignment in RichTextEditor.
    /// <para>
    /// Default value is 'Right'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Right")]
    [Description("Name of right image alignment in RichTextEditor.")]
    public virtual string RichTextEditorRightText => "Right";

    /// <summary>
    /// Gets the table menu item that opens the table dialog in RichTextEditor.
    /// <para>
    /// Default value is 'Rows and columns…'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rows and columns…")]
    [Description("Table menu item that opens the table dialog in RichTextEditor.")]
    public virtual string RichTextEditorRowsAndColumnsText => "Rows and columns…";

    /// <summary>
    /// Gets the label of the table rows field in RichTextEditor.
    /// <para>
    /// Default value is 'Rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rows")]
    [Description("Label of the table rows field in RichTextEditor.")]
    public virtual string RichTextEditorRowsLabelText => "Rows";

    /// <summary>
    /// Gets the submit button text of the image dialog when editing in RichTextEditor.
    /// <para>
    /// Default value is 'Save image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Save image")]
    [Description("Submit button text of the image dialog when editing in RichTextEditor.")]
    public virtual string RichTextEditorSaveImageSubmitText => "Save image";

    /// <summary>
    /// Gets the submit button text of the link dialog when editing in RichTextEditor.
    /// <para>
    /// Default value is 'Save link'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Save link")]
    [Description("Submit button text of the link dialog when editing in RichTextEditor.")]
    public virtual string RichTextEditorSaveLinkSubmitText => "Save link";

    /// <summary>
    /// Gets the name of the standalone image render option in RichTextEditor.
    /// <para>
    /// Default value is 'Standalone image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Standalone image")]
    [Description("Name of the standalone image render option in RichTextEditor.")]
    public virtual string RichTextEditorStandaloneImageOptionText => "Standalone image";

    /// <summary>
    /// Gets the tooltip and accessible name of the Strikethrough toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Strikethrough'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Strikethrough")]
    [Description("Tooltip and accessible name of the Strikethrough toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorStrikethroughButtonTitle => "Strikethrough";

    /// <summary>
    /// Gets the tooltip and accessible name of the Subscript toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Subscript'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Subscript")]
    [Description("Tooltip and accessible name of the Subscript toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorSubscriptButtonTitle => "Subscript";

    /// <summary>
    /// Gets the tooltip and accessible name of the Superscript toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Superscript'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Superscript")]
    [Description("Tooltip and accessible name of the Superscript toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorSuperscriptButtonTitle => "Superscript";

    /// <summary>
    /// Gets the heading of the table actions section of the table menu in RichTextEditor.
    /// <para>
    /// Default value is 'Table actions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table actions")]
    [Description("Heading of the table actions section of the table menu in RichTextEditor.")]
    public virtual string RichTextEditorTableActionsText => "Table actions";

    /// <summary>
    /// Gets the heading of the table appearance section of the table menu in RichTextEditor.
    /// <para>
    /// Default value is 'Table appearance'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table appearance")]
    [Description("Heading of the table appearance section of the table menu in RichTextEditor.")]
    public virtual string RichTextEditorTableAppearanceText => "Table appearance";

    /// <summary>
    /// Gets the placeholder text format of an inserted table's body cells; {0} is the column number in RichTextEditor.
    /// <para>
    /// Default value is 'Cell {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Cell {0}")]
    [Description("Placeholder text format of an inserted table's body cells; {0} is the column number in RichTextEditor.")]
    public virtual string RichTextEditorTableBodyCellTextFormat => "Cell {0}";

    /// <summary>
    /// Gets the footer name of a table cell in RichTextEditor.
    /// <para>
    /// Default value is 'Table cell'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table cell")]
    [Description("Footer name of a table cell in RichTextEditor.")]
    public virtual string RichTextEditorTableCellText => "Table cell";

    /// <summary>
    /// Gets the placeholder text format of an inserted table's header cells; {0} is the column number in RichTextEditor.
    /// <para>
    /// Default value is 'Header {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Header {0}")]
    [Description("Placeholder text format of an inserted table's header cells; {0} is the column number in RichTextEditor.")]
    public virtual string RichTextEditorTableHeaderCellTextFormat => "Header {0}";

    /// <summary>
    /// Gets the footer name of a table header cell in RichTextEditor.
    /// <para>
    /// Default value is 'Table header'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Table header")]
    [Description("Footer name of a table header cell in RichTextEditor.")]
    public virtual string RichTextEditorTableHeaderText => "Table header";

    /// <summary>
    /// Gets the validation message of the table rows and columns fields in RichTextEditor.
    /// <para>
    /// Default value is 'Enter a whole number from 1 to 20.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Enter a whole number from 1 to 20.")]
    [Description("Validation message of the table rows and columns fields in RichTextEditor.")]
    public virtual string RichTextEditorTableSizeInvalidText => "Enter a whole number from 1 to 20.";

    /// <summary>
    /// Gets the table menu size item format; {0} is the column count and {1} the row count in RichTextEditor.
    /// <para>
    /// Default value is '{0} × {1} table'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} × {1} table")]
    [Description("Table menu size item format; {0} is the column count and {1} the row count in RichTextEditor.")]
    public virtual string RichTextEditorTableSizeTextFormat => "{0} × {1} table";

    /// <summary>
    /// Gets the accessible name of the text color toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Text color'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Text color")]
    [Description("Accessible name of the text color toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorTextColorGroupAriaLabel => "Text color";

    /// <summary>
    /// Gets the accessible name of the text emphasis toolbar group in RichTextEditor.
    /// <para>
    /// Default value is 'Text emphasis'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Text emphasis")]
    [Description("Accessible name of the text emphasis toolbar group in RichTextEditor.")]
    public virtual string RichTextEditorTextEmphasisGroupAriaLabel => "Text emphasis";

    /// <summary>
    /// Gets the table menu item that toggles borders in RichTextEditor.
    /// <para>
    /// Default value is 'Toggle borders'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle borders")]
    [Description("Table menu item that toggles borders in RichTextEditor.")]
    public virtual string RichTextEditorToggleBordersText => "Toggle borders";

    /// <summary>
    /// Gets the table menu item that toggles compact spacing in RichTextEditor.
    /// <para>
    /// Default value is 'Toggle compact spacing'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle compact spacing")]
    [Description("Table menu item that toggles compact spacing in RichTextEditor.")]
    public virtual string RichTextEditorToggleCompactSpacingText => "Toggle compact spacing";

    /// <summary>
    /// Gets the table menu item that toggles the header row in RichTextEditor.
    /// <para>
    /// Default value is 'Toggle header row'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle header row")]
    [Description("Table menu item that toggles the header row in RichTextEditor.")]
    public virtual string RichTextEditorToggleHeaderRowText => "Toggle header row";

    /// <summary>
    /// Gets the table menu item that toggles hover rows in RichTextEditor.
    /// <para>
    /// Default value is 'Toggle hover rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle hover rows")]
    [Description("Table menu item that toggles hover rows in RichTextEditor.")]
    public virtual string RichTextEditorToggleHoverRowsText => "Toggle hover rows";

    /// <summary>
    /// Gets the table menu item that toggles striped rows in RichTextEditor.
    /// <para>
    /// Default value is 'Toggle striped rows'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Toggle striped rows")]
    [Description("Table menu item that toggles striped rows in RichTextEditor.")]
    public virtual string RichTextEditorToggleStripedRowsText => "Toggle striped rows";

    /// <summary>
    /// Gets the accessible name of the formatting toolbar in RichTextEditor.
    /// <para>
    /// Default value is 'Rich text formatting toolbar'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Rich text formatting toolbar")]
    [Description("Accessible name of the formatting toolbar in RichTextEditor.")]
    public virtual string RichTextEditorToolbarAriaLabel => "Rich text formatting toolbar";

    /// <summary>
    /// Gets the tooltip and accessible name of the Underline toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Underline'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Underline")]
    [Description("Tooltip and accessible name of the Underline toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorUnderlineButtonTitle => "Underline";

    /// <summary>
    /// Gets the tooltip and accessible name of the Undo toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Undo'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Undo")]
    [Description("Tooltip and accessible name of the Undo toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorUndoButtonTitle => "Undo";

    /// <summary>
    /// Gets the tooltip and accessible name of the Bulleted list toolbar button in RichTextEditor.
    /// <para>
    /// Default value is 'Bulleted list'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Bulleted list")]
    [Description("Tooltip and accessible name of the Bulleted list toolbar button in RichTextEditor.")]
    public virtual string RichTextEditorUnorderedListButtonTitle => "Bulleted list";

    /// <summary>
    /// Gets the message shown when the uploaded image cannot be loaded in RichTextEditor.
    /// <para>
    /// Default value is 'The uploaded image could not be loaded.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("The uploaded image could not be loaded.")]
    [Description("Message shown when the uploaded image cannot be loaded in RichTextEditor.")]
    public virtual string RichTextEditorUploadedImageLoadFailedText => "The uploaded image could not be loaded.";

    /// <summary>
    /// Gets the text of the upload image tab in RichTextEditor.
    /// <para>
    /// Default value is 'Upload image'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Upload image")]
    [Description("Text of the upload image tab in RichTextEditor.")]
    public virtual string RichTextEditorUploadImageTabText => "Upload image";

    /// <summary>
    /// Gets the text of the image upload progress bar in RichTextEditor.
    /// <para>
    /// Default value is 'Uploading'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Uploading")]
    [Description("Text of the image upload progress bar in RichTextEditor.")]
    public virtual string RichTextEditorUploadingText => "Uploading";

    /// <summary>
    /// Gets the label of the image width field in RichTextEditor.
    /// <para>
    /// Default value is 'Width (px)'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Width (px)")]
    [Description("Label of the image width field in RichTextEditor.")]
    public virtual string RichTextEditorWidthLabelText => "Width (px)";

    /// <summary>
    /// Gets the footer word count format; {0} is the count in RichTextEditor.
    /// <para>
    /// Default value is '{0} words'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} words")]
    [Description("Footer word count format; {0} is the count in RichTextEditor.")]
    public virtual string RichTextEditorWordCountTextFormat => "{0} words";

    /// <summary>
    /// Gets the name of the yellow color in RichTextEditor.
    /// <para>
    /// Default value is 'Yellow'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Yellow")]
    [Description("Name of the yellow color in RichTextEditor.")]
    public virtual string RichTextEditorYellowColorText => "Yellow";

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
    /// Gets the text shown when a SortableList is empty.
    /// <para>
    /// Default value is 'No records to display'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No records to display")]
    [Description("Text shown when a SortableList is empty.")]
    public virtual string SortableListEmptyText => "No records to display";

    /// <summary>
    /// Gets the screen-reader text of the Spinner.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Screen-reader text of the Spinner.")]
    public virtual string SpinnerVisuallyHiddenText => "Loading...";

    /// <summary>
    /// Gets the text shown when a Table has no rows.
    /// <para>
    /// Default value is 'No records to display'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No records to display")]
    [Description("Text shown when a Table has no rows.")]
    public virtual string TableEmptyText => "No records to display";

    /// <summary>
    /// Gets the text shown for a tab without a title.
    /// <para>
    /// Default value is 'No Title'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No Title")]
    [Description("Text shown for a tab without a title.")]
    public virtual string TabsEmptyTitleText => "No Title";

    /// <summary>
    /// Gets the TagInput message shown when a value is not one of the suggestions and custom values are not allowed.
    /// <para>
    /// Default value is 'Choose a value from the suggestions.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Choose a value from the suggestions.")]
    [Description("TagInput message shown when a value is not one of the suggestions and custom values are not allowed.")]
    public virtual string TagInputCustomValueNotAllowedText => "Choose a value from the suggestions.";

    /// <summary>
    /// Gets the format of the TagInput message shown when a value is already a tag. Placeholder {0} is the value.
    /// <para>
    /// Default value is '“{0}” is already added.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("“{0}” is already added.")]
    [Description("Format of the TagInput message shown when a value is already a tag. Placeholder {0} is the value.")]
    public virtual string TagInputDuplicateTagTextFormat => "“{0}” is already added.";

    /// <summary>
    /// Gets the text shown when TagInput finds no suggestion.
    /// <para>
    /// Default value is 'No suggestions found.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("No suggestions found.")]
    [Description("Text shown when TagInput finds no suggestion.")]
    public virtual string TagInputEmptyText => "No suggestions found.";

    /// <summary>
    /// Gets the text shown while TagInput loads suggestions.
    /// <para>
    /// Default value is 'Loading...'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Loading...")]
    [Description("Text shown while TagInput loads suggestions.")]
    public virtual string TagInputLoadingText => "Loading...";

    /// <summary>
    /// Gets the format of the TagInput message shown when a value is too long. Placeholder {0} is the maximum length.
    /// <para>
    /// Default value is 'A tag can be up to {0} characters.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("A tag can be up to {0} characters.")]
    [Description("Format of the TagInput message shown when a value is too long. Placeholder {0} is the maximum length.")]
    public virtual string TagInputMaxLengthTextFormat => "A tag can be up to {0} characters.";

    /// <summary>
    /// Gets the format of the TagInput message shown when the tag limit is reached. Placeholder {0} is the maximum number of tags.
    /// <para>
    /// Default value is 'You can add up to {0} tags.'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("You can add up to {0} tags.")]
    [Description("Format of the TagInput message shown when the tag limit is reached. Placeholder {0} is the maximum number of tags.")]
    public virtual string TagInputMaxTagsTextFormat => "You can add up to {0} tags.";

    /// <summary>
    /// Gets the format of the accessible name of a TagInput tag's remove button. Placeholder {0} is the tag.
    /// <para>
    /// Default value is 'Remove tag: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Remove tag: {0}")]
    [Description("Format of the accessible name of a TagInput tag's remove button. Placeholder {0} is the tag.")]
    public virtual string TagInputRemoveTagAriaLabelFormat => "Remove tag: {0}";

    /// <summary>
    /// Gets the accessible name of the TagInput suggestion list.
    /// <para>
    /// Default value is 'Suggestions'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Suggestions")]
    [Description("Accessible name of the TagInput suggestion list.")]
    public virtual string TagInputSuggestionListAriaLabel => "Suggestions";

    /// <summary>
    /// Gets the format of the TagInput screen-reader announcement when tags are added. Placeholder {0} is the added tags.
    /// <para>
    /// Default value is '{0} added'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} added")]
    [Description("Format of the TagInput screen-reader announcement when tags are added. Placeholder {0} is the added tags.")]
    public virtual string TagInputTagAddedTextFormat => "{0} added";

    /// <summary>
    /// Gets the format of the TagInput count shown once the tag limit is reached. Placeholder {0} is the number of tags and {1} the maximum.
    /// <para>
    /// Default value is '{0} of {1} tags'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} of {1} tags")]
    [Description("Format of the TagInput count shown once the tag limit is reached. Placeholder {0} is the number of tags and {1} the maximum.")]
    public virtual string TagInputTagCountTextFormat => "{0} of {1} tags";

    /// <summary>
    /// Gets the format of the TagInput screen-reader announcement when a tag is removed. Placeholder {0} is the tag.
    /// <para>
    /// Default value is '{0} removed'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} removed")]
    [Description("Format of the TagInput screen-reader announcement when a tag is removed. Placeholder {0} is the tag.")]
    public virtual string TagInputTagRemovedTextFormat => "{0} removed";

    /// <summary>
    /// Gets the format of the TagInput screen-reader announcement when Backspace selects the last tag. Placeholder {0} is the tag.
    /// <para>
    /// Default value is '{0} selected, press Backspace again to remove it'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("{0} selected, press Backspace again to remove it")]
    [Description("Format of the TagInput screen-reader announcement when Backspace selects the last tag. Placeholder {0} is the tag.")]
    public virtual string TagInputTagSelectedTextFormat => "{0} selected, press Backspace again to remove it";

    /// <summary>
    /// Gets the format of the TagInput message listing the values of a paste or a multi-value entry that were not added. Placeholder {0} is each value that was not added, with its reason.
    /// <para>
    /// Default value is 'Not added: {0}'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Not added: {0}")]
    [Description("Format of the TagInput message listing the values of a paste or a multi-value entry that were not added. Placeholder {0} is each value that was not added, with its reason.")]
    public virtual string TagInputValuesNotAddedTextFormat => "Not added: {0}";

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
