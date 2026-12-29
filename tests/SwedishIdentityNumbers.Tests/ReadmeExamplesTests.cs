using System.Text.Json;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The examples and the claims of README.md, section by section, so that the page cannot promise what the library does
/// not do. When one of the two is changed, so must the other be.
/// </summary>
public class ReadmeExamplesTests
{
    private static readonly DateOnly Today = new(2026, 12, 29);

    [Fact]
    public void Introduction()
    {
        Assert.True(Personnummer.TryParse("19640823-3234", out Personnummer? personnummer));

        DateOnly dateOfBirth = personnummer.DateOfBirth;
        LegalSex legalSex = personnummer.LegalSex;
        string toStore = personnummer.ToString();

        Assert.Equal(new DateOnly(1964, 8, 23), dateOfBirth);
        Assert.Equal(LegalSex.Male, legalSex);
        Assert.Equal("196408233234", toStore);
    }

    [Fact]
    public void The_types()
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse("202100-5448");

        if (number is Organisationsnummer organisationsnummer)
        {
            int groupNumber = organisationsnummer.GroupNumber;

            Assert.Equal(2, groupNumber);
        }
        else if (number is IndividualIdentityNumber individual)
        {
            DateOnly? dateOfBirth = individual.DateOfBirth;

            Assert.Fail($"The number is not that of a person, born on {dateOfBirth}.");
        }
        else
        {
            Assert.Fail("A number is always one of the three kinds.");
        }

        // A sole trader is identified by a personnummer, which the type for a number of any kind accepts.
        Assert.IsType<Personnummer>(SwedishIdentityNumber.Parse("19640823-3234"));
        Assert.IsType<Samordningsnummer>(IndividualIdentityNumber.Parse("19701063-2391"));
    }

    [Fact]
    public void Four_ways_to_read_a_text()
    {
        const string notValid = "19640823-3235";

        Assert.False(Personnummer.IsValid(notValid));
        Assert.False(Personnummer.TryParse(notValid, out Personnummer? number));
        Assert.Null(number);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, Personnummer.Analyze(notValid).Error);

        FormatException exception = Assert.Throws<FormatException>(() => Personnummer.Parse(notValid));
        Assert.Equal("The value is not a valid personnummer. The check digit is not correct.", exception.Message);

        // Each of them takes a string or a span, with or without the date as of which a ten-digit number is read.
        Assert.True(Personnummer.IsValid("640823-3234".AsSpan(), Today));
        Assert.True(Personnummer.TryParse("640823-3234".AsSpan(), Today, out _));
        Assert.Equal(1964, Personnummer.Parse("640823-3234".AsSpan(), Today).DateOfBirth.Year);
        Assert.True(Personnummer.Analyze("640823-3234".AsSpan(), Today).IsValid);
    }

    [Fact]
    public void What_a_number_tells()
    {
        Personnummer personnummer = Personnummer.Parse("19640823-3234");
        DateOnly dateOfBirth = personnummer.DateOfBirth;
        LegalSex legalSex = personnummer.LegalSex;
        int birthNumber = personnummer.BirthNumber;
        int checkDigit = personnummer.CheckDigit;

        Samordningsnummer samordningsnummer = Samordningsnummer.Parse("19701063-2391");
        DateOnly? born = samordningsnummer.DateOfBirth;
        int individualNumber = samordningsnummer.IndividualNumber;

        Organisationsnummer organisationsnummer = Organisationsnummer.Parse("202100-5448");
        int groupNumber = organisationsnummer.GroupNumber;

        Assert.Equal(new DateOnly(1964, 8, 23), dateOfBirth);
        Assert.Equal(LegalSex.Male, legalSex);
        Assert.Equal(323, birthNumber);
        Assert.Equal(4, checkDigit);
        Assert.Equal(new DateOnly(1970, 10, 3), born);
        Assert.Equal(239, individualNumber);
        Assert.Equal(2, groupNumber);

        // The date of birth is null when the number does not hold a complete date.
        Assert.Null(Samordningsnummer.Parse("191500722390").DateOfBirth);
    }

    [Fact]
    public void Why_a_text_is_not_valid()
    {
        SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze("640823-3235");

        bool isValid = analysis.IsValid;
        SwedishIdentityNumberError error = analysis.Error;
        int? expected = analysis.ExpectedCheckDigit;

        Assert.False(isValid);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, error);
        Assert.Equal(4, expected);

        // When the text is valid, the number is there, of the type that was asked.
        Personnummer? number = Personnummer.Analyze("19640823-3234").Number;
        Assert.Equal(Personnummer.Parse("196408233234"), number);
    }

    [Theory]
    [InlineData(null, SwedishIdentityNumberError.Empty)]
    [InlineData("  ", SwedishIdentityNumberError.Empty)]
    [InlineData("1964-08-23", SwedishIdentityNumberError.InvalidFormat)]
    [InlineData("21640823-3234", SwedishIdentityNumberError.InvalidCentury)]
    [InlineData("16640823-3234", SwedishIdentityNumberError.InvalidCentury)]
    [InlineData("19640230-3234", SwedishIdentityNumberError.InvalidDate)]
    [InlineData("19640823-0008", SwedishIdentityNumberError.InvalidBirthNumber)]
    [InlineData("19701063-0007", SwedishIdentityNumberError.InvalidIndividualNumber)]
    [InlineData("402100-5444", SwedishIdentityNumberError.InvalidGroupNumber)]
    [InlineData("19640823-3235", SwedishIdentityNumberError.InvalidCheckDigit)]
    public void Why_a_text_is_not_valid_every_reason(string? text, SwedishIdentityNumberError expected)
    {
        Assert.Equal(expected, SwedishIdentityNumber.Analyze(text).Error);
    }

    [Fact]
    public void Why_a_text_is_not_valid_in_your_own_words()
    {
        Assert.Equal("Ange ett personnummer.", Describe(Personnummer.Analyze(string.Empty).Error));
        Assert.Equal("Det här är inte ett personnummer.", Describe(Personnummer.Analyze("202100-5448").Error));
        Assert.Equal("Personnumret är inte giltigt. Kontrollera siffrorna.", Describe(Personnummer.Analyze("19640823-3235").Error));

        static string Describe(SwedishIdentityNumberError error) => error switch
        {
            SwedishIdentityNumberError.Empty => "Ange ett personnummer.",
            SwedishIdentityNumberError.InvalidFormat => "Skriv personnumret med tolv siffror, till exempel 19640823-3234.",
            SwedishIdentityNumberError.UnexpectedKind => "Det här är inte ett personnummer.",
            _ => "Personnumret är inte giltigt. Kontrollera siffrorna.",
        };
    }

    [Theory]
    [InlineData("196408233234", "162021005448")]
    [InlineData("19640823-3234", "16202100-5448")]
    [InlineData("6408233234", "2021005448")]
    [InlineData("640823-3234", "202100-5448")]
    [InlineData("  19640823-3234\t", "\n202100-5448 ")] // White space before and after is ignored.
    public void Accepted_formats(string personnummer, string organisationsnummer)
    {
        Assert.Equal(Personnummer.Parse("196408233234"), Personnummer.Parse(personnummer, Today));
        Assert.Equal(Organisationsnummer.Parse("2021005448"), Organisationsnummer.Parse(organisationsnummer));
    }

    [Theory]
    [InlineData("19640823 3234")] // A space inside the number.
    [InlineData("1964 0823 3234")]
    [InlineData("19640823/3234")] // Another separator.
    [InlineData("19640823\u20133234")] // An en dash is not a hyphen.
    [InlineData("1964-08-23-3234")]
    [InlineData("19640823-3234A")] // A letter.
    [InlineData("\uFF11\uFF19\uFF16\uFF14\uFF10\uFF18\uFF12\uFF13\uFF13\uFF12\uFF13\uFF14")] // The digits of another script.
    [InlineData("19640823+3234")] // The plus sign goes with ten digits only...
    [InlineData("202100+5448")] // ...and never with an organisationsnummer.
    public void Accepted_formats_and_nothing_else(string text)
    {
        Assert.Equal(SwedishIdentityNumberError.InvalidFormat, SwedishIdentityNumber.Analyze(text, Today).Error);
    }

    [Fact]
    public void The_century_of_a_ten_digit_number()
    {
        DateOnly today = new(2026, 12, 29);

        int year = Personnummer.Parse("121212-1212", today).DateOfBirth.Year;
        Assert.Equal(2012, year);

        year = Personnummer.Parse("121212+1212", today).DateOfBirth.Year;
        Assert.Equal(1912, year);

        // On 11 December 2012 nobody born the day after had been given a number yet.
        year = Personnummer.Parse("121212-1212", new DateOnly(2012, 12, 11)).DateOfBirth.Year;
        Assert.Equal(1912, year);

        // Without the separator, nothing says that someone has turned 100.
        Personnummer centenarian = Personnummer.Parse("121212+1212", today);
        string withoutSeparator = centenarian.ToString(SwedishIdentityNumberFormat.TenDigits);
        Assert.Equal(2012, Personnummer.Parse(withoutSeparator, today).DateOfBirth.Year);

        // With it, and with twelve digits, the number comes back as it was.
        Assert.Equal(centenarian, Personnummer.Parse(centenarian.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, today), today));
        Assert.Equal(centenarian, Personnummer.Parse(centenarian.ToString()));

        // Twelve digits are taken at their word: this official test number is valid long before its date of birth.
        Assert.True(Personnummer.IsValid("202712312384", new DateOnly(2000, 1, 1)));
    }

    [Fact]
    public void Writing_a_number()
    {
        Personnummer personnummer = Personnummer.Parse("19640823-3234");

        string text = personnummer.ToString();
        Assert.Equal("196408233234", text);

        text = personnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator);
        Assert.Equal(DateTime.Now.Year < 2064 ? "640823-3234" : "640823+3234", text);

        text = $"{personnummer:12-}";
        Assert.Equal("19640823-3234", text);

        // A plus sign instead of the hyphen from the year the person turns 100.
        const SwedishIdentityNumberFormat format = SwedishIdentityNumberFormat.TenDigitsWithSeparator;
        Assert.Equal("640823-3234", personnummer.ToString(format, new DateOnly(2063, 12, 31)));
        Assert.Equal("640823+3234", personnummer.ToString(format, new DateOnly(2064, 1, 1)));

        // TryFormat writes to a span.
        Span<char> destination = stackalloc char[13];
        Assert.True(personnummer.TryFormat(destination, out int charsWritten, SwedishIdentityNumberFormat.TwelveDigitsWithSeparator));
        Assert.Equal("19640823-3234", destination[..charsWritten].ToString());
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits, "12", "196408233234", "162021005448")]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator, "12-", "19640823-3234", "16202100-5448")]
    [InlineData(SwedishIdentityNumberFormat.TenDigits, "10", "6408233234", "2021005448")]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator, "10-", "640823-3234", "202100-5448")]
    public void Writing_a_number_in_every_format(
        SwedishIdentityNumberFormat format, string formatString, string personnummer, string organisationsnummer)
    {
        IFormattable thePersonnummer = Personnummer.Parse("196408233234");
        IFormattable theOrganisationsnummer = Organisationsnummer.Parse("2021005448");

        Assert.Equal(personnummer, Personnummer.Parse("196408233234").ToString(format, Today));
        Assert.Equal(organisationsnummer, Organisationsnummer.Parse("2021005448").ToString(format));

        // The format strings go by today's date, and the person in the example turns 100 in 2064.
        if (DateTime.Now.Year < 2064)
        {
            Assert.Equal(personnummer, thePersonnummer.ToString(formatString, formatProvider: null));
        }

        Assert.Equal(organisationsnummer, theOrganisationsnummer.ToString(formatString, formatProvider: null));

        // "G", or no format string, gives the same as ToString().
        Assert.Equal("196408233234", thePersonnummer.ToString("G", formatProvider: null));
        Assert.Equal("2021005448", theOrganisationsnummer.ToString(format: null, formatProvider: null));
    }

    [Fact]
    public void Check_digits()
    {
        int checkDigit = Luhn.ComputeCheckDigit("640823323");
        bool isCorrect = Luhn.IsValid("6408233234");

        Personnummer personnummer = Personnummer.Create(new DateOnly(1964, 8, 23), birthNumber: 323);

        Assert.Equal(4, checkDigit);
        Assert.True(isCorrect);
        Assert.Equal(Personnummer.Parse("19640823-3234"), personnummer);
        Assert.Equal(
            Samordningsnummer.Parse("19701063-2391"),
            Samordningsnummer.Create(new DateOnly(1970, 10, 3), individualNumber: 239));
    }

    [Fact]
    public void Json()
    {
        string json = JsonSerializer.Serialize(
            new Employment(Personnummer.Parse("19640823-3234"), Organisationsnummer.Parse("202100-5448")));

        Assert.Equal("""{"Employee":"196408233234","Employer":"2021005448"}""", json);

        Employment? employment = JsonSerializer.Deserialize<Employment>(json);

        Assert.NotNull(employment);
        Assert.IsType<Personnummer>(employment.Employee);
    }

    [Fact]
    public void Collections()
    {
        // Two numbers are equal when they are the same number, however they were written.
        Assert.Equal(Personnummer.Parse("19640823-3234"), SwedishIdentityNumber.Parse("6408233234", Today));
        Assert.True(Personnummer.Parse("19640823-3234") == Personnummer.Parse("196408233234"));

        HashSet<SwedishIdentityNumber> numbers = [Personnummer.Parse("19640823-3234"), Organisationsnummer.Parse("202100-5448")];
        Assert.Contains(SwedishIdentityNumber.Parse("162021005448"), numbers);

        // They sort by their twelve-digit form: organisationsnummer first, then persons by date of birth.
        SwedishIdentityNumber[] sorted =
        [
            Samordningsnummer.Parse("19701063-2391"),
            Personnummer.Parse("19640823-3234"),
            Organisationsnummer.Parse("202100-5448"),
        ];
        Array.Sort(sorted);

        Assert.Equal(["2021005448", "196408233234", "197010632391"], sorted.Select(number => number.ToString()));
    }

    [Fact]
    public void What_valid_means()
    {
        // Personnummer: a date that exists, from 1800 to 2099, and a birth number from 001 to 999.
        Assert.True(Personnummer.IsValid("180001010016"));
        Assert.True(Personnummer.IsValid("209912319994"));
        Assert.False(Personnummer.IsValid("196402303234"));

        // Samordningsnummer: 60 added to the day. An unknown month or day is 00, and a day the month does not have is
        // valid too; such numbers have no date of birth. These are official test numbers.
        Assert.Equal(new DateOnly(1970, 10, 3), Samordningsnummer.Parse("197010632391").DateOfBirth);
        Assert.Null(Samordningsnummer.Parse("191500722390").DateOfBirth);
        Assert.Null(Samordningsnummer.Parse("191711602399").DateOfBirth);
        Assert.Null(Samordningsnummer.Parse("193002902397").DateOfBirth);

        // Organisationsnummer: the third digit is 2 or higher, and the first is not 0 or 4.
        Assert.True(Organisationsnummer.IsValid("202100-5448"));
        Assert.False(Organisationsnummer.IsValid("402100-5444"));
        Assert.False(Organisationsnummer.IsValid("640823-3234"));
    }

    [Fact]
    public void Tested_against_the_source()
    {
        Assert.Equal(47_754, TestNumbers.OfficialPersonnummer.Count + TestNumbers.OfficialSamordningsnummer.Count);
    }
}

internal sealed record Employment(IndividualIdentityNumber Employee, Organisationsnummer Employer);
