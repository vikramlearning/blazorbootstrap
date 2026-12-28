namespace BlazorBootstrap;

/// <summary>
/// The suggestions a <c>TagInput.DataProvider</c> returns.
/// </summary>
[AddedVersion("4.2.0")]
public class TagInputDataProviderResult
{
    #region Properties, Indexers

    /// <summary>
    /// Gets the suggested values. Values already added as tags are left out of the list.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Gets the suggested values. Values already added as tags are left out of the list.")]
    public IEnumerable<string>? Data { get; init; }

    #endregion
}
