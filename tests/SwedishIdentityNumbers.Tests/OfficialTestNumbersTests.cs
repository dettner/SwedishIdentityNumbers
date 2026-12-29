using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// Skatteverket's published test numbers are the ground truth: every one of them must be accepted and understood.
/// </summary>
public class OfficialTestNumbersTests
{
    /// <summary>
    /// A date that every official test number can be written with ten digits and read back as of: it is after the
    /// latest date of birth among them, and less than two hundred years after the earliest.
    /// </summary>
    private static readonly DateOnly DateAfterEveryDateOfBirth = new(2027, 12, 31);

    [Fact]
    public void The_test_data_is_complete()
    {
        Assert.Equal(43_666, TestNumbers.OfficialPersonnummer.Count);
        Assert.Equal(4_088, TestNumbers.OfficialSamordningsnummer.Count);
    }

    [Fact]
    public void Every_official_test_personnummer_is_a_personnummer_and_nothing_else()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer)
        {
            Assert.True(SwedishIdentityNumber.Parse(text) is Personnummer, text);
            Assert.True(Personnummer.IsValid(text), text);
            Assert.True(IndividualIdentityNumber.IsValid(text), text);
            Assert.False(Samordningsnummer.IsValid(text), text);
            Assert.False(Organisationsnummer.IsValid(text), text);
        }
    }

    [Fact]
    public void Every_official_test_samordningsnummer_is_a_samordningsnummer_and_nothing_else()
    {
        foreach (string text in TestNumbers.OfficialSamordningsnummer)
        {
            Assert.True(SwedishIdentityNumber.Parse(text) is Samordningsnummer, text);
            Assert.True(Samordningsnummer.IsValid(text), text);
            Assert.True(IndividualIdentityNumber.IsValid(text), text);
            Assert.False(Personnummer.IsValid(text), text);
            Assert.False(Organisationsnummer.IsValid(text), text);
        }
    }

    [Fact]
    public void The_properties_of_every_official_test_personnummer_agree_with_its_digits()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer)
        {
            Personnummer number = Personnummer.Parse(text);

            Assert.Equal(DateOnly.ParseExact(text[..8], "yyyyMMdd", CultureInfo.InvariantCulture), number.DateOfBirth);
            Assert.Equal(int.Parse(text[8..11], CultureInfo.InvariantCulture), number.BirthNumber);
            Assert.Equal(LegalSexOf(text), number.LegalSex);
            Assert.Equal(text[11] - '0', number.CheckDigit);
        }
    }

    [Fact]
    public void The_properties_of_every_official_test_samordningsnummer_agree_with_its_digits()
    {
        int numbersWithoutCompleteDate = 0;

        foreach (string text in TestNumbers.OfficialSamordningsnummer)
        {
            Samordningsnummer number = Samordningsnummer.Parse(text);

            int day = int.Parse(text[6..8], CultureInfo.InvariantCulture) - 60;
            string dateDigits = string.Create(CultureInfo.InvariantCulture, $"{text[..6]}{day:00}");
            DateOnly? expectedDateOfBirth =
                DateOnly.TryParseExact(dateDigits, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date)
                    ? date
                    : null;

            Assert.Equal(expectedDateOfBirth, number.DateOfBirth);
            Assert.Equal(int.Parse(text[8..11], CultureInfo.InvariantCulture), number.IndividualNumber);
            Assert.Equal(LegalSexOf(text), number.LegalSex);
            Assert.Equal(text[11] - '0', number.CheckDigit);

            if (number.DateOfBirth is null)
            {
                numbersWithoutCompleteDate++;
            }
        }

        // 130 have the month 00, 38 more the day 60, and 24 hold a day that the month does not have.
        Assert.Equal(192, numbersWithoutCompleteDate);
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits)]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator)]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator)]
    public void Every_official_test_number_can_be_written_and_read_back_in_a_format_that_tells_the_century(SwedishIdentityNumberFormat format)
    {
        foreach (string text in TestNumbers.OfficialPersonnummer.Concat(TestNumbers.OfficialSamordningsnummer))
        {
            SwedishIdentityNumber number = SwedishIdentityNumber.Parse(text);

            string formatted = number.ToString(format, DateAfterEveryDateOfBirth);

            Assert.True(number == SwedishIdentityNumber.Parse(formatted, DateAfterEveryDateOfBirth), $"{text} written as {formatted}");
        }
    }

    [Fact]
    public void Ten_digits_without_a_separator_are_read_back_as_someone_under_a_hundred()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer.Concat(TestNumbers.OfficialSamordningsnummer))
        {
            SwedishIdentityNumber number = SwedishIdentityNumber.Parse(text);
            int yearOfBirth = int.Parse(text[..4], CultureInfo.InvariantCulture);
            bool turnsOneHundredOrMore = DateAfterEveryDateOfBirth.Year - yearOfBirth >= 100;

            string formatted = number.ToString(SwedishIdentityNumberFormat.TenDigits);
            SwedishIdentityNumber readBack = SwedishIdentityNumber.Parse(formatted, DateAfterEveryDateOfBirth);

            // Without a plus sign there is nothing that tells a centenarian from someone a hundred years younger.
            string expected = turnsOneHundredOrMore
                ? string.Create(CultureInfo.InvariantCulture, $"{yearOfBirth + 100}{text[4..]}")
                : text;
            Assert.Equal(expected, readBack.ToString());
        }
    }

    [Fact]
    public void The_default_text_of_every_official_test_number_is_its_twelve_digits()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer.Concat(TestNumbers.OfficialSamordningsnummer))
        {
            Assert.Equal(text, SwedishIdentityNumber.Parse(text).ToString());
        }
    }

    [Fact]
    public void Every_official_test_personnummer_can_be_created_from_its_parts()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer)
        {
            Personnummer number = Personnummer.Parse(text);

            Assert.Equal(number, Personnummer.Create(number.DateOfBirth, number.BirthNumber));
        }
    }

    [Fact]
    public void Every_official_test_samordningsnummer_with_a_complete_date_can_be_created_from_its_parts()
    {
        foreach (string text in TestNumbers.OfficialSamordningsnummer)
        {
            Samordningsnummer number = Samordningsnummer.Parse(text);

            if (number.DateOfBirth is { } dateOfBirth)
            {
                Assert.Equal(number, Samordningsnummer.Create(dateOfBirth, number.IndividualNumber));
            }
        }
    }

    [Fact]
    public void Any_other_check_digit_makes_an_official_test_number_invalid()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer.Concat(TestNumbers.OfficialSamordningsnummer))
        {
            int checkDigit = text[11] - '0';

            for (int otherDigit = 0; otherDigit <= 9; otherDigit++)
            {
                if (otherDigit == checkDigit)
                {
                    continue;
                }

                SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(
                    string.Create(CultureInfo.InvariantCulture, $"{text[..11]}{otherDigit}"));

                Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, analysis.Error);
                Assert.Equal(checkDigit, analysis.ExpectedCheckDigit);
            }
        }
    }

    private static LegalSex LegalSexOf(string twelveDigits) =>
        (twelveDigits[10] - '0') % 2 == 1 ? LegalSex.Male : LegalSex.Female;
}
