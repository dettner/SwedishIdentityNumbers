using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The library is compared, over a large number of texts, with a second implementation of the same rules. It is written
/// at the end of this file, for obviousness and not for speed. Two implementations that are written differently
/// rarely have the same mistake.
/// </summary>
public class ReferenceImplementationTests
{
    private static readonly string[] Separators = [string.Empty, "-", "+"];

    [Fact]
    public void Twelve_digit_texts_are_judged_as_by_the_reference_implementation()
    {
        Dictionary<string, int> countByKind = [];

        foreach (string text in TwelveDigitTexts())
        {
            Type? expectedKind = ReferenceImplementation.KindOf(text);

            SwedishIdentityNumber? number = SwedishIdentityNumber.Analyze(text).Number;

            if (expectedKind != number?.GetType())
            {
                Assert.Fail($"{text}: expected {expectedKind?.Name ?? "not valid"}, but was {number?.GetType().Name ?? "not valid"}.");
            }

            string kind = expectedKind?.Name ?? "not valid";
            countByKind[kind] = countByKind.GetValueOrDefault(kind) + 1;
        }

        // The texts are of no use unless there are plenty of each kind among them.
        Assert.True(countByKind[nameof(Personnummer)] > 10_000);
        Assert.True(countByKind[nameof(Samordningsnummer)] > 10_000);
        Assert.True(countByKind[nameof(Organisationsnummer)] > 10_000);
        Assert.True(countByKind["not valid"] > 100_000);
    }

    [Fact]
    public void Ten_digit_texts_get_the_century_that_the_reference_implementation_gives_them()
    {
        DateOnly[] referenceDates =
        [
            new(1999, 12, 31), new(2000, 1, 1), new(2000, 2, 29), new(2024, 2, 29), new(2026, 12, 29), new(2026, 12, 31),
            new(2027, 1, 1), new(2064, 8, 23), new(2099, 12, 31), new(2100, 2, 28), new(2100, 3, 1),
        ];
        IEnumerable<string> officialNumbers = TestNumbers.OfficialPersonnummer
            .Where((_, index) => index % 20 == 0)
            .Concat(TestNumbers.OfficialSamordningsnummer);

        int validCount = 0;
        int notValidCount = 0;

        foreach (string officialNumber in officialNumbers)
        {
            string tenDigits = officialNumber[2..];

            foreach (DateOnly referenceDate in referenceDates)
            {
                foreach (string separator in Separators)
                {
                    string text = tenDigits.Insert(6, separator);
                    int year = ReferenceImplementation.YearOfBirth(tenDigits, isWrittenWithPlus: separator == "+", referenceDate);
                    string twelveDigits = string.Create(CultureInfo.InvariantCulture, $"{year / 100}{tenDigits}");
                    string? expected = ReferenceImplementation.KindOf(twelveDigits) is null ? null : twelveDigits;

                    SwedishIdentityNumber? number = IndividualIdentityNumber.Analyze(text, referenceDate).Number;

                    if (expected != number?.ToString())
                    {
                        Assert.Fail($"{text} as of {referenceDate:O}: expected {expected ?? "not valid"}, but was {number?.ToString() ?? "not valid"}.");
                    }

                    _ = expected is null ? notValidCount++ : validCount++;
                }
            }
        }

        // Most are valid in the century they are given; those that hold a leap day are not in every century.
        Assert.True(validCount > 100_000);
        Assert.True(notValidCount > 10);
    }

    [Fact]
    public void Arbitrary_text_is_judged_the_same_by_every_method_and_makes_none_of_them_fail()
    {
        Random random = new(20261229);
        int validCount = 0;

        for (int iteration = 0; iteration < 300_000; iteration++)
        {
            string text = iteration % 2 == 0 ? ArbitraryText(random) : AlteredOfficialNumber(random);
            DateOnly referenceDate = TestNumbers.ReferenceDate;

            SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(text, referenceDate);
            bool isParsed = SwedishIdentityNumber.TryParse(text, referenceDate, out SwedishIdentityNumber? number);

            // One answer, whichever way the question is put.
            Assert.Equal(analysis.IsValid, isParsed);
            Assert.Equal(analysis.Number, number);
            Assert.Equal(isParsed, SwedishIdentityNumber.IsValid(text, referenceDate));
            Assert.Equal(isParsed, SwedishIdentityNumber.IsValid(text.AsSpan(), referenceDate));
            Assert.Equal(analysis.Error, SwedishIdentityNumber.Analyze(text.AsSpan(), referenceDate).Error);
            Assert.Equal(
                analysis.Error is SwedishIdentityNumberError.Empty or SwedishIdentityNumberError.InvalidFormat,
                analysis.ExpectedCheckDigit is null);

            // Each more specific type accepts the number exactly when it is of that type.
            Assert.Equal(number is IndividualIdentityNumber, IndividualIdentityNumber.IsValid(text, referenceDate));
            Assert.Equal(number is Personnummer, Personnummer.IsValid(text, referenceDate));
            Assert.Equal(number is Samordningsnummer, Samordningsnummer.IsValid(text, referenceDate));
            Assert.Equal(number is Organisationsnummer, Organisationsnummer.IsValid(text, referenceDate));

            if (number is not null)
            {
                validCount++;
                Assert.Equal(number, SwedishIdentityNumber.Parse(text, referenceDate));
                Assert.Equal(number, SwedishIdentityNumber.Parse(number.ToString()));
                Assert.Equal(number, SwedishIdentityNumber.Parse(number.ToString(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator)));
            }
            else if (iteration % 25 == 0)
            {
                Assert.Throws<FormatException>(() => SwedishIdentityNumber.Parse(text, referenceDate));
            }
        }

        // An altered official number is often still a number, so both outcomes are well covered.
        Assert.True(validCount > 10_000);
    }

    /// <summary>
    /// Every combination of some interesting values for each part of a twelve-digit number, with the right check digit
    /// and with a wrong one: more than a million texts.
    /// </summary>
    private static IEnumerable<string> TwelveDigitTexts()
    {
        string[] leadingPairs = ["00", "15", "16", "17", "18", "19", "20", "21", "99"];
        string[] twoDigitYears = ["00", "24", "40", "64", "99"];
        IEnumerable<int> months = Enumerable.Range(0, 30).Concat([60, 99]);
        string[] serialNumbers = ["000", "001", "238", "999"];

        foreach (string leadingPair in leadingPairs)
        {
            foreach (string twoDigitYear in twoDigitYears)
            {
                foreach (int month in months)
                {
                    for (int day = 0; day <= 99; day++)
                    {
                        foreach (string serialNumber in serialNumbers)
                        {
                            string withoutCheckDigit = string.Create(
                                CultureInfo.InvariantCulture, $"{leadingPair}{twoDigitYear}{month:00}{day:00}{serialNumber}");
                            int checkDigit = ReferenceImplementation.CheckDigitOf(withoutCheckDigit[2..]);

                            yield return string.Create(CultureInfo.InvariantCulture, $"{withoutCheckDigit}{checkDigit}");
                            yield return string.Create(CultureInfo.InvariantCulture, $"{withoutCheckDigit}{(checkDigit + 1) % 10}");
                        }
                    }
                }
            }
        }
    }

    private static string ArbitraryText(Random random)
    {
        // Mostly digits, so that many texts get past the first checks, and a few characters that must never be let through.
        const string Characters = "012345678901234567890123456789-+ \t\n.,/_ax\u00E5\u0660\uFF11\u2013\u00A0";

        return string.Create(random.Next(0, 16), random, (span, random) =>
        {
            for (int index = 0; index < span.Length; index++)
            {
                span[index] = Characters[random.Next(Characters.Length)];
            }
        });
    }

    private static string AlteredOfficialNumber(Random random)
    {
        IReadOnlyList<string> numbers = random.Next(2) == 0 ? TestNumbers.OfficialPersonnummer : TestNumbers.OfficialSamordningsnummer;
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(numbers[random.Next(numbers.Count)]);
        SwedishIdentityNumberFormat format = (SwedishIdentityNumberFormat)random.Next(4);
        char[] characters = number.ToString(format, TestNumbers.ReferenceDate).ToCharArray();
        int position = random.Next(characters.Length);

        switch (random.Next(5))
        {
            case 0: // Leave it as it is.
                return new string(characters);
            case 1: // Another digit in one place.
                characters[position] = (char)('0' + random.Next(10));
                return new string(characters);
            case 2: // Two digits swapped.
                int other = random.Next(characters.Length);
                (characters[position], characters[other]) = (characters[other], characters[position]);
                return new string(characters);
            case 3: // One character too few.
                return new string(characters).Remove(position, 1);
            default: // One character too many.
                return new string(characters).Insert(position, "-+ 0123456789"[random.Next(13)].ToString());
        }
    }

    /// <summary>
    /// The rules once more, as close to how Skatteverket words them as code gets.
    /// </summary>
    private static class ReferenceImplementation
    {
        /// <summary>Tells which kind of number twelve digits are, or <see langword="null"/> if they are not a valid number.</summary>
        public static Type? KindOf(string twelveDigits)
        {
            string leadingPair = twelveDigits[..2];
            string tenDigits = twelveDigits[2..];

            if (CheckDigitOf(tenDigits[..9]) != tenDigits[9] - '0')
            {
                return null;
            }

            // An organisationsnummer: 16 in front, the third digit at least 2, and a group number that is in use.
            if (leadingPair == "16" && tenDigits[2] >= '2')
            {
                return tenDigits[0] is '0' or '4' ? null : typeof(Organisationsnummer);
            }

            // The number of a person: the century 18, 19 or 20, and never the number 000 before the check digit.
            if (leadingPair is not ("18" or "19" or "20") || tenDigits.Substring(6, 3) == "000")
            {
                return null;
            }

            int month = int.Parse(tenDigits.AsSpan(2, 2), CultureInfo.InvariantCulture);
            int day = int.Parse(tenDigits.AsSpan(4, 2), CultureInfo.InvariantCulture);

            // A samordningsnummer: the day plus 60, where the day and the month can be unknown and written 00.
            if (day is >= 60 and <= 91)
            {
                return month <= 12 ? typeof(Samordningsnummer) : null;
            }

            // A personnummer: a date that exists.
            bool isDate = DateTime.TryParseExact(twelveDigits[..8], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
            return isDate ? typeof(Personnummer) : null;
        }

        /// <summary>
        /// Skatteverket's description of the check digit: the digits are multiplied alternately by 2 and 1, the digits
        /// of the products are added up, and the last digit of the sum is subtracted from 10.
        /// </summary>
        public static int CheckDigitOf(string nineDigits)
        {
            int sum = 0;

            for (int index = 0; index < 9; index++)
            {
                int product = (nineDigits[index] - '0') * (index % 2 == 0 ? 2 : 1);
                sum += (product / 10) + (product % 10);
            }

            return (10 - (sum % 10)) % 10;
        }

        /// <summary>
        /// Finds the year of birth of ten digits by trying one year after another, backwards from the reference year.
        /// </summary>
        public static int YearOfBirth(string tenDigits, bool isWrittenWithPlus, DateOnly referenceDate)
        {
            int twoDigitYear = int.Parse(tenDigits.AsSpan(0, 2), CultureInfo.InvariantCulture);
            int month = int.Parse(tenDigits.AsSpan(2, 2), CultureInfo.InvariantCulture);
            int day = int.Parse(tenDigits.AsSpan(4, 2), CultureInfo.InvariantCulture) % 60;

            for (int year = referenceDate.Year; ; year--)
            {
                if (year % 100 != twoDigitYear)
                {
                    continue;
                }

                bool isOneHundredYearsBefore = referenceDate.Year - year >= 100;
                bool isAfterReferenceDate = year == referenceDate.Year
                    && (month > referenceDate.Month || (month == referenceDate.Month && day > referenceDate.Day));

                if (isWrittenWithPlus ? isOneHundredYearsBefore : !isAfterReferenceDate)
                {
                    return year;
                }
            }
        }
    }
}
