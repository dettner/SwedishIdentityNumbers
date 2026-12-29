namespace SwedishIdentityNumbers.Parsing;

/// <summary>
/// The kinds of Swedish identity numbers, as a set: which kinds a caller accepts, or the one kind a number is.
/// </summary>
[Flags]
internal enum IdentityNumberKinds
{
    None = 0,
    Personnummer = 1,
    Samordningsnummer = 2,
    Organisationsnummer = 4,
    Individual = Personnummer | Samordningsnummer,
    Any = Individual | Organisationsnummer,
}
