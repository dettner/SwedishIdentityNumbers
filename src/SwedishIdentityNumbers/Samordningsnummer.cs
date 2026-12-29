using System.ComponentModel;
using System.Text.Json.Serialization;
using SwedishIdentityNumbers.Serialization;

namespace SwedishIdentityNumbers;

/// <summary>
/// A Swedish coordination number (samordningsnummer), which Skatteverket assigns to persons who need an identity
/// number in Sweden but are not, and have not been, registered in the Swedish population register.
/// </summary>
/// <remarks>
/// <para>
/// A samordningsnummer is built like a <see cref="Personnummer"/>, except that 60 is added to the day of birth:
/// someone born on the 3rd has the day 63. After the date come an individual number (individnummer) of three digits that
/// is odd for men and even for women, and a check digit (kontrollsiffra), as laid down in the Coordination Numbers Act
/// (lagen 2022:1697 om samordningsnummer).
/// </para>
/// <para>
/// When the date of birth of the person is not fully known, the unknown month or day is written as zeros. Such a
/// number is valid, and its <see cref="IndividualIdentityNumber.DateOfBirth"/> is <see langword="null"/>.
/// </para>
/// <para>
/// See <see cref="SwedishIdentityNumber"/> for the accepted formats and for how the century of a ten-digit number is
/// worked out.
/// </para>
/// </remarks>
[JsonConverter(typeof(SwedishIdentityNumberJsonConverter<Samordningsnummer>))]
[TypeConverter(typeof(SwedishIdentityNumberTypeConverter<Samordningsnummer>))]
public sealed partial class Samordningsnummer : IndividualIdentityNumber
{
    /// <summary>What is added to the day of birth, which sets a samordningsnummer apart from a personnummer.</summary>
    internal const int DayOffset = 60;

    internal Samordningsnummer(long twelveDigits)
        : base(twelveDigits)
    {
    }

    /// <summary>
    /// Gets the individual number (individnummer): the three digits before the check digit, from 1 to 999. It is odd for
    /// men and even for women.
    /// </summary>
    public int IndividualNumber => SerialNumber;

    /// <summary>
    /// Creates the samordningsnummer that consists of the given date of birth and individual number, by adding 60 to the
    /// day and adding the check digit.
    /// </summary>
    /// <param name="dateOfBirth">The date of birth, from 1800 to 2099.</param>
    /// <param name="individualNumber">The individual number (individnummer), from 1 to 999.</param>
    /// <returns>The samordningsnummer.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The year of <paramref name="dateOfBirth"/> is not from 1800 to 2099, or <paramref name="individualNumber"/> is not
    /// from 1 to 999.
    /// </exception>
    /// <remarks>
    /// The result is correctly formed, but it may well be the number of a living person. Skatteverket publishes
    /// samordningsnummer that are never assigned to anyone; use them for tests and examples.
    /// </remarks>
    public static Samordningsnummer Create(DateOnly dateOfBirth, int individualNumber) =>
        new(ComposeTwelveDigits(dateOfBirth, DayOffset, individualNumber, nameof(individualNumber)));

    private protected override DateOnly? GetDateOfBirth()
    {
        int day = DayDigits - DayOffset;
        bool isCompleteDate = Month >= 1 && day >= 1 && day <= DateTime.DaysInMonth(Year, Month);
        return isCompleteDate ? new DateOnly(Year, Month, day) : null;
    }
}
