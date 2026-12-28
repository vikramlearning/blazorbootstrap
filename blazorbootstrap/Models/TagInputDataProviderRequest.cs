namespace BlazorBootstrap;

/// <summary>
/// The request a <see cref="TagInput" /> passes to its <c>TagInput.DataProvider</c>.
/// </summary>
[AddedVersion("4.2.0")]
public class TagInputDataProviderRequest
{
    #region Properties, Indexers

    /// <summary>
    /// Gets the token that is cancelled when the request is no longer needed: for a search, when the user types again, commits,
    /// presses Escape or the component is disposed; for a lookup made while checking a committed value, when the component is disposed.
    /// Exceptions your provider throws for any other reason, including its own timeouts, are reported as unhandled exceptions.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the token that is cancelled when the request is no longer needed: for a search, when the user types again, commits, presses Escape or the component is disposed; for a lookup made while checking a committed value, when the component is disposed.")]
    public CancellationToken CancellationToken { get; init; }

    /// <summary>
    /// Gets the text the user typed, trimmed.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the text the user typed, trimmed.")]
    public string Text { get; init; } = string.Empty;

    #endregion
}
