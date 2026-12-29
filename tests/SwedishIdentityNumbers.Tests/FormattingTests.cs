using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

public class FormattingTests
{
    private static readonly Personnummer ThePersonnummer = Personnummer.Parse(TestNumbers.Personnummer);
    private static readonly Samordningsnummer TheSamordningsnummer = Samordningsnummer.Parse(TestNumbers.Samordningsnummer);
    private static readonly Organisationsnummer TheOrganisationsnummer = Organisationsnummer.Parse(TestNumbers.Organisationsnummer);

    [Fact]
    public void The_default_text_is_the_form_to_store_twelve_digits_for_a_person_and_ten_for_an_organisation()
    {
        Assert.Equal("196408233234", ThePersonnummer.ToString());
        Assert.Equal("197010632391", TheSamordningsnummer.ToString());
        Assert.Equal("2021005448", TheOrganisationsnummer.ToString());
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits, "196408233234")]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator, "19640823-3234")]
    [InlineData(SwedishIdentityNumberFormat.TenDigits, "6408233234")]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator, "640823-3234")]
    public void A_personnummer_is_written_in_each_format(SwedishIdentityNumberFormat format, string expected)
    {
        Assert.Equal(expected, ThePersonnummer.ToString(format, TestNumbers.ReferenceDate));
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits, "197010632391")]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator, "19701063-2391")]
    [InlineData(SwedishIdentityNumberFormat.TenDigits, "7010632391")]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator, "701063-2391")]
    public void A_samordningsnummer_is_written_in_each_format(SwedishIdentityNumberFormat format, string expected)
    {
        Assert.Equal(expected, TheSamordningsnummer.ToString(format, TestNumbers.ReferenceDate));
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits, "162021005448")]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator, "16202100-5448")]
    [InlineData(SwedishIdentityNumberFormat.TenDigits, "2021005448")]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator, "202100-5448")]
    public void An_organisationsnummer_is_written_in_each_format(SwedishIdentityNumberFormat format, string expected)
    {
        Assert.Equal(expected, TheOrganisationsnummer.ToString(format));
    }

    /// <summary>
    /// The Population Registration Act: the hyphen "is replaced by a plus sign the year a person turns 100".
    /// </summary>
    [Theory]
    [InlineData("1964-08-23", "640823-3234")] // The day of birth.
    [InlineData("2063-12-31", "640823-3234")] // The last day as a 99-year-old's year.
    [InlineData("2064-01-01", "640823+3234")] // The year of the hundredth birthday has begun.
    [InlineData("2064-08-23", "640823+3234")]
    [InlineData("2164-08-23", "640823+3234")]
    public void The_hyphen_becomes_a_plus_sign_the_year_a_person_turns_one_hundred(string referenceDate, string expected)
    {
        Assert.Equal(
            expected,
            ThePersonnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, TestNumbers.Date(referenceDate)));
    }

    [Fact]
    public void The_same_goes_for_a_samordningsnummer()
    {
        Assert.Equal("701063-2391", TheSamordningsnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, new DateOnly(2069, 12, 31)));
        Assert.Equal("701063+2391", TheSamordningsnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, new DateOnly(2070, 1, 1)));
    }

    [Fact]
    public void An_organisationsnummer_never_gets_a_plus_sign()
    {
        Assert.Equal("202100-5448", TheOrganisationsnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, DateOnly.MaxValue));
    }

    [Fact]
    public void Without_a_reference_date_the_separator_is_chosen_as_of_today()
    {
        // These hold whenever the tests are run, for as long as anyone is likely to run them.
        Personnummer bornIn2012 = Personnummer.Parse("201212121212");
        Personnummer bornIn1890 = Personnummer.Parse("189001019802");

        Assert.Equal("121212-1212", bornIn2012.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator));
        Assert.Equal("900101+9802", bornIn1890.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator));
    }

    [Theory]
    [InlineData("{0}", "196408233234")]
    [InlineData("{0:G}", "196408233234")]
    [InlineData("{0:g}", "196408233234")]
    [InlineData("{0:12}", "196408233234")]
    [InlineData("{0:12-}", "19640823-3234")]
    [InlineData("{0:10}", "6408233234")]
    [InlineData("{0:10-}", "640823-3234")]
    public void A_format_string_chooses_the_format(string compositeFormat, string expected)
    {
        Assert.Equal(expected, string.Format(CultureInfo.InvariantCulture, compositeFormat, ThePersonnummer));
    }

    [Fact]
    public void A_format_string_works_in_an_interpolated_string()
    {
        Assert.Equal("Skatteverket has 202100-5448.", $"Skatteverket has {TheOrganisationsnummer:10-}.");
        Assert.Equal("Skatteverket has 162021005448.", $"Skatteverket has {TheOrganisationsnummer:12}.");
        Assert.Equal("Skatteverket has 2021005448.", $"Skatteverket has {TheOrganisationsnummer}.");
    }

    [Theory]
    [InlineData("X")]
    [InlineData("11")]
    [InlineData("10+")]
    [InlineData("yyyyMMdd")]
    public void An_unknown_format_string_throws(string format)
    {
        Assert.Throws<FormatException>(() => ((IFormattable)ThePersonnummer).ToString(format, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void A_format_that_is_not_defined_throws()
    {
        const SwedishIdentityNumberFormat undefined = (SwedishIdentityNumberFormat)4;

        Assert.Equal("format", Assert.Throws<ArgumentOutOfRangeException>(() => ThePersonnummer.ToString(undefined)).ParamName);
        Assert.Equal("format", Assert.Throws<ArgumentOutOfRangeException>(() => ThePersonnummer.TryFormat(new char[13], out _, undefined)).ParamName);
    }

    [Theory]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigits, 12)]
    [InlineData(SwedishIdentityNumberFormat.TwelveDigitsWithSeparator, 13)]
    [InlineData(SwedishIdentityNumberFormat.TenDigits, 10)]
    [InlineData(SwedishIdentityNumberFormat.TenDigitsWithSeparator, 11)]
    public void TryFormat_writes_to_a_span_that_is_long_enough_and_to_no_other(SwedishIdentityNumberFormat format, int length)
    {
        Span<char> exactlyLongEnough = stackalloc char[length];
        Span<char> tooShort = stackalloc char[length - 1];

        Assert.True(ThePersonnummer.TryFormat(exactlyLongEnough, out int charsWritten, format, TestNumbers.ReferenceDate));
        Assert.Equal(length, charsWritten);
        Assert.Equal(ThePersonnummer.ToString(format, TestNumbers.ReferenceDate), exactlyLongEnough.ToString());

        Assert.False(ThePersonnummer.TryFormat(tooShort, out charsWritten, format, TestNumbers.ReferenceDate));
        Assert.Equal(0, charsWritten);
    }

    [Fact]
    public void TryFormat_without_a_reference_date_writes_the_same_as_ToString()
    {
        Span<char> destination = stackalloc char[20];

        Assert.True(ThePersonnummer.TryFormat(destination, out int charsWritten, SwedishIdentityNumberFormat.TenDigitsWithSeparator));
        Assert.Equal(ThePersonnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator), destination[..charsWritten].ToString());
    }

    [Fact]
    public void A_number_written_into_a_longer_text_makes_no_string_of_its_own()
    {
        // This is what ISpanFormattable is for: the interpolated string below is written straight into the buffer.
        Span<char> buffer = stackalloc char[32];

        Assert.True(buffer.TryWrite(CultureInfo.InvariantCulture, $"id={ThePersonnummer:12-};", out int charsWritten));
        Assert.Equal("id=19640823-3234;", buffer[..charsWritten].ToString());
    }

    [Fact]
    public void Leading_zeros_are_kept()
    {
        // 000229-2381 is an official test number: born on 29 February 2000.
        Personnummer number = Personnummer.Parse("200002292381");

        Assert.Equal("0002292381", number.ToString(SwedishIdentityNumberFormat.TenDigits));
        Assert.Equal("000229-2381", number.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, TestNumbers.ReferenceDate));
    }
}
