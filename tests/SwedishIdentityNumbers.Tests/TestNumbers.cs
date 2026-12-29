using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The numbers that the tests are written around. None of them belongs to a person: they are examples from
/// Skatteverket's own publications and test numbers that Skatteverket has set aside; see TestData/README.md.
/// </summary>
internal static class TestNumbers
{
    /// <summary>
    /// The example in Skatteverket's brochure SKV 704: a man born on 23 August 1964, with the birth number 323. It is
    /// also one of the official test numbers.
    /// </summary>
    public const string Personnummer = "196408233234";

    /// <summary>
    /// The example in Skatteverket's description of the samordningsnummer: a man born on 3 October 1970, with the
    /// individual number 239.
    /// </summary>
    public const string Samordningsnummer = "197010632391";

    /// <summary>Skatteverket's own organisationsnummer, 202100-5448.</summary>
    public const string Organisationsnummer = "2021005448";

    /// <summary>The date that the tests read and write ten-digit numbers as of, unless they are about the date itself.</summary>
    public static readonly DateOnly ReferenceDate = new(2026, 12, 29);

    public static IReadOnlyList<string> OfficialPersonnummer { get; } = Load("testpersonnummer.txt");

    public static IReadOnlyList<string> OfficialSamordningsnummer { get; } = Load("testsamordningsnummer.txt");

    /// <summary>Reads a date written as in the test tables, for example 2026-12-29.</summary>
    public static DateOnly Date(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string[] Load(string fileName) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "TestData", fileName));
}
