using System.Diagnostics;

namespace SwedishIdentityNumbers.Parsing;

/// <summary>
/// Examines a text and decides whether it is a valid Swedish identity number, and of which kind.
/// All parsing and validation in the library ends up here.
/// </summary>
internal static class IdentityNumberParser
{
    /// <summary>Cuts a twelve-digit number into its two leading digits (quotient) and its ten-digit form (remainder).</summary>
    private const long TenDigitModulus = 10_000_000_000;

    private const int DigitsAfterSeparator = 4;
    private const char Hyphen = '-';
    private const char Plus = '+';
    private const char NoSeparator = '\0';

    // In the methods below, TNumber is the type that the caller hands out and acceptedKinds the kinds of number that are
    // of that type. A valid number of an accepted kind can therefore always be cast to TNumber.

    internal static TNumber Parse<TNumber>(string s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds)
        where TNumber : SwedishIdentityNumber
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse<TNumber>(s.AsSpan(), referenceDate, acceptedKinds);
    }

    internal static TNumber Parse<TNumber>(ReadOnlySpan<char> s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds)
        where TNumber : SwedishIdentityNumber
    {
        Examination examination = Examine(s, referenceDate, acceptedKinds);
        return examination.IsValid
            ? (TNumber)examination.CreateNumber()
            : throw new FormatException(Describe(examination, acceptedKinds));
    }

    internal static TNumber? TryParse<TNumber>(ReadOnlySpan<char> s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds)
        where TNumber : SwedishIdentityNumber
    {
        Examination examination = Examine(s, referenceDate, acceptedKinds);
        return examination.IsValid ? (TNumber)examination.CreateNumber() : null;
    }

    internal static bool IsValid(ReadOnlySpan<char> s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds) =>
        Examine(s, referenceDate, acceptedKinds).IsValid;

    internal static SwedishIdentityNumberAnalysis<TNumber> Analyze<TNumber>(
        ReadOnlySpan<char> s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds)
        where TNumber : SwedishIdentityNumber
    {
        Examination examination = Examine(s, referenceDate, acceptedKinds);
        return new SwedishIdentityNumberAnalysis<TNumber>(
            examination.Error,
            examination.IsValid ? (TNumber)examination.CreateNumber() : null,
            examination.ExpectedCheckDigit);
    }

    private static Examination Examine(ReadOnlySpan<char> s, DateOnly? referenceDate, IdentityNumberKinds acceptedKinds)
    {
        Examination examination = Examine(s, referenceDate);
        return examination.IsValid && !acceptedKinds.HasFlag(examination.Kind)
            ? examination.AsUnexpectedKind()
            : examination;
    }

    private static Examination Examine(ReadOnlySpan<char> s, DateOnly? referenceDate)
    {
        s = s.Trim();
        if (s.IsEmpty)
        {
            return Examination.Invalid(SwedishIdentityNumberError.Empty);
        }

        if (!TryReadDigits(s, out long digits, out bool hasCentury, out char separator))
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidFormat);
        }

        long tenDigits = digits % TenDigitModulus;
        int expectedCheckDigit = Luhn.ComputeCheckDigit(tenDigits / 10);

        // The third digit of an organisationsnummer is always at least 2, so that it cannot be taken for a personnummer,
        // where the third and fourth digits are the month. Written with twelve digits, an organisationsnummer begins with 16.
        int thirdAndFourthDigits = (int)(tenDigits / 1_000_000 % 100);
        bool isOrganisationsnummer = thirdAndFourthDigits >= 20
            && (!hasCentury || digits / TenDigitModulus == Organisationsnummer.TwelveDigitPrefix);

        return isOrganisationsnummer
            ? ExamineOrganisationsnummer(tenDigits, separator, expectedCheckDigit)
            : ExamineIndividualIdentityNumber(digits, hasCentury, separator, referenceDate, expectedCheckDigit);
    }

    /// <summary>
    /// Reads ten or twelve digits, optionally with a separator before the last four. Nothing else is accepted.
    /// </summary>
    private static bool TryReadDigits(ReadOnlySpan<char> s, out long digits, out bool hasCentury, out char separator)
    {
        digits = 0;
        hasCentury = s.Length >= 12;
        separator = NoSeparator;

        switch (s.Length)
        {
            case 10 or 12:
                return TryAppendDigits(s, ref digits);

            case 11 or 13:
                separator = s[^(DigitsAfterSeparator + 1)];

                // The plus sign tells the century of a ten-digit number, so it has no place in a twelve-digit number.
                bool isSeparatorAllowed = separator == Hyphen || (separator == Plus && !hasCentury);
                return isSeparatorAllowed
                    && TryAppendDigits(s[..^(DigitsAfterSeparator + 1)], ref digits)
                    && TryAppendDigits(s[^DigitsAfterSeparator..], ref digits);

            default:
                return false;
        }
    }

    private static bool TryAppendDigits(ReadOnlySpan<char> s, ref long digits)
    {
        foreach (char character in s)
        {
            // Only 0 to 9: char.IsDigit would also accept the digits of other scripts.
            if (!char.IsAsciiDigit(character))
            {
                return false;
            }

            digits = (digits * 10) + (character - '0');
        }

        return true;
    }

    private static Examination ExamineOrganisationsnummer(long tenDigits, char separator, int expectedCheckDigit)
    {
        if (separator == Plus)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidFormat);
        }

        int groupNumber = (int)(tenDigits / 1_000_000_000);
        if (groupNumber is 0 or 4)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidGroupNumber, expectedCheckDigit);
        }

        if (tenDigits % 10 != expectedCheckDigit)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidCheckDigit, expectedCheckDigit);
        }

        long twelveDigits = (Organisationsnummer.TwelveDigitPrefix * TenDigitModulus) + tenDigits;
        return Examination.Valid(IdentityNumberKinds.Organisationsnummer, twelveDigits, expectedCheckDigit);
    }

    private static Examination ExamineIndividualIdentityNumber(
        long digits, bool hasCentury, char separator, DateOnly? referenceDate, int expectedCheckDigit)
    {
        long tenDigits = digits % TenDigitModulus;
        int twoDigitYear = (int)(tenDigits / 100_000_000);
        int month = (int)(tenDigits / 1_000_000 % 100);
        int dayDigits = (int)(tenDigits / 10_000 % 100);
        int serialNumber = (int)(tenDigits / 10 % 1000);

        // A samordningsnummer is recognised by its day, which is the day of birth plus 60.
        bool isSamordningsnummer = dayDigits >= Samordningsnummer.DayOffset;
        int day = isSamordningsnummer ? dayDigits - Samordningsnummer.DayOffset : dayDigits;

        int year = hasCentury
            ? ((int)(digits / TenDigitModulus) * 100) + twoDigitYear
            : InferYear(
                twoDigitYear,
                month,
                day,
                isWrittenWithPlus: separator == Plus,
                referenceDate ?? IndividualIdentityNumber.DefaultReferenceDate);
        if (year is < IndividualIdentityNumber.EarliestYearOfBirth or > IndividualIdentityNumber.LatestYearOfBirth)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidCentury, expectedCheckDigit);
        }

        // A samordningsnummer can be given to a person whose date of birth is not fully known. The unknown month or day
        // is then 00, and Skatteverket's own test numbers show that any day up to 31 goes with any month.
        bool isDateValid = isSamordningsnummer
            ? month <= 12 && day <= 31
            : month is >= 1 and <= 12 && day >= 1 && day <= DateTime.DaysInMonth(year, month);
        if (!isDateValid)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidDate, expectedCheckDigit);
        }

        if (serialNumber == 0)
        {
            SwedishIdentityNumberError error = isSamordningsnummer
                ? SwedishIdentityNumberError.InvalidIndividualNumber
                : SwedishIdentityNumberError.InvalidBirthNumber;
            return Examination.Invalid(error, expectedCheckDigit);
        }

        if (tenDigits % 10 != expectedCheckDigit)
        {
            return Examination.Invalid(SwedishIdentityNumberError.InvalidCheckDigit, expectedCheckDigit);
        }

        long twelveDigits = ((long)year * 100_000_000) + (tenDigits % 100_000_000);
        IdentityNumberKinds kind = isSamordningsnummer ? IdentityNumberKinds.Samordningsnummer : IdentityNumberKinds.Personnummer;
        return Examination.Valid(kind, twelveDigits, expectedCheckDigit);
    }

    /// <summary>
    /// Works out the year of birth of a ten-digit number, which only holds the last two digits of the year.
    /// </summary>
    /// <remarks>
    /// By law the hyphen of a personnummer is replaced by a plus sign the year the person turns 100. With a plus sign the
    /// year is therefore the latest one that is at least a hundred years before the reference year. Otherwise it is the
    /// latest year that does not put the date of birth after the reference date: nobody has a number before being born.
    /// An unknown month or day of a samordningsnummer is zero here, and so never puts the date after the reference date.
    /// </remarks>
    private static int InferYear(int twoDigitYear, int month, int day, bool isWrittenWithPlus, DateOnly referenceDate)
    {
        if (isWrittenWithPlus)
        {
            return LatestYearEndingWith(twoDigitYear, latestYear: referenceDate.Year - 100);
        }

        int year = LatestYearEndingWith(twoDigitYear, latestYear: referenceDate.Year);
        bool isAfterReferenceDate = year == referenceDate.Year
            && (month, day).CompareTo((referenceDate.Month, referenceDate.Day)) > 0;
        return isAfterReferenceDate ? year - 100 : year;
    }

    private static int LatestYearEndingWith(int twoDigitYear, int latestYear)
    {
        int yearsBack = (latestYear - twoDigitYear) % 100;
        return latestYear - (yearsBack < 0 ? yearsBack + 100 : yearsBack);
    }

    /// <summary>
    /// Words the reason a text was rejected. The text itself is deliberately left out: an identity number is personal
    /// data and exception messages end up in logs.
    /// </summary>
    private static string Describe(Examination examination, IdentityNumberKinds acceptedKinds)
    {
        string expected = acceptedKinds switch
        {
            IdentityNumberKinds.Personnummer => "personnummer",
            IdentityNumberKinds.Samordningsnummer => "samordningsnummer",
            IdentityNumberKinds.Organisationsnummer => "organisationsnummer",
            IdentityNumberKinds.Individual => "personnummer or samordningsnummer",
            _ => "Swedish identity number",
        };

        string reason = examination.Error switch
        {
            SwedishIdentityNumberError.Empty => "It is empty.",
            SwedishIdentityNumberError.InvalidFormat => "It must be ten or twelve digits, optionally with a separator before the last four.",
            SwedishIdentityNumberError.InvalidCentury => "The century is not valid.",
            SwedishIdentityNumberError.InvalidDate => "The date of birth is not valid.",
            SwedishIdentityNumberError.InvalidBirthNumber => "The birth number 000 is not used.",
            SwedishIdentityNumberError.InvalidIndividualNumber => "The individual number 000 is not used.",
            SwedishIdentityNumberError.InvalidGroupNumber => "The group number is not used.",
            SwedishIdentityNumberError.InvalidCheckDigit => "The check digit is not correct.",
            SwedishIdentityNumberError.UnexpectedKind => examination.Kind switch
            {
                IdentityNumberKinds.Personnummer => "It is a personnummer.",
                IdentityNumberKinds.Samordningsnummer => "It is a samordningsnummer.",
                _ => "It is an organisationsnummer.",
            },
            _ => throw new UnreachableException(),
        };

        return $"The value is not a valid {expected}. {reason}";
    }

    /// <summary>What an examination of a text found: the number it holds, or the first reason it is not valid.</summary>
    private readonly struct Examination
    {
        private Examination(SwedishIdentityNumberError error, IdentityNumberKinds kind, long twelveDigits, int? expectedCheckDigit)
        {
            Error = error;
            Kind = kind;
            TwelveDigits = twelveDigits;
            ExpectedCheckDigit = expectedCheckDigit;
        }

        public SwedishIdentityNumberError Error { get; }

        public bool IsValid => Error == SwedishIdentityNumberError.None;

        /// <summary>Gets the kind of the number. Set when the number is valid, also if the kind is not an accepted one.</summary>
        public IdentityNumberKinds Kind { get; }

        public long TwelveDigits { get; }

        public int? ExpectedCheckDigit { get; }

        public static Examination Valid(IdentityNumberKinds kind, long twelveDigits, int checkDigit) =>
            new(SwedishIdentityNumberError.None, kind, twelveDigits, checkDigit);

        public static Examination Invalid(SwedishIdentityNumberError error, int? expectedCheckDigit = null) =>
            new(error, IdentityNumberKinds.None, twelveDigits: 0, expectedCheckDigit);

        public Examination AsUnexpectedKind() =>
            new(SwedishIdentityNumberError.UnexpectedKind, Kind, TwelveDigits, ExpectedCheckDigit);

        public SwedishIdentityNumber CreateNumber() => Kind switch
        {
            IdentityNumberKinds.Personnummer => new Personnummer(TwelveDigits),
            IdentityNumberKinds.Samordningsnummer => new Samordningsnummer(TwelveDigits),
            IdentityNumberKinds.Organisationsnummer => new Organisationsnummer(TwelveDigits),
            _ => throw new UnreachableException(),
        };
    }
}
