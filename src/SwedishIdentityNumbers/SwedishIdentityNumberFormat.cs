namespace SwedishIdentityNumbers;

/// <summary>
/// The ways a <see cref="SwedishIdentityNumber"/> can be written.
/// </summary>
/// <remarks>
/// The twelve-digit forms are unambiguous. The ten-digit forms of a <see cref="Personnummer"/> or a
/// <see cref="Samordningsnummer"/> leave out the century, so the same text means different persons at different times;
/// use them to show a number to people, not to store it.
/// </remarks>
public enum SwedishIdentityNumberFormat
{
    /// <summary>
    /// Twelve digits, for example <c>196408233234</c>. An organisationsnummer gets the prefix 16: <c>162021005448</c>.
    /// </summary>
    TwelveDigits = 0,

    /// <summary>
    /// Twelve digits with a hyphen before the last four, for example <c>19640823-3234</c> and <c>16202100-5448</c>.
    /// </summary>
    TwelveDigitsWithSeparator = 1,

    /// <summary>
    /// Ten digits, for example <c>6408233234</c> and <c>2021005448</c>.
    /// </summary>
    TenDigits = 2,

    /// <summary>
    /// Ten digits with a separator before the last four, for example <c>640823-3234</c> and <c>202100-5448</c>.
    /// The separator of a personnummer or samordningsnummer is a plus sign from the year the person turns 100,
    /// for example <c>640823+3234</c>; otherwise it is a hyphen.
    /// </summary>
    TenDigitsWithSeparator = 3,
}
