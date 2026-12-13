namespace BlazorBootstrap;

/// <summary>
/// Returns the suggestions a <see cref="TagInput" /> shows for the text the user typed.
/// </summary>
/// <param name="request">The typed text and a cancellation token.</param>
[AddedVersion("4.2.0")]
public delegate Task<TagInputDataProviderResult> TagInputDataProviderDelegate(TagInputDataProviderRequest request);
