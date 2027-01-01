namespace BlazorBootstrap;

public enum FilterOperator
{
    None,

    /// <summary>
    /// Satisfied if the current value equals the specified value.
    /// </summary>
    Equals,

    /// <summary>
    /// Satisfied if the current value does not equal the specified value.
    /// </summary>
    NotEquals,

    /// <summary>
    /// Satisfied if the current value is less than the specified value.
    /// </summary>
    LessThan,

    /// <summary>
    /// Satisfied if the current value is less than or equal to the specified value.
    /// </summary>
    LessThanOrEquals,

    /// <summary>
    /// Satisfied if the current value is greater than the specified value.
    /// </summary>
    GreaterThan,

    /// <summary>
    /// Satisfied if the current value is greater than or equal to the specified value.
    /// </summary>
    GreaterThanOrEquals,

    /// <summary>
    /// Satisfied if the current value contains the specified value.
    /// </summary>
    Contains,

    /// <summary>
    /// Satisfied if the current value starts with the specified value.
    /// </summary>
    StartsWith,

    /// <summary>
    /// Satisfied if the current value ends with the specified value.
    /// </summary>
    EndsWith,

    /// <summary>
    /// Satisfied if the current value does not contain the specified value.
    /// </summary>
    DoesNotContain,

    /// <summary>
    /// Satisfied if the current value is null.
    /// </summary>
    IsNull,

    /// <summary>
    /// Satisfied if the current value is <see cref="string.Empty" />.
    /// </summary>
    IsEmpty,

    /// <summary>
    /// Satisfied if the current value is not null.
    /// </summary>
    IsNotNull,

    /// <summary>
    /// Satisfied if the current value is not <see cref="string.Empty" />.
    /// </summary>
    IsNotEmpty,

    /// <summary>
    /// Clear the current filter.
    /// </summary>
    Clear,

    /// <summary>
    /// Satisfied if the current value lies between two specified values, both included.
    /// Used by an advanced filter; the <see cref="Grid{TItem}" /> and <see cref="AutoComplete{TItem}" /> filters do not support it.
    /// </summary>
    Between,

    /// <summary>
    /// Satisfied if the current value equals any of the specified values.
    /// Used by an advanced filter; the <see cref="Grid{TItem}" /> and <see cref="AutoComplete{TItem}" /> filters do not support it.
    /// </summary>
    In,

    /// <summary>
    /// Satisfied if the current value equals none of the specified values.
    /// Used by an advanced filter; the <see cref="Grid{TItem}" /> and <see cref="AutoComplete{TItem}" /> filters do not support it.
    /// </summary>
    NotIn
}
