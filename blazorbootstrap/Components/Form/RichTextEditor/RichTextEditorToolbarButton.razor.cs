namespace BlazorBootstrap;

public partial class RichTextEditorToolbarButton : BlazorBootstrapComponentBase
{
    #region Methods

    private async Task OnClickAsync()
    {
        if (Disabled)
            return;

        await Parent?.OnToolbarButtonClickAsync(Id!, Item)!;
    }

    #endregion

    #region Properties, Indexers

    private IconName iconName => Item.ToIconName();

    private string? label => Parent?.GetToolbarButtonTitle(Item) ?? Item.ToIconLabel();

    /// <summary>
    /// Gets or sets a value indicating whether the button is disabled.
    /// <para>
    /// Default is <c>false</c>.
    /// </para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(false)]
    [Description("Gets or sets whether the toolbar button is disabled. When true, its command cannot be invoked.")]
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the toolbar item associated with the button.
    /// <para>
    /// Default is <see cref="RichTextEditorToolbarItem.None"/>.
    /// </para>
    /// </summary>
    [AddedVersion("4.0.0")]
    [DefaultValue(RichTextEditorToolbarItem.None)]
    [Description("Gets or sets the toolbar command represented by this button.")]
    [EditorRequired, Parameter]
    public RichTextEditorToolbarItem Item { get; set; } = RichTextEditorToolbarItem.None;

    [CascadingParameter(Name = "RichTextEditor")]
    private RichTextEditor? Parent { get; set; }

    #endregion
}
