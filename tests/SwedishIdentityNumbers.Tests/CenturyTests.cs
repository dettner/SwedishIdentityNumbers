using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// A ten-digit personnummer or samordningsnummer does not tell the century. It is worked out from the separator and a
/// reference date.
/// </summary>
public class CenturyTests
{
    [Theory]

    // With a hyphen or no separator: the latest date of birth that is not after the reference date.
    // Someone who writes 261201-2381 in December 2026 means a child born that month...
    [InlineData("261201-2381", "2026-12-29", 2026)]
    [InlineData("2612012381", "2026-12-29", 2026)]
    [InlineData("261201-2381", "2026-12-01", 2026)] // ...even on the very day of birth...
    [InlineData("261201-2381", "2026-11-30", 1926)] // ...but the day before, that child has no number yet.
    [InlineData("640823-3234", "2026-12-29", 1964)]
    [InlineData("640823-3234", "2064-08-22", 1964)]
    [InlineData("640823-3234", "2064-08-23", 2064)]
    [InlineData("121212-1212", "2026-12-29", 2012)]
    [InlineData("000229-2381", "2026-12-29", 2000)]

    // With a plus sign: the person turns 100 in the reference year, or is older.
    [InlineData("261201+2381", "2026-12-29", 1926)]
    [InlineData("261201+2381", "2026-01-01", 1926)] // From the first day of the year, long before the birthday.
    [InlineData("261201+2381", "2025-12-31", 1826)]
    [InlineData("640823+3234", "2026-12-29", 1864)]
    [InlineData("640823+3234", "2064-01-01", 1964)]
    [InlineData("640823+3234", "2063-12-31", 1864)]
    [InlineData("121212+1212", "2026-12-29", 1912)]
    public void The_century_of_a_personnummer_follows_from_the_separator_and_the_reference_date(
        string text, string referenceDate, int expectedYear)
    {
        Personnummer number = Personnummer.Parse(text, TestNumbers.Date(referenceDate));

        Assert.Equal(expectedYear, number.DateOfBirth.Year);
        Assert.Equal(expectedYear, YearOf(number));
    }

    [Theory]

    // 250172-2397 is an official test number both as born on 12 January 1925 and as born on 12 January 2025.
    [InlineData("250172-2397", "2026-12-29", 2025)]
    [InlineData("2501722397", "2026-12-29", 2025)]
    [InlineData("250172-2397", "2025-01-12", 2025)] // The day is 72, and 12 January is what counts.
    [InlineData("250172-2397", "2025-01-11", 1925)]
    [InlineData("250172+2397", "2026-12-29", 1925)]
    [InlineData("250172+2397", "2025-01-01", 1925)]
    [InlineData("250172+2397", "2024-12-31", 1825)]

    // Skatteverket's example.
    [InlineData("701063-2391", "2026-12-29", 1970)]
    [InlineData("701063-2391", "2070-10-02", 1970)]
    [InlineData("701063-2391", "2070-10-03", 2070)]

    // An unknown month or day is written 00, and never puts the date of birth after the reference date.
    [InlineData("150072-2390", "2015-01-01", 2015)]
    [InlineData("150072+2390", "2026-12-29", 1915)]
    [InlineData("171160-2399", "2017-11-01", 2017)]
    [InlineData("171160-2399", "2017-10-31", 1917)]
    public void The_century_of_a_samordningsnummer_follows_from_the_separator_and_the_reference_date(
        string text, string referenceDate, int expectedYear)
    {
        Samordningsnummer number = Samordningsnummer.Parse(text, TestNumbers.Date(referenceDate));

        Assert.Equal(expectedYear, YearOf(number));
    }

    [Theory]
    [InlineData("000229+2381", "2026-12-29")] // With the plus sign the year is 1900, which had no 29 February.
    [InlineData("000229-2381", "2000-02-28")] // The day before the day of birth the year is 1900 too.
    public void The_date_must_exist_in_the_century_that_was_worked_out(string text, string referenceDate)
    {
        SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze(text, TestNumbers.Date(referenceDate));

        Assert.Equal(SwedishIdentityNumberError.InvalidDate, analysis.Error);
    }

    [Theory]
    [InlineData("640823-3234", "1850-06-01")] // The latest 23 August of a year 64 before this date was in 1764.
    [InlineData("640823+3234", "1950-06-01")]
    [InlineData("640823-3234", "0001-01-01")]
    [InlineData("640823-3234", "2164-08-23")] // And as of this date the year is 2164.
    [InlineData("640823+3234", "2270-01-01")]
    public void A_century_that_is_worked_out_to_be_other_than_18_19_or_20_is_not_valid(string text, string referenceDate)
    {
        SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze(text, TestNumbers.Date(referenceDate));

        Assert.Equal(SwedishIdentityNumberError.InvalidCentury, analysis.Error);
    }

    [Theory]
    [InlineData("202712312384")]
    [InlineData("20271231-2384")]
    public void Twelve_digits_mean_what_they_say_whatever_the_reference_date(string text)
    {
        // The reference date is only for working out a century that is missing. A twelve-digit number is not checked
        // against it, not even when the date of birth is later: reading such a number must not depend on the clock.
        Personnummer number = Personnummer.Parse(text, new DateOnly(1950, 1, 1));

        Assert.Equal(new DateOnly(2027, 12, 31), number.DateOfBirth);
    }

    [Fact]
    public void Without_a_reference_date_a_ten_digit_number_is_read_as_of_today()
    {
        DateOnly today;
        Personnummer bornToday;
        Personnummer bornOnTomorrowsDate;

        // Should midnight pass while the test runs, it runs again.
        do
        {
            today = DateOnly.FromDateTime(DateTime.Now);
            DateOnly tomorrow = today.AddDays(1);

            bornToday = Personnummer.Parse(TenDigitsWithHyphen(Personnummer.Create(today, 238)));
            bornOnTomorrowsDate = Personnummer.Parse(TenDigitsWithHyphen(Personnummer.Create(tomorrow, 238)));
        }
        while (today != DateOnly.FromDateTime(DateTime.Now));

        Assert.Equal(today, bornToday.DateOfBirth);
        Assert.Equal(today.AddDays(1).AddYears(-100), bornOnTomorrowsDate.DateOfBirth);

        static string TenDigitsWithHyphen(Personnummer number)
        {
            string tenDigits = number.ToString(SwedishIdentityNumberFormat.TenDigits);
            return $"{tenDigits[..6]}-{tenDigits[6..]}";
        }
    }

    [Fact]
    public void The_reference_date_makes_no_difference_to_an_organisationsnummer()
    {
        Organisationsnummer expected = Organisationsnummer.Parse("202100-5448");

        Assert.Equal(expected, Organisationsnummer.Parse("202100-5448", new DateOnly(1900, 1, 1)));
        Assert.Equal(expected, Organisationsnummer.Parse("202100-5448", new DateOnly(2100, 1, 1)));
        Assert.Equal(expected, SwedishIdentityNumber.Parse("202100-5448", DateOnly.MinValue));
        Assert.True(Organisationsnummer.IsValid("202100-5448", DateOnly.MaxValue));
    }

    private static int YearOf(IndividualIdentityNumber number) =>
        int.Parse(number.ToString().AsSpan(0, 4), CultureInfo.InvariantCulture);
}
