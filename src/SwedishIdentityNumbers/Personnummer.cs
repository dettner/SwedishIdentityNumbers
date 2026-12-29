using System.ComponentModel;
using System.Text.Json.Serialization;
using SwedishIdentityNumbers.Serialization;

namespace SwedishIdentityNumbers;

/// <summary>
/// A Swedish personal identity number (personnummer), which Skatteverket assigns to everyone who is registered in the
/// Swedish population register.
/// </summary>
/// <remarks>
/// <para>
/// A personnummer consists of the date of birth (födelsetid), a birth number (födelsenummer) of three digits that is
/// odd for men and even for women, and a check digit (kontrollsiffra), as laid down in section 18 of the Population
/// Registration Act (folkbokföringslagen 1991:481). The date of birth and the legal sex are all that can be read from it.
/// </para>
/// <para>
/// See <see cref="SwedishIdentityNumber"/> for the accepted formats and for how the century of a ten-digit number is
/// worked out.
/// </para>
/// </remarks>
[JsonConverter(typeof(SwedishIdentityNumberJsonConverter<Personnummer>))]
[TypeConverter(typeof(SwedishIdentityNumberTypeConverter<Personnummer>))]
public sealed partial class Personnummer : IndividualIdentityNumber
{
    internal Personnummer(long twelveDigits)
        : base(twelveDigits)
    {
    }

    /// <summary>Gets the date of birth (födelsetid) that the number holds. A personnummer always holds a date that exists.</summary>
    /// <remarks>
    /// This is the date in the number. It is normally the day the person was born, but a number can be given another
    /// day of the same month when all numbers for the right day have been used.
    /// </remarks>
    public new DateOnly DateOfBirth => new(Year, Month, DayDigits);

    /// <summary>
    /// Gets the birth number (födelsenummer): the three digits before the check digit, from 1 to 999. It is odd for men
    /// and even for women.
    /// </summary>
    public int BirthNumber => SerialNumber;

    /// <summary>Creates the personnummer that consists of the given date of birth and birth number, by adding the check digit.</summary>
    /// <param name="dateOfBirth">The date of birth, from 1800 to 2099.</param>
    /// <param name="birthNumber">The birth number (födelsenummer), from 1 to 999.</param>
    /// <returns>The personnummer.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The year of <paramref name="dateOfBirth"/> is not from 1800 to 2099, or <paramref name="birthNumber"/> is not from
    /// 1 to 999.
    /// </exception>
    /// <remarks>
    /// The result is correctly formed, but it may well be the number of a living person. Skatteverket publishes
    /// personnummer that are never assigned to anyone; use them for tests and examples.
    /// </remarks>
    public static Personnummer Create(DateOnly dateOfBirth, int birthNumber) =>
        new(ComposeTwelveDigits(dateOfBirth, dayOffset: 0, birthNumber, nameof(birthNumber)));

    private protected override DateOnly? GetDateOfBirth() => DateOfBirth;
}
