using BlazorBootstrap.Demo.RCL.Models.Showcase.HelpDesk;
using BlazorBootstrap.Demo.RCL.Services.Showcase.HelpDesk;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorBootstrap.Demo.RCL.Components.Pages.Showcase.HelpDesk;

/// <summary>
/// The attach-files field of every Beacon Desk message composer (issue 1432): the customer's Submit a request and reply, and
/// the agent's reply, internal note, and New ticket. It wraps <see cref="DragAndDropFileInput" /> with the help desk's limits
/// (<see cref="HelpDeskState.AttachmentFileTypes" />, <see cref="HelpDeskState.MaxAttachments" />,
/// <see cref="HelpDeskState.MaxAttachmentBytes" />) and hands each file on by name, size, and type only.
/// </summary>
public partial class HelpDeskAttachmentInput : ComponentBase
{
    #region Fields and Constants

    private static readonly string HintText = FormattableString.Invariant(
        $"Images, videos, Word documents, and PDFs. Up to {HelpDeskState.MaxAttachments} files, {HelpDeskState.MaxAttachmentBytes / 1024 / 1024} MB each. Demo only: just the names and sizes are kept; files aren't opened or uploaded.");

    private static readonly string SizeErrorMessage = FormattableString.Invariant(
        $"{{FileName}} wasn't attached: files can be up to {HelpDeskState.MaxAttachmentBytes / 1024 / 1024} MB.");

    private List<HelpDeskAttachment> files = new();

    /// <summary>Changes on <see cref="Clear" />, so the input is rebuilt empty.</summary>
    private int version;

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>Empties the field, after its message is sent.</summary>
    public void Clear()
    {
        files = new List<HelpDeskAttachment>();
        version++;
        StateHasChanged();
    }

    #endregion

    #region Private Methods

    private Task OnFilesChanged(IReadOnlyList<IBrowserFile> chosen)
    {
        files = chosen.Select(file =>
        {
            var type = file.ContentType ?? string.Empty;

            return new HelpDeskAttachment(file.Name, file.Size, type.Length <= HelpDeskState.MaxAttachmentTypeLength ? type : type[..HelpDeskState.MaxAttachmentTypeLength]);
        }).ToList();

        return FilesChanged.InvokeAsync(files);
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>Gets or sets the classes of the field's wrapper.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Gets the chosen files, by name, size, and type.</summary>
    public IReadOnlyList<HelpDeskAttachment> Files => files;

    /// <summary>Gets or sets the callback that receives the chosen files whenever one is added or removed.</summary>
    [Parameter] public EventCallback<IReadOnlyList<HelpDeskAttachment>> FilesChanged { get; set; }

    /// <summary>Gets or sets the input's ID, which the label points to; unique on the page.</summary>
    [Parameter, EditorRequired] public string Id { get; set; } = default!;

    /// <summary>Gets or sets the label, also the drop area's accessible name.</summary>
    [Parameter] public string Label { get; set; } = "Attach files";

    #endregion
}
