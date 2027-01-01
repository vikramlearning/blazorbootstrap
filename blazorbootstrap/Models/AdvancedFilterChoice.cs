namespace BlazorBootstrap;

/// <summary>
/// One value a user can pick for an advanced filter field.
/// </summary>
/// <param name="Value">
/// The value stored in the filter, in the form <see cref="AdvancedFilterCondition.Values" /> describes, such as <c>42</c> or <c>Paid</c>.
/// </param>
/// <param name="Text">The text shown to the user.</param>
[AddedVersion("4.2.0")]
public record AdvancedFilterChoice(string Value, string Text);
