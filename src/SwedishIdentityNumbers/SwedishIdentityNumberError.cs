namespace SwedishIdentityNumbers;

/// <summary>
/// The reason a text is not a valid Swedish identity number, as reported by a
/// <see cref="SwedishIdentityNumberAnalysis{TNumber}"/>.
/// </summary>
/// <remarks>
/// The checks are made in the order of the values, and the first one that fails is reported.
/// </remarks>
public enum SwedishIdentityNumberError
{
    /// <summary>The text is a valid number.</summary>
    None = 0,

    /// <summary>The text is <see langword="null"/>, empty or only white space.</summary>
    Empty = 1,

    /// <summary>
    /// The text is not in one of the <see cref="SwedishIdentityNumber">accepted formats</see>: it has the wrong number of
    /// digits, other characters than digits, or a separator that is misplaced or not allowed.
    /// </summary>
    InvalidFormat = 2,

    /// <summary>
    /// The century is not valid. The year of birth of a personnummer or samordningsnummer must be from 1800 to 2099:
    /// the centuries in use are 18, 19 and 20. Twelve digits that begin with 16 must be an organisationsnummer.
    /// </summary>
    InvalidCentury = 3,

    /// <summary>
    /// The date of birth is not valid. A personnummer must hold a date that exists. A samordningsnummer must hold a month
    /// from 00 to 12 and a day from 60 to 91.
    /// </summary>
    InvalidDate = 4,

    /// <summary>The birth number (födelsenummer) of a personnummer is 000, which is not used.</summary>
    InvalidBirthNumber = 5,

    /// <summary>The individual number (individnummer) of a samordningsnummer is 000, which is not used.</summary>
    InvalidIndividualNumber = 6,

    /// <summary>The group number (gruppnummer) of an organisationsnummer is 0 or 4, which are not used.</summary>
    InvalidGroupNumber = 7,

    /// <summary>
    /// The check digit (kontrollsiffra) is not the one that follows from the other digits.
    /// <see cref="SwedishIdentityNumberAnalysis{TNumber}.ExpectedCheckDigit"/> holds the correct one.
    /// </summary>
    InvalidCheckDigit = 8,

    /// <summary>
    /// The text is a valid Swedish identity number, but not of the kind that was asked for: for example an
    /// organisationsnummer where a personnummer was expected.
    /// </summary>
    UnexpectedKind = 9,
}
