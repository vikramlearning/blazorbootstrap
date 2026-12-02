namespace BlazorBootstrap;

public partial class DragAndDropFileInput : FileInputBase
{
    #region Fields and Constants

    private int dragDepth;

    #endregion

    #region Methods

    #region Protected Methods

    protected void OnDragEnter(DragEventArgs _)
    {
        dragDepth++;
    }

    protected void OnDragLeave(DragEventArgs _)
    {
        dragDepth = Math.Max(0, dragDepth - 1);
    }

    protected void OnDrop(DragEventArgs _)
    {
        dragDepth = 0;
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the contextual background color of the drag-and-drop area.
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(BackgroundColor.None)]
    [Description("Gets or sets the Bootstrap contextual background color of the drop area. The color is applied while the area is not using its default background.")]
    [Parameter]
    public BackgroundColor BackgroundColor { get; set; } = BackgroundColor.None;

    protected override string? ClassNames =>
        BuildClassNames(Class,
            ("bb-drag-and-drop-file-input", true),
            (BackgroundColor.ToBackgroundClass(), BackgroundColor != BackgroundColor.None),
            ("bb-drag-and-drop-file-input--dragging", dragDepth > 0));

    /// <summary>
    /// Gets or sets the visible text of the drop area.
    /// <para>
    /// Default value is 'Drop files here or tap to browse'.
    /// </para>
    /// </summary>
    [AddedVersion("4.2.0")]
    [DefaultValue("Drop files here or tap to browse")]
    [Description("Gets or sets the visible text of the drop area.")]
    [Parameter]
    public string DropAreaText { get; set; } = "Drop files here or tap to browse";

    private string dropAreaText => GetText(nameof(DropAreaText), DropAreaText, t => t.DragAndDropFileInputDropAreaText);

    #endregion
}
