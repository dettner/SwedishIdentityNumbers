using System.ComponentModel;
using System.Text.Json.Serialization;
using SwedishIdentityNumbers.Serialization;

namespace SwedishIdentityNumbers;

/// <summary>
/// The identity number of an individual, that is, of a natural person: a <see cref="Personnummer"/> or a
/// <see cref="Samordningsnummer"/>.
/// </summary>
/// <remarks>
/// Use this type where either kind of number is accepted, which is the usual case when a person is to be identified.
/// The two kinds are built in the same way: the date of birth, three digits that are odd for men and even for women,
/// and a check digit. See <see cref="SwedishIdentityNumber"/> for the accepted formats.
/// </remarks>
[JsonConverter(typeof(SwedishIdentityNumberJsonConverter<IndividualIdentityNumber>))]
[TypeConverter(typeof(SwedishIdentityNumberTypeConverter<IndividualIdentityNumber>))]
public abstract partial class IndividualIdentityNumber : SwedishIdentityNumber
{
    /// <summary>The first year of birth a number can hold: Skatteverket states that the century is 18, 19 or 20.</summary>
    internal const int EarliestYearOfBirth = 1800;

    /// <summary>The last year of birth a number can hold, for as long as 20 is the last century in use.</summary>
    internal const int LatestYearOfBirth = 2099;

    /// <summary>The last of the numbers that the three digits before the check digit can be. The first is 1: 000 is not used.</summary>
    private const int LastSerialNumber = 999;

    private protected IndividualIdentityNumber(long twelveDigits)
        : base(twelveDigits)
    {
    }

    /// <summary>
    /// Gets the date that a ten-digit number is read and written as of when the caller gives none: today's date in the
    /// local time zone.
    /// </summary>
    internal static DateOnly DefaultReferenceDate => DateOnly.FromDateTime(DateTime.Now);

    /// <summary>
    /// Gets the date of birth (födelsetid) that the number holds, or <see langword="null"/> when it does not hold a
    /// complete date, which can be the case for a <see cref="Samordningsnummer"/>.
    /// </summary>
    /// <remarks>
    /// This is the date in the number. It is normally the day the person was born, but a number can be given another
    /// day of the same month when all numbers for the right day have been used.
    /// </remarks>
    public DateOnly? DateOfBirth => GetDateOfBirth();

    /// <summary>
    /// Gets the legal sex (juridiskt kön) that the number holds: the second-to-last digit is odd for men and even for
    /// women.
    /// </summary>
    public LegalSex LegalSex => SerialNumber % 2 == 0 ? LegalSex.Female : LegalSex.Male;

    private protected sealed override SwedishIdentityNumberFormat DefaultFormat => SwedishIdentityNumberFormat.TwelveDigits;

    private protected int Year => (int)(TwelveDigits / 100_000_000);

    private protected int Month => (int)(TwelveDigits / 1_000_000 % 100);

    /// <summary>Gets the two digits for the day as they stand in the number, which is not always a day of the month.</summary>
    private protected int DayDigits => (int)(TwelveDigits / 10_000 % 100);

    /// <summary>Gets the three digits before the check digit.</summary>
    private protected int SerialNumber => (int)(TwelveDigits / 10 % 1000);

    /// <summary>
    /// Puts together a number from a date of birth and the three digits before the check digit, and adds the check
    /// digit, which is computed from the nine digits that follow the century.
    /// </summary>
    /// <param name="dateOfBirth">The date of birth.</param>
    /// <param name="dayOffset">What the kind of number adds to the day of birth.</param>
    /// <param name="serialNumber">The three digits before the check digit, as a number.</param>
    /// <param name="serialNumberParameterName">What the caller's own caller knows <paramref name="serialNumber"/> as.</param>
    private protected static long ComposeTwelveDigits(
        DateOnly dateOfBirth, int dayOffset, int serialNumber, string serialNumberParameterName)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dateOfBirth.Year, EarliestYearOfBirth, nameof(dateOfBirth));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dateOfBirth.Year, LatestYearOfBirth, nameof(dateOfBirth));
        ArgumentOutOfRangeException.ThrowIfLessThan(serialNumber, 1, serialNumberParameterName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(serialNumber, LastSerialNumber, serialNumberParameterName);

        long yearAndMonth = ((long)dateOfBirth.Year * 100) + dateOfBirth.Month;
        long withoutCheckDigit = (((yearAndMonth * 100) + dateOfBirth.Day + dayOffset) * 1000) + serialNumber;
        return (withoutCheckDigit * 10) + Luhn.ComputeCheckDigit(withoutCheckDigit % 1_000_000_000);
    }

    private protected abstract DateOnly? GetDateOfBirth();

    /// <summary>
    /// By law the hyphen is replaced by a plus sign the year a person turns 100.
    /// </summary>
    private protected sealed override char GetTenDigitSeparator(DateOnly? referenceDate) =>
        (referenceDate ?? DefaultReferenceDate).Year - Year >= 100 ? '+' : '-';
}
