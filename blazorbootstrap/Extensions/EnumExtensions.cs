namespace BlazorBootstrap;

/// <summary>
/// Enum extensions
/// Pattern matching: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching
/// Discard pattern: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#discard-pattern
/// </summary>
public static class EnumExtensions
{
    #region Methods

    public static string ToAlertColorClass(this AlertColor alertColor) =>
        alertColor switch
        {
            AlertColor.Primary => "alert-primary",
            AlertColor.Secondary => "alert-secondary",
            AlertColor.Success => "alert-success",
            AlertColor.Danger => "alert-danger",
            AlertColor.Warning => "alert-warning",
            AlertColor.Info => "alert-info",
            AlertColor.Light => "alert-light",
            AlertColor.Dark => "alert-dark",
            _ => ""
        };

    public static string ToAutoCompleteSizeClass(this AutoCompleteSize autoCompleteSize) =>
        autoCompleteSize switch
        {
            AutoCompleteSize.Large => "form-control-lg",
            AutoCompleteSize.Small => "form-control-sm",
            _ => ""
        };

    public static string ToAvatarColorClass(this AvatarColor avatarColor) =>
        avatarColor switch
        {
            AvatarColor.Primary => "text-bg-primary",
            AvatarColor.Secondary => "text-bg-secondary",
            AvatarColor.Success => "text-bg-success",
            AvatarColor.Danger => "text-bg-danger",
            AvatarColor.Warning => "text-bg-warning",
            AvatarColor.Info => "text-bg-info",
            AvatarColor.Light => "text-bg-light",
            AvatarColor.Dark => "text-bg-dark",
            _ => ""
        };

    public static string ToAvatarShapeClass(this AvatarShape avatarShape) =>
        avatarShape switch
        {
            AvatarShape.Circle => "rounded-circle",
            AvatarShape.Rounded => "rounded",
            AvatarShape.Square => "rounded-0",
            _ => ""
        };

    public static string ToAvatarSizeClass(this AvatarSize avatarSize) =>
        avatarSize switch
        {
            AvatarSize.Small => "bb-avatar-sm",
            AvatarSize.Medium => "bb-avatar-md",
            AvatarSize.Large => "bb-avatar-lg",
            AvatarSize.ExtraLarge => "bb-avatar-xl",
            _ => ""
        };

    public static string ToAvatarStatusClass(this AvatarStatus avatarStatus) =>
        avatarStatus switch
        {
            AvatarStatus.Online => "bg-success",
            AvatarStatus.Away => "bg-warning",
            AvatarStatus.Busy => "bg-danger",
            AvatarStatus.Offline => "bg-secondary",
            _ => ""
        };

    public static string ToBackgroundAndTextClass(this BackgroundColor backgroundColor) =>
        backgroundColor switch
        {
            BackgroundColor.Primary => "bg-primary text-white",
            BackgroundColor.Secondary => "bg-secondary text-white",
            BackgroundColor.Success => "bg-success text-white",
            BackgroundColor.Danger => "bg-danger text-white",
            BackgroundColor.Warning => "bg-warning text-dark",
            BackgroundColor.Info => "bg-info text-dark",
            BackgroundColor.Light => "bg-light text-dark",
            BackgroundColor.Dark => "bg-dark text-white",
            BackgroundColor.Body => "bg-body text-dark",
            BackgroundColor.White => "bg-white text-dark",
            BackgroundColor.Transparent => "bg-transparent text-dark",
            BackgroundColor.BodySecondary => "bg-body-secondary text-body",
            BackgroundColor.BodyTertiary => "bg-body-tertiary text-body",
            _ => ""
        };

    public static string ToBackgroundClass(this BackgroundColor backgroundColor) =>
        backgroundColor switch
        {
            BackgroundColor.Primary => "bg-primary",
            BackgroundColor.Secondary => "bg-secondary",
            BackgroundColor.Success => "bg-success",
            BackgroundColor.Danger => "bg-danger",
            BackgroundColor.Warning => "bg-warning",
            BackgroundColor.Info => "bg-info",
            BackgroundColor.Light => "bg-light",
            BackgroundColor.Dark => "bg-dark",
            BackgroundColor.Body => "bg-body",
            BackgroundColor.White => "bg-white",
            BackgroundColor.Transparent => "bg-transparent",
            BackgroundColor.BodySecondary => "bg-body-secondary",
            BackgroundColor.BodyTertiary => "bg-body-tertiary",
            _ => ""
        };

    public static string ToSplitViewColorClass(this SplitViewColor splitViewColor) =>
        splitViewColor switch
        {
            SplitViewColor.Primary => "bb-split-view-color-primary",
            SplitViewColor.Secondary => "bb-split-view-color-secondary",
            SplitViewColor.Success => "bb-split-view-color-success",
            SplitViewColor.Danger => "bb-split-view-color-danger",
            SplitViewColor.Warning => "bb-split-view-color-warning",
            SplitViewColor.Info => "bb-split-view-color-info",
            SplitViewColor.Light => "bb-split-view-color-light",
            SplitViewColor.Dark => "bb-split-view-color-dark",
            SplitViewColor.Body => "bb-split-view-color-body",
            SplitViewColor.BodySecondary => "bb-split-view-color-body-secondary",
            SplitViewColor.BodyTertiary => "bb-split-view-color-body-tertiary",
            SplitViewColor.Black => "bb-split-view-color-black",
            SplitViewColor.White => "bb-split-view-color-white",
            SplitViewColor.Transparent => "bb-split-view-color-transparent",
            _ => ""
        };

    public static string ToBadgeColorClass(this BadgeColor badgeColor) =>
        badgeColor switch
        {
            BadgeColor.Primary => "text-bg-primary",
            BadgeColor.Secondary => "text-bg-secondary",
            BadgeColor.Success => "text-bg-success",
            BadgeColor.Danger => "text-bg-danger",
            BadgeColor.Warning => "text-bg-warning",
            BadgeColor.Info => "text-bg-info",
            BadgeColor.Light => "text-bg-light",
            BadgeColor.Dark => "text-bg-dark",
            _ => ""
        };

    public static string ToBadgeIndicatorClass(this BadgeIndicatorType badgeIndicatorType) =>
        badgeIndicatorType switch
        {
            BadgeIndicatorType.RoundedPill => "rounded-pill",
            BadgeIndicatorType.RoundedCircle => "rounded-circle",
            _ => "" // default: Top right
        };

    public static string ToBadgePlacementClass(this BadgePlacement badgePlacement) =>
        badgePlacement switch
        {
            BadgePlacement.TopLeft => "top-0 start-0 translate-middle",
            BadgePlacement.TopCenter => "top-0 start-50 translate-middle",
            BadgePlacement.TopRight => "top-0 start-100 translate-middle",
            BadgePlacement.MiddleLeft => "top-50 start-0 translate-middle",
            BadgePlacement.MiddleCenter => "top-50 start-50 translate-middle",
            BadgePlacement.MiddleRight => "top-50 start-100 translate-middle",
            BadgePlacement.BottomLeft => "top-100 start-0 translate-middle",
            BadgePlacement.BottomCenter => "top-100 start-50 translate-middle",
            BadgePlacement.BottomRight => "top-100 start-100 translate-middle",
            _ => "top-0 start-100 translate-middle" // default: Top right
        };

    public static string ToButtonColorClass(this ButtonColor buttonColor) =>
        buttonColor switch
        {
            ButtonColor.Primary => "btn-primary",
            ButtonColor.Secondary => "btn-secondary",
            ButtonColor.Success => "btn-success",
            ButtonColor.Danger => "btn-danger",
            ButtonColor.Warning => "btn-warning",
            ButtonColor.Info => "btn-info",
            ButtonColor.Light => "btn-light",
            ButtonColor.Dark => "btn-dark",
            ButtonColor.Link => "btn-link",
            _ => ""
        };

    public static string? ToChartDatasetDataLabelAlignmentString(this Alignment alignment) =>
        alignment switch
        {
            Alignment.Start => "start",
            Alignment.Center or Alignment.None => "center", // default
            Alignment.End => "end",
            _ => null
        };

    public static string? ToChartDatasetDataLabelAnchorString(this Anchor anchor) =>
        anchor switch
        {
            Anchor.Start => "start",
            Anchor.Center or Anchor.None => "center", // default
            Anchor.End => "end",
            _ => null
        };

    public static string ToDropdownButtonColorClass(this DropdownColor dropdownColor) =>
        dropdownColor switch
        {
            DropdownColor.Primary => "btn-primary",
            DropdownColor.Secondary => "btn-secondary",
            DropdownColor.Success => "btn-success",
            DropdownColor.Danger => "btn-danger",
            DropdownColor.Warning => "btn-warning",
            DropdownColor.Info => "btn-info",
            DropdownColor.Light => "btn-light",
            DropdownColor.Dark => "btn-dark",
            DropdownColor.Link => "btn-link",
            _ => ""
        };

    public static string ToButtonOutlineColorClass(this ButtonColor buttonColor) =>
        buttonColor switch
        {
            ButtonColor.Primary => "btn-outline-primary",
            ButtonColor.Secondary => "btn-outline-secondary",
            ButtonColor.Success => "btn-outline-success",
            ButtonColor.Danger => "btn-outline-danger",
            ButtonColor.Warning => "btn-outline-warning",
            ButtonColor.Info => "btn-outline-info",
            ButtonColor.Light => "btn-outline-light",
            ButtonColor.Dark => "btn-outline-dark",
            ButtonColor.Link => "btn-outline-link",
            _ => ""
        };

    public static string ToButtonGroupSizeClass(this ButtonGroupSize buttonGroupSize) =>
        buttonGroupSize switch
        {
            ButtonGroupSize.Large => "btn-group-lg",
            ButtonGroupSize.Small => "btn-group-sm",
            _ => ""
        };

    public static string ToButtonSizeClass(this ButtonSize buttonSize) =>
        buttonSize switch
        {
            ButtonSize.ExtraSmall => "btn-xs",
            ButtonSize.Small => "btn-sm",
            ButtonSize.Medium => "btn-md",
            ButtonSize.Large => "btn-lg",
            ButtonSize.ExtraLarge => "btn-xl",
            _ => ""
        };

    public static string ToButtonSpinnerSizeClass(this ButtonSize buttonSize) =>
        buttonSize switch
        {
            ButtonSize.ExtraSmall => "xs",
            ButtonSize.Small => "sm",
            ButtonSize.Medium => "md",
            ButtonSize.Large => "lg",
            ButtonSize.ExtraLarge => "xl",
            _ => ""
        };

    public static string ToButtonTypeString(this ButtonType buttonType) =>
        buttonType switch
        {
            ButtonType.Button => "button",
            ButtonType.Submit => "submit",
            ButtonType.Reset => "reset",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="CalendarCompactBreakpoint" /> value to its <c>bb-calendar-compact-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a CalendarCompactBreakpoint value to its bb-calendar-compact-* class.")]
    public static string ToCalendarCompactClass(this CalendarCompactBreakpoint breakpoint) =>
        breakpoint switch
        {
            CalendarCompactBreakpoint.Small => "bb-calendar-compact-sm",
            CalendarCompactBreakpoint.Medium => "bb-calendar-compact-md",
            CalendarCompactBreakpoint.Large => "bb-calendar-compact-lg",
            CalendarCompactBreakpoint.ExtraLarge => "bb-calendar-compact-xl",
            CalendarCompactBreakpoint.ExtraExtraLarge => "bb-calendar-compact-xxl",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="CalendarColor" /> value to the class that tints a marked day: Bootstrap's <c>bg-*-subtle</c>, or none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a CalendarColor value to the class that tints a marked day: Bootstrap's bg-*-subtle, or none.")]
    public static string ToCalendarDayHighlightClass(this CalendarColor calendarColor) =>
        calendarColor switch
        {
            CalendarColor.Primary => "bg-primary-subtle",
            CalendarColor.Secondary => "bg-secondary-subtle",
            CalendarColor.Success => "bg-success-subtle",
            CalendarColor.Danger => "bg-danger-subtle",
            CalendarColor.Warning => "bg-warning-subtle",
            CalendarColor.Info => "bg-info-subtle",
            CalendarColor.Light => "bg-light-subtle",
            CalendarColor.Dark => "bg-dark-subtle",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="CalendarColor" /> value to the class that colors the label of a marked day: Bootstrap's <c>text-*-emphasis</c>, or the secondary text color.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a CalendarColor value to the class that colors the label of a marked day: Bootstrap's text-*-emphasis, or the secondary text color.")]
    public static string ToCalendarDayLabelClass(this CalendarColor calendarColor) =>
        calendarColor switch
        {
            CalendarColor.Primary => "text-primary-emphasis",
            CalendarColor.Secondary => "text-secondary-emphasis",
            CalendarColor.Success => "text-success-emphasis",
            CalendarColor.Danger => "text-danger-emphasis",
            CalendarColor.Warning => "text-warning-emphasis",
            CalendarColor.Info => "text-info-emphasis",
            CalendarColor.Light => "text-light-emphasis",
            CalendarColor.Dark => "text-dark-emphasis",
            _ => "text-body-secondary"
        };

    /// <summary>
    /// Converts a <see cref="CalendarColor" /> value to the classes of an event: Bootstrap's <c>text-bg-*</c>, or the neutral body colors.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a CalendarColor value to the classes of an event: Bootstrap's text-bg-*, or the neutral body colors.")]
    public static string ToCalendarEventColorClass(this CalendarColor calendarColor) =>
        calendarColor switch
        {
            CalendarColor.Primary => "text-bg-primary",
            CalendarColor.Secondary => "text-bg-secondary",
            CalendarColor.Success => "text-bg-success",
            CalendarColor.Danger => "text-bg-danger",
            CalendarColor.Warning => "text-bg-warning",
            CalendarColor.Info => "text-bg-info",
            CalendarColor.Light => "text-bg-light",
            CalendarColor.Dark => "text-bg-dark",
            _ => "bg-body-secondary text-body"
        };

    public static string ToCalloutColorClass(this CalloutColor calloutColor) =>
        calloutColor switch
        {
            CalloutColor.Default => "",
            CalloutColor.Danger => $"bb-callout-danger",
            CalloutColor.Warning => $"bb-callout-warning",
            CalloutColor.Info => $"bb-callout-info",
            CalloutColor.Success => $"bb-callout-success",
            _ => ""
        };

    public static string ToCardColorClass(this CardColor cardColor) =>
        cardColor switch
        {
            CardColor.Primary => "text-bg-primary",
            CardColor.Secondary => "text-bg-secondary",
            CardColor.Success => "text-bg-success",
            CardColor.Danger => "text-bg-danger",
            CardColor.Warning => "text-bg-warning",
            CardColor.Info => "text-bg-info",
            CardColor.Light => "text-bg-light",
            CardColor.Dark => "text-bg-dark",
            _ => ""
        };

    public static string? ToCarouselAutoPlayString(this CarouselAutoPlay autoplay) =>
        autoplay switch
        {
            CarouselAutoPlay.StartOnPageLoad => "carousel",
            CarouselAutoPlay.StartAfterUserInteraction => "true",
            _ => null
        };

    public static string? ToCommandName(this RichTextEditorToolbarItem toolbarItem) =>
        toolbarItem switch
        {
            RichTextEditorToolbarItem.Print => "print",
            RichTextEditorToolbarItem.Undo => "undo",
            RichTextEditorToolbarItem.Redo => "redo",
            RichTextEditorToolbarItem.Paragraph => "paragraph",
            RichTextEditorToolbarItem.Heading1 => "heading1",
            RichTextEditorToolbarItem.Heading2 => "heading2",
            RichTextEditorToolbarItem.Heading3 => "heading3",
            RichTextEditorToolbarItem.Heading4 => "heading4",
            RichTextEditorToolbarItem.Heading5 => "heading5",
            RichTextEditorToolbarItem.Heading6 => "heading6",
            RichTextEditorToolbarItem.Caption => "caption",
            RichTextEditorToolbarItem.FontFamily => "fontName",
            RichTextEditorToolbarItem.FontSize => "fontSize",
            RichTextEditorToolbarItem.Bold => "bold",
            RichTextEditorToolbarItem.Italic => "italic",
            RichTextEditorToolbarItem.Underline => "underline",
            RichTextEditorToolbarItem.Strikethrough => "strikeThrough",
            RichTextEditorToolbarItem.Subscript => "subscript",
            RichTextEditorToolbarItem.Superscript => "superscript",
            RichTextEditorToolbarItem.ClearFormatting => "removeFormat",
            RichTextEditorToolbarItem.AlignLeft => "justifyLeft",
            RichTextEditorToolbarItem.AlignCenter => "justifyCenter",
            RichTextEditorToolbarItem.AlignRight => "justifyRight",
            RichTextEditorToolbarItem.AlignJustify => "justifyFull",
            RichTextEditorToolbarItem.Indent => "indent",
            RichTextEditorToolbarItem.Outdent => "outdent",
            RichTextEditorToolbarItem.OrderedList => "insertOrderedList",
            RichTextEditorToolbarItem.UnorderedList => "insertUnorderedList",
            RichTextEditorToolbarItem.Link => "link",
            RichTextEditorToolbarItem.Image => "image",
            RichTextEditorToolbarItem.Table => "insertTable",
            RichTextEditorToolbarItem.HorizontalRule => "insertHorizontalRule",
            RichTextEditorToolbarItem.Blockquote => "blockquote",
            RichTextEditorToolbarItem.CodeBlock => "codeBlock",
            RichTextEditorToolbarItem.Fullscreen => "fullscreen",
            _ => null
        };

    public static string ToCssString(this Unit unit) =>
        unit switch
        {
            Unit.Em => "em",
            Unit.Percentage => "%",
            Unit.Pt => "pt",
            Unit.Px => "px",
            Unit.Rem => "rem",
            Unit.Vh => "vh",
            Unit.VMax => "vmax",
            Unit.VMin => "vmin",
            Unit.Vw => "vw",
            _ => string.Empty
        };

    public static string ToDialogSizeClass(this DialogSize dialogSize) =>
        dialogSize switch
        {
            DialogSize.Regular => "",
            DialogSize.Small => "modal-sm",
            DialogSize.Large => "modal-lg",
            DialogSize.ExtraLarge => "modal-xl",
            _ => ""
        };

    public static string ToDropdownDirectionClass(this DropdownDirection dropdownDirection) =>
        dropdownDirection switch
        {
            DropdownDirection.Dropdown => "dropdown",
            DropdownDirection.DropdownCentered => "dropdown dropdown-center",
            DropdownDirection.Dropend => "dropend",
            DropdownDirection.Dropup => "dropup",
            DropdownDirection.DropupCentered => "dropup dropup-center",
            DropdownDirection.Dropstart => "dropstart",
            _ => ""
        };

    public static string ToDropdownMenuPositionClass(this DropdownMenuPosition dropdownMenuPosition) =>
        dropdownMenuPosition switch
        {
            DropdownMenuPosition.Start => "dropdown-menu-start",
            DropdownMenuPosition.End => "dropdown-menu-end",
            _ => ""
        };

    public static string ToDropdownButtonSizeClass(this DropdownSize dropdownSize) =>
        dropdownSize switch
        {
            DropdownSize.Small => "btn-sm",
            DropdownSize.Large => "btn-lg",
            _ => ""
        };

    public static string ToEnumIputSizeClass(this EnumInputSize enumInputSize) =>
        enumInputSize switch
        {
            EnumInputSize.Small => "form-select-sm",
            EnumInputSize.Large => "form-select-lg",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="FileInputSize" /> value to its Bootstrap CSS class.
    /// </summary>
    [AddedVersion("4.0.0")]
    [Description("Converts a FileInputSize value to its Bootstrap CSS class.")]
    public static string ToFileInputSizeClass(this FileInputSize fileInputSize) =>
        fileInputSize switch
        {
            FileInputSize.Large => "form-control-lg",
            FileInputSize.Small => "form-control-sm",
            _ => ""
        };

    /// <summary>
    /// Converts an <see cref="InputGroupSize" /> value to its Bootstrap CSS class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts an InputGroupSize value to its Bootstrap CSS class.")]
    public static string ToInputGroupSizeClass(this InputGroupSize inputGroupSize) =>
        inputGroupSize switch
        {
            InputGroupSize.Large => "input-group-lg",
            InputGroupSize.Small => "input-group-sm",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="ListGroupColor" /> value to its Bootstrap <c>list-group-item-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a ListGroupColor value to its Bootstrap list-group-item-* class.")]
    public static string ToListGroupColorClass(this ListGroupColor listGroupColor) =>
        listGroupColor switch
        {
            ListGroupColor.Primary => "list-group-item-primary",
            ListGroupColor.Secondary => "list-group-item-secondary",
            ListGroupColor.Success => "list-group-item-success",
            ListGroupColor.Danger => "list-group-item-danger",
            ListGroupColor.Warning => "list-group-item-warning",
            ListGroupColor.Info => "list-group-item-info",
            ListGroupColor.Light => "list-group-item-light",
            ListGroupColor.Dark => "list-group-item-dark",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="ListGroupHorizontalBreakpoint" /> value to its Bootstrap <c>list-group-horizontal*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a ListGroupHorizontalBreakpoint value to its Bootstrap list-group-horizontal* class.")]
    public static string ToListGroupHorizontalClass(this ListGroupHorizontalBreakpoint breakpoint) =>
        breakpoint switch
        {
            ListGroupHorizontalBreakpoint.Small => "list-group-horizontal-sm",
            ListGroupHorizontalBreakpoint.Medium => "list-group-horizontal-md",
            ListGroupHorizontalBreakpoint.Large => "list-group-horizontal-lg",
            ListGroupHorizontalBreakpoint.ExtraLarge => "list-group-horizontal-xl",
            ListGroupHorizontalBreakpoint.ExtraExtraLarge => "list-group-horizontal-xxl",
            _ => "list-group-horizontal"
        };

    /// <summary>
    /// Converts a <see cref="PopoverColor" /> value to its <c>bb-popover-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a PopoverColor value to its bb-popover-* class.")]
    public static string ToPopoverColorClass(this PopoverColor popoverColor) =>
        popoverColor switch
        {
            PopoverColor.Primary => "bb-popover-primary",
            PopoverColor.Secondary => "bb-popover-secondary",
            PopoverColor.Success => "bb-popover-success",
            PopoverColor.Danger => "bb-popover-danger",
            PopoverColor.Warning => "bb-popover-warning",
            PopoverColor.Info => "bb-popover-info",
            PopoverColor.Light => "bb-popover-light",
            PopoverColor.Dark => "bb-popover-dark",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="NavbarColor" /> value to its Bootstrap <c>text-bg-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a NavbarColor value to its Bootstrap text-bg-* class.")]
    public static string ToNavbarColorClass(this NavbarColor navbarColor) =>
        navbarColor switch
        {
            NavbarColor.Primary => "text-bg-primary",
            NavbarColor.Secondary => "text-bg-secondary",
            NavbarColor.Success => "text-bg-success",
            NavbarColor.Danger => "text-bg-danger",
            NavbarColor.Warning => "text-bg-warning",
            NavbarColor.Info => "text-bg-info",
            NavbarColor.Light => "text-bg-light",
            NavbarColor.Dark => "text-bg-dark",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="NavbarContainer" /> value to its Bootstrap container class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a NavbarContainer value to its Bootstrap container class.")]
    public static string ToNavbarContainerClass(this NavbarContainer navbarContainer) =>
        navbarContainer switch
        {
            NavbarContainer.Default => "container",
            NavbarContainer.Small => "container-sm",
            NavbarContainer.Medium => "container-md",
            NavbarContainer.Large => "container-lg",
            NavbarContainer.ExtraLarge => "container-xl",
            NavbarContainer.ExtraExtraLarge => "container-xxl",
            _ => "container-fluid"
        };

    /// <summary>
    /// Converts a <see cref="NavbarExpand" /> value to its Bootstrap <c>navbar-expand-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a NavbarExpand value to its Bootstrap navbar-expand-* class.")]
    public static string ToNavbarExpandClass(this NavbarExpand navbarExpand) =>
        navbarExpand switch
        {
            NavbarExpand.Small => "navbar-expand-sm",
            NavbarExpand.Medium => "navbar-expand-md",
            NavbarExpand.Large => "navbar-expand-lg",
            NavbarExpand.ExtraLarge => "navbar-expand-xl",
            NavbarExpand.ExtraExtraLarge => "navbar-expand-xxl",
            NavbarExpand.Always => "navbar-expand",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="NavbarPlacement" /> value to its Bootstrap position class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a NavbarPlacement value to its Bootstrap position class.")]
    public static string ToNavbarPlacementClass(this NavbarPlacement navbarPlacement) =>
        navbarPlacement switch
        {
            NavbarPlacement.FixedTop => "fixed-top",
            NavbarPlacement.FixedBottom => "fixed-bottom",
            NavbarPlacement.StickyTop => "sticky-top",
            NavbarPlacement.StickyBottom => "sticky-bottom",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="NavbarTheme" /> value to its Bootstrap <c>data-bs-theme</c> attribute value.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a NavbarTheme value to its Bootstrap data-bs-theme attribute value.")]
    public static string? ToNavbarThemeAttribute(this NavbarTheme navbarTheme) =>
        navbarTheme switch
        {
            NavbarTheme.Light => "light",
            NavbarTheme.Dark => "dark",
            _ => null
        };

    public static string ToIconColorClass(this IconColor iconColor) =>
        iconColor switch
        {
            IconColor.Primary => "text-primary",
            IconColor.Secondary => "text-secondary",
            IconColor.Success => "text-success",
            IconColor.Danger => "text-danger",
            IconColor.Warning => "text-warning",
            IconColor.Info => "text-info",
            IconColor.Light => "text-light",
            IconColor.Dark => "text-dark",
            IconColor.Body => "text-body",
            IconColor.Muted => "text-muted",
            IconColor.White => "text-white",
            _ => ""
        };

    public static IconName ToIconName(this RichTextEditorToolbarItem toolbarItem) =>
        toolbarItem switch
        {
            RichTextEditorToolbarItem.Print => IconName.Printer,
            RichTextEditorToolbarItem.Undo => IconName.ArrowCounterclockwise,
            RichTextEditorToolbarItem.Redo => IconName.ArrowClockwise,
            RichTextEditorToolbarItem.Bold => IconName.TypeBold,
            RichTextEditorToolbarItem.Italic => IconName.TypeItalic,
            RichTextEditorToolbarItem.Underline => IconName.TypeUnderline,
            RichTextEditorToolbarItem.Strikethrough => IconName.TypeStrikethrough,
            RichTextEditorToolbarItem.Subscript => IconName.Subscript,
            RichTextEditorToolbarItem.Superscript => IconName.Superscript,
            RichTextEditorToolbarItem.AlignLeft => IconName.TextLeft,
            RichTextEditorToolbarItem.AlignCenter => IconName.TextCenter,
            RichTextEditorToolbarItem.AlignRight => IconName.TextRight,
            RichTextEditorToolbarItem.AlignJustify => IconName.Justify,
            RichTextEditorToolbarItem.Indent => IconName.TextIndentLeft,
            RichTextEditorToolbarItem.Outdent => IconName.TextIndentRight,
            RichTextEditorToolbarItem.OrderedList => IconName.ListOl,
            RichTextEditorToolbarItem.UnorderedList => IconName.ListUl,
            RichTextEditorToolbarItem.Link => IconName.Link45Deg,
            RichTextEditorToolbarItem.Image => IconName.Image,
            RichTextEditorToolbarItem.HorizontalRule => IconName.Hr,
            RichTextEditorToolbarItem.Table => IconName.Table,
            RichTextEditorToolbarItem.Blockquote => IconName.Quote,
            RichTextEditorToolbarItem.CodeBlock => IconName.Code,
            RichTextEditorToolbarItem.ClearFormatting => IconName.Eraser,
            RichTextEditorToolbarItem.Fullscreen => IconName.Fullscreen,
            _ => IconName.Type
        };

    public static string ToIconLabel(this RichTextEditorToolbarItem toolbarItem) =>
        toolbarItem switch
        {
            RichTextEditorToolbarItem.Print => "Print",
            RichTextEditorToolbarItem.Undo => "Undo",
            RichTextEditorToolbarItem.Redo => "Redo",
            RichTextEditorToolbarItem.Bold => "Bold",
            RichTextEditorToolbarItem.Italic => "Italic",
            RichTextEditorToolbarItem.Underline => "Underline",
            RichTextEditorToolbarItem.Strikethrough => "Strikethrough",
            RichTextEditorToolbarItem.Subscript => "Subscript",
            RichTextEditorToolbarItem.Superscript => "Superscript",
            RichTextEditorToolbarItem.AlignLeft => "Align left",
            RichTextEditorToolbarItem.AlignCenter => "Align center",
            RichTextEditorToolbarItem.AlignRight => "Align right",
            RichTextEditorToolbarItem.AlignJustify => "Align justify",
            RichTextEditorToolbarItem.Indent => "Indent",
            RichTextEditorToolbarItem.Outdent => "Outdent",
            RichTextEditorToolbarItem.OrderedList => "Numbered list",
            RichTextEditorToolbarItem.UnorderedList => "Bulleted list",
            RichTextEditorToolbarItem.Link => "Insert link",
            RichTextEditorToolbarItem.Image => "Insert image",
            RichTextEditorToolbarItem.HorizontalRule => "Insert horizontal rule",
            RichTextEditorToolbarItem.Table => "Insert table",
            RichTextEditorToolbarItem.Blockquote => "Blockquote",
            RichTextEditorToolbarItem.CodeBlock => "Code block",
            RichTextEditorToolbarItem.ClearFormatting => "Clear formatting",
            RichTextEditorToolbarItem.Fullscreen => "Fullscreen",
            _ => Regex.Replace(toolbarItem.ToString(), "([a-z])([A-Z])", "$1 $2")
        };

    public static string ToModalFullscreenClass(this ModalFullscreen modalFullscreen) =>
        modalFullscreen switch
        {
            ModalFullscreen.Disabled => "",
            ModalFullscreen.Always => "modal-fullscreen",
            ModalFullscreen.SmallDown => "modal-fullscreen-sm-down",
            ModalFullscreen.MediumDown => "modal-fullscreen-md-down",
            ModalFullscreen.LargeDown => "modal-fullscreen-lg-down",
            ModalFullscreen.ExtraLargeDown => "modal-fullscreen-xl-down",
            ModalFullscreen.ExtraExtraLargeDown => "modal-fullscreen-xxl-down",
            _ => ""
        };

    public static string ToModalHeaderColorClass(this ModalType modalType) =>
        modalType switch
        {
            ModalType.Primary => "text-bg-primary border-bottom border-primary",
            ModalType.Secondary => "text-bg-secondary border-bottom border-secondary",
            ModalType.Success => "text-bg-success border-bottom border-success",
            ModalType.Danger => "text-bg-danger border-bottom border-danger",
            ModalType.Warning => "text-bg-warning border-bottom border-warning",
            ModalType.Info => "text-bg-info border-bottom border-info",
            ModalType.Light => "text-bg-light border-bottom",
            ModalType.Dark => "text-bg-dark border-bottom border-dark",
            _ => ""
        };

    public static string ToModalSizeClass(this ModalSize modalSize) =>
        modalSize switch
        {
            ModalSize.Regular => "",
            ModalSize.Small => "modal-sm",
            ModalSize.Large => "modal-lg",
            ModalSize.ExtraLarge => "modal-xl",
            _ => ""
        };

    public static string ToOffcanvasPlacementClass(this Placement placement) =>
        placement switch
        {
            Placement.Start => "offcanvas-start",
            Placement.End => "offcanvas-end",
            Placement.Top => "offcanvas-top",
            _ => "offcanvas-bottom"
        };

    public static string ToOffcanvasSizeClass(this OffcanvasSize offcanvasSize) =>
        offcanvasSize switch
        {
            OffcanvasSize.Regular => "",
            OffcanvasSize.Small => "bb-offcanvas-sm",
            OffcanvasSize.Large => "bb-offcanvas-lg",
            _ => ""
        };

    public static string ToPaginationAlignmentClass(this Alignment alignment) =>
        alignment switch
        {
            Alignment.Start => "justify-content-start",
            Alignment.Center => "justify-content-center",
            Alignment.End => "justify-content-end",
            _ => ""
        };

    public static string ToPaginationSizeClass(this PaginationSize paginationSize) =>
        paginationSize switch
        {
            PaginationSize.Small => "pagination-sm",
            PaginationSize.Large => "pagination-lg",
            _ => ""
        };

    public static string ToPlaceholderAnimationClass(this PlaceholderAnimation placeholderAnimation) =>
        placeholderAnimation switch
        {
            PlaceholderAnimation.Glow => "placeholder-glow",
            PlaceholderAnimation.Wave => "placeholder-wave",
            _ => ""
        };

    public static string ToPlaceholderColorClass(this PlaceholderColor placeholderColor) =>
        placeholderColor switch
        {
            PlaceholderColor.Primary => "bg-primary",
            PlaceholderColor.Secondary => "bg-secondary",
            PlaceholderColor.Success => "bg-success",
            PlaceholderColor.Danger => "bg-danger",
            PlaceholderColor.Warning => "bg-warning",
            PlaceholderColor.Info => "bg-info",
            PlaceholderColor.Light => "bg-light",
            PlaceholderColor.Dark => "bg-dark",
            _ => ""
        };

    public static string ToPlaceholderSizeClass(this PlaceholderSize placeholderSize) =>
        placeholderSize switch
        {
            PlaceholderSize.ExtraSmall => "placeholder-xs",
            PlaceholderSize.Small => "placeholder-sm",
            PlaceholderSize.Large => "placeholder-lg",
            _ => ""
        };

    public static string ToPlaceholderWidthClass(this PlaceholderWidth placeholderWidth) =>
        placeholderWidth switch
        {
            PlaceholderWidth.Col1 => "col-1",
            PlaceholderWidth.Col2 => "col-2",
            PlaceholderWidth.Col3 => "col-3",
            PlaceholderWidth.Col4 => "col-4",
            PlaceholderWidth.Col5 => "col-5",
            PlaceholderWidth.Col6 => "col-6",
            PlaceholderWidth.Col7 => "col-7",
            PlaceholderWidth.Col8 => "col-8",
            PlaceholderWidth.Col9 => "col-9",
            PlaceholderWidth.Col10 => "col-10",
            PlaceholderWidth.Col11 => "col-11",
            PlaceholderWidth.Col12 => "col-12",
            _ => ""
        };

    public static string ToPositionClass(this Position position) =>
        position switch
        {
            Position.Static => BootstrapClass.PositionAbsolute,
            Position.Relative => BootstrapClass.PositionRelative,
            Position.Absolute => BootstrapClass.PositionAbsolute,
            Position.Fixed => BootstrapClass.PositionFixed,
            Position.Sticky => BootstrapClass.PositionSticky,
            _ => ""
        };

    public static string ToProgressColorClass(this ProgressColor progressColor) =>
        progressColor switch
        {
            ProgressColor.Primary => "bg-primary",
            ProgressColor.Secondary => "bg-secondary",
            ProgressColor.Success => "bg-success",
            ProgressColor.Danger => "bg-danger",
            ProgressColor.Warning => "bg-warning",
            ProgressColor.Info => "bg-info",
            ProgressColor.Dark => "bg-dark",
            _ => ""
        };

    public static object ToSortableListPullMode(this SortableListPullMode sortableListPullMode) =>
        sortableListPullMode switch
        {
            SortableListPullMode.True => true,
            SortableListPullMode.False => false,
            SortableListPullMode.Clone => "clone",
            //SortableListPullMode.Array => "array",
            _ => null!
        };

    public static object ToSortableListPutMode(this SortableListPutMode sortableListPutMode) =>
        sortableListPutMode switch
        {
            SortableListPutMode.True => true,
            SortableListPutMode.False => false,
            //SortableListPullMode.Array => "array",
            _ => null!
        };

    public static string ToSpinnerColorClass(this SpinnerColor spinnerColor) =>
        spinnerColor switch
        {
            SpinnerColor.Primary => "text-primary",
            SpinnerColor.Secondary => "text-secondary",
            SpinnerColor.Success => "text-success",
            SpinnerColor.Danger => "text-danger",
            SpinnerColor.Warning => "text-warning",
            SpinnerColor.Info => "text-info",
            SpinnerColor.Light => "text-light",
            SpinnerColor.Dark => "text-dark",
            _ => ""
        };

    public static string ToSpinnerSizeClass(this SpinnerSize spinnerSize) =>
        spinnerSize switch
        {
            SpinnerSize.Small => "sm",
            SpinnerSize.Medium => "md",
            SpinnerSize.Large => "lg",
            SpinnerSize.ExtraLarge => "xl",
            _ => "md"
        };

    public static string ToSpinnerTypeClass(this SpinnerType spinnerType) =>
        spinnerType switch
        {
            SpinnerType.Border => "spinner-border",
            SpinnerType.Grow => "spinner-grow",
            SpinnerType.Dots => "spinner-dots",
            _ => "spinner-border"
        };

    /// <summary>
    /// Converts a <see cref="TableBorderColor" /> value to its Bootstrap <c>border-*</c> class; <see cref="TableBorderColor.None" /> needs none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TableBorderColor value to its Bootstrap border-* class; None needs none.")]
    public static string ToTableBorderColorClass(this TableBorderColor borderColor) =>
        borderColor switch
        {
            TableBorderColor.Primary => "border-primary",
            TableBorderColor.PrimarySubtle => "border-primary-subtle",
            TableBorderColor.Secondary => "border-secondary",
            TableBorderColor.SecondarySubtle => "border-secondary-subtle",
            TableBorderColor.Success => "border-success",
            TableBorderColor.SuccessSubtle => "border-success-subtle",
            TableBorderColor.Danger => "border-danger",
            TableBorderColor.DangerSubtle => "border-danger-subtle",
            TableBorderColor.Warning => "border-warning",
            TableBorderColor.WarningSubtle => "border-warning-subtle",
            TableBorderColor.Info => "border-info",
            TableBorderColor.InfoSubtle => "border-info-subtle",
            TableBorderColor.Light => "border-light",
            TableBorderColor.LightSubtle => "border-light-subtle",
            TableBorderColor.Dark => "border-dark",
            TableBorderColor.DarkSubtle => "border-dark-subtle",
            TableBorderColor.Black => "border-black",
            TableBorderColor.White => "border-white",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TableColor" /> value to its Bootstrap <c>table-*</c> variant class; <see cref="TableColor.None" /> needs none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TableColor value to its Bootstrap table-* variant class; None needs none.")]
    public static string ToTableColorClass(this TableColor tableColor) =>
        tableColor switch
        {
            TableColor.Primary => "table-primary",
            TableColor.Secondary => "table-secondary",
            TableColor.Success => "table-success",
            TableColor.Danger => "table-danger",
            TableColor.Warning => "table-warning",
            TableColor.Info => "table-info",
            TableColor.Light => "table-light",
            TableColor.Dark => "table-dark",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TableResponsiveBreakpoint" /> value to its Bootstrap <c>table-responsive-*</c> class; <see cref="TableResponsiveBreakpoint.None" /> needs none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TableResponsiveBreakpoint value to its Bootstrap table-responsive-* class; None needs none.")]
    public static string ToTableResponsiveClass(this TableResponsiveBreakpoint breakpoint) =>
        breakpoint switch
        {
            TableResponsiveBreakpoint.Small => "table-responsive-sm",
            TableResponsiveBreakpoint.Medium => "table-responsive-md",
            TableResponsiveBreakpoint.Large => "table-responsive-lg",
            TableResponsiveBreakpoint.ExtraLarge => "table-responsive-xl",
            TableResponsiveBreakpoint.ExtraExtraLarge => "table-responsive-xxl",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TableVerticalAlignment" /> value to its Bootstrap <c>align-*</c> class; <see cref="TableVerticalAlignment.None" /> needs none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TableVerticalAlignment value to its Bootstrap align-* class; None needs none.")]
    public static string ToTableVerticalAlignmentClass(this TableVerticalAlignment alignment) =>
        alignment switch
        {
            TableVerticalAlignment.Top => "align-top",
            TableVerticalAlignment.Middle => "align-middle",
            TableVerticalAlignment.Bottom => "align-bottom",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TagInputColor" /> value to the Bootstrap <c>text-bg-*</c> class of its tags.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Converts a TagInputColor value to the Bootstrap text-bg-* class of its tags.")]
    public static string ToTagInputColorClass(this TagInputColor tagInputColor) =>
        tagInputColor switch
        {
            TagInputColor.Primary => "text-bg-primary",
            TagInputColor.Secondary => "text-bg-secondary",
            TagInputColor.Success => "text-bg-success",
            TagInputColor.Danger => "text-bg-danger",
            TagInputColor.Warning => "text-bg-warning",
            TagInputColor.Info => "text-bg-info",
            TagInputColor.Light => "text-bg-light",
            TagInputColor.Dark => "text-bg-dark",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TagInputSize" /> value to its Bootstrap <c>form-control-*</c> class; <see cref="TagInputSize.Default" /> needs none.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Converts a TagInputSize value to its Bootstrap form-control-* class; Default needs none.")]
    public static string ToTagInputSizeClass(this TagInputSize tagInputSize) =>
        tagInputSize switch
        {
            TagInputSize.Large => "form-control-lg",
            TagInputSize.Small => "form-control-sm",
            _ => ""
        };

    public static string ToTargetString(this Target target) =>
        target switch
        {
            Target.Blank => "_blank",
            Target.Parent => "_parent",
            Target.Top => "_top",
            Target.Self => "_self",
            _ => ""
        };

    public static string ToTextAlignmentClass(this Alignment alignment) =>
        alignment switch
        {
            BlazorBootstrap.Alignment.Start => "text-start",
            BlazorBootstrap.Alignment.Center => "text-center",
            BlazorBootstrap.Alignment.End => "text-end",
            _ => ""
        };

    public static string ToTextColorClass(this TextColor textColor) =>
        textColor switch
        {
            TextColor.Primary => "text-primary",
            TextColor.Secondary => "text-secondary",
            TextColor.Success => "text-success",
            TextColor.Danger => "text-danger",
            TextColor.Warning => "text-warning",
            TextColor.Info => "text-info",
            TextColor.Light => "text-light",
            TextColor.Dark => "text-dark",
            TextColor.Body => "text-body",
            TextColor.Muted => "text-muted",
            TextColor.White => "text-white",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TimelineCollapseBreakpoint" /> value to its <c>bb-timeline-collapse-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TimelineCollapseBreakpoint value to its bb-timeline-collapse-* class.")]
    public static string ToTimelineCollapseClass(this TimelineCollapseBreakpoint breakpoint) =>
        breakpoint switch
        {
            TimelineCollapseBreakpoint.Small => "bb-timeline-collapse-sm",
            TimelineCollapseBreakpoint.Medium => "bb-timeline-collapse-md",
            TimelineCollapseBreakpoint.Large => "bb-timeline-collapse-lg",
            TimelineCollapseBreakpoint.ExtraLarge => "bb-timeline-collapse-xl",
            TimelineCollapseBreakpoint.ExtraExtraLarge => "bb-timeline-collapse-xxl",
            _ => ""
        };

    /// <summary>
    /// Converts a <see cref="TimelineColor" /> value to the classes of a dot or icon marker: Bootstrap's <c>text-bg-*</c>, or the neutral marker.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TimelineColor value to the classes of a dot or icon marker: Bootstrap's text-bg-*, or the neutral marker.")]
    public static string ToTimelineMarkerColorClass(this TimelineColor timelineColor) =>
        timelineColor switch
        {
            TimelineColor.Primary => "text-bg-primary",
            TimelineColor.Secondary => "text-bg-secondary",
            TimelineColor.Success => "text-bg-success",
            TimelineColor.Danger => "text-bg-danger",
            TimelineColor.Warning => "text-bg-warning",
            TimelineColor.Info => "text-bg-info",
            TimelineColor.Light => "text-bg-light",
            TimelineColor.Dark => "text-bg-dark",
            _ => "bb-timeline-marker-neutral"
        };

    /// <summary>
    /// Converts a <see cref="TimelineOrientation" /> value to its <c>bb-timeline-*</c> class.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TimelineOrientation value to its bb-timeline-* class.")]
    public static string ToTimelineOrientationClass(this TimelineOrientation orientation) =>
        orientation == TimelineOrientation.Horizontal ? "bb-timeline-horizontal" : "bb-timeline-vertical";

    /// <summary>
    /// Converts a <see cref="TimelinePlacement" /> value to its <c>bb-timeline-*</c> classes; <see cref="TimelinePlacement.Start" /> needs none.
    /// </summary>
    [AddedVersion("4.1.0")]
    [Description("Converts a TimelinePlacement value to its bb-timeline-* classes; Start needs none.")]
    public static string ToTimelinePlacementClass(this TimelinePlacement placement) =>
        placement switch
        {
            TimelinePlacement.End => "bb-timeline-end",
            TimelinePlacement.Alternate => "bb-timeline-alternate",
            TimelinePlacement.AlternateReverse => "bb-timeline-alternate bb-timeline-alternate-reverse",
            _ => ""
        };

    public static string? ToTooltipColorClass(this TooltipColor tooltipColor) =>
        tooltipColor switch
        {
            TooltipColor.Primary => "bb-tooltip-primary",
            TooltipColor.Secondary => "bb-tooltip-secondary",
            TooltipColor.Success => "bb-tooltip-success",
            TooltipColor.Danger => "bb-tooltip-danger",
            TooltipColor.Warning => "bb-tooltip-warning",
            TooltipColor.Info => "bb-tooltip-info",
            TooltipColor.Light => "bb-tooltip-light",
            TooltipColor.Dark => "bb-tooltip-dark",
            _ => null
        };

    public static string ToTooltipPlacementName(this TooltipPlacement tooltipPlacement) =>
        tooltipPlacement switch
        {
            TooltipPlacement.Auto => "auto",
            TooltipPlacement.Right => "right",
            TooltipPlacement.Bottom => "bottom",
            TooltipPlacement.Left => "left",
            _ => "top"
        };

    public static string ToToastBackgroundColorClass(this ToastType toastType) =>
        toastType switch
        {
            ToastType.Primary => "bg-primary",
            ToastType.Secondary => "bg-secondary",
            ToastType.Success => "bg-success",
            ToastType.Danger => "bg-danger",
            ToastType.Warning => "bg-warning",
            ToastType.Info => "bg-info",
            ToastType.Light => "bg-light",
            ToastType.Dark => "bg-dark",
            _ => ""
        };

    public static string ToToastsPlacementClass(this ToastsPlacement toastsPlacement) =>
        toastsPlacement switch
        {
            ToastsPlacement.TopLeft => "top-0 start-0",
            ToastsPlacement.TopCenter => "top-0 start-50 translate-middle-x",
            ToastsPlacement.TopRight => "top-0 end-0",
            ToastsPlacement.MiddleLeft => "top-50 start-0 translate-middle-y",
            ToastsPlacement.MiddleCenter => "top-50 start-50 translate-middle",
            ToastsPlacement.MiddleRight => "top-50 end-0 translate-middle-y",
            ToastsPlacement.BottomLeft => "bottom-0 start-0",
            ToastsPlacement.BottomCenter => "bottom-0 start-50 translate-middle-x",
            ToastsPlacement.BottomRight => "bottom-0 end-0",
            _ => "top-0 end-0" // default: Top right
        };

    public static string ToToastTextColorClass(this ToastType toastType) =>
        toastType switch
        {
            ToastType.Primary
                or ToastType.Secondary
                or ToastType.Success
                or ToastType.Danger
                or ToastType.Dark => "text-white",
            ToastType.Warning
                or ToastType.Info
                or ToastType.Light => "text-dark",
            _ => ""
        };

    #endregion
}
