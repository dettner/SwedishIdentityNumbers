namespace SwedishIdentityNumbers;

/// <summary>
/// The legal sex (juridiskt kön) recorded in a <see cref="Personnummer"/> or a <see cref="Samordningsnummer"/>.
/// </summary>
/// <remarks>
/// The second-to-last digit of the number is odd for men and even for women. The values follow ISO/IEC 5218.
/// </remarks>
public enum LegalSex
{
    /// <summary>Not known. This is the default value of the type; no valid number has it.</summary>
    Unknown = 0,

    /// <summary>Male (man).</summary>
    Male = 1,

    /// <summary>Female (kvinna).</summary>
    Female = 2,
}
