namespace BlazorBootstrap;

/// <summary>
/// Defines the supported sizes for a <see cref="TagInput" />.
/// </summary>
public enum TagInputSize
{
    /// <summary>
    /// Indicates the default tag input size.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Indicates the default tag input size.")]
    Default,

    /// <summary>
    /// Indicates a small tag input.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Indicates a small tag input.")]
    Small,

    /// <summary>
    /// Indicates a large tag input.
    /// </summary>
    [AddedVersion("4.2.0")]
    [Description("Indicates a large tag input.")]
    Large
}
