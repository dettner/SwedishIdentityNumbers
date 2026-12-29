namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// Which texts are read as numbers at all. The library is strict: exactly the documented formats, and nothing else.
/// </summary>
public class AcceptedFormatsTests
{
    [Theory]
    [InlineData("196408233234", "196408233234")]
    [InlineData("19640823-3234", "196408233234")]
    [InlineData("6408233234", "196408233234")]
    [InlineData("640823-3234", "196408233234")]
    [InlineData("640823+3234", "186408233234")]
    public void A_personnummer_is_accepted_in_each_of_its_formats(string text, string expected)
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(text, TestNumbers.ReferenceDate);

        Assert.IsType<Personnummer>(number);
        Assert.Equal(expected, number.ToString());
    }

    [Theory]
    [InlineData("197010632391", "197010632391")]
    [InlineData("19701063-2391", "197010632391")]
    [InlineData("7010632391", "197010632391")]
    [InlineData("701063-2391", "197010632391")]
    [InlineData("701063+2391", "187010632391")]
    public void A_samordningsnummer_is_accepted_in_each_of_its_formats(string text, string expected)
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(text, TestNumbers.ReferenceDate);

        Assert.IsType<Samordningsnummer>(number);
        Assert.Equal(expected, number.ToString());
    }

    [Theory]
    [InlineData("2021005448")]
    [InlineData("202100-5448")]
    [InlineData("162021005448")]
    [InlineData("16202100-5448")]
    public void An_organisationsnummer_is_accepted_in_each_of_its_formats(string text)
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(text);

        Assert.IsType<Organisationsnummer>(number);
        Assert.Equal("2021005448", number.ToString());
    }

    [Theory]
    [InlineData(" 640823-3234")]
    [InlineData("640823-3234 ")]
    [InlineData("\t19640823-3234\r\n")]
    [InlineData("\u00A0196408233234\u2003")] // A no-break space and an em space.
    public void White_space_around_a_number_is_ignored(string text)
    {
        Assert.Equal("196408233234", Personnummer.Parse(text, TestNumbers.ReferenceDate).ToString());
    }

    [Theory]
    [InlineData("640823 3234")] // A space where the separator goes.
    [InlineData("640823--3234")]
    [InlineData("64-08-23-3234")]
    [InlineData("6408-233234")] // The separator in the wrong place.
    [InlineData("640823-323")] // Nine digits.
    [InlineData("640823-32345")] // Eleven digits.
    [InlineData("64082332")]
    [InlineData("1964082332345")] // Thirteen digits.
    [InlineData("19640823+3234")] // A plus sign has no meaning when the century is written out.
    [InlineData("202100+5448")] // Nor in an organisationsnummer.
    [InlineData("640823/3234")]
    [InlineData("640823_3234")]
    [InlineData("640823.3234")]
    [InlineData("640823\u20133234")] // An en dash.
    [InlineData("640823\u22123234")] // A minus sign.
    [InlineData("+6408233234")]
    [InlineData("-6408233234")]
    [InlineData("640823-3234x")]
    [InlineData("x640823-3234")]
    [InlineData("640823\n3234")]
    [InlineData("6 4 0 8 2 3 3 2 3 4")]
    [InlineData("SE202100544801")] // A VAT number is not an organisationsnummer.
    [InlineData("\uFF11\uFF19\uFF16\uFF14\uFF10\uFF18\uFF12\uFF13\uFF13\uFF12\uFF13\uFF14")] // Fullwidth digits.
    [InlineData("\u0661\u0669\u0666\u0664\u0660\u0668\u0662\u0663\u0663\u0662\u0663\u0664")] // Arabic-Indic digits.
    [InlineData("<script>alert(1)</script>6408233234")]
    [InlineData("6408233234'; DROP TABLE users;--")]
    public void Anything_but_the_accepted_formats_is_rejected(string text)
    {
        SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(text, TestNumbers.ReferenceDate);

        Assert.Equal(SwedishIdentityNumberError.InvalidFormat, analysis.Error);
        Assert.False(analysis.IsValid);
        Assert.Null(analysis.Number);
        Assert.Null(analysis.ExpectedCheckDigit);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void No_text_at_all_is_reported_as_empty(string? text)
    {
        SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(text);

        Assert.Equal(SwedishIdentityNumberError.Empty, analysis.Error);
        Assert.Null(analysis.ExpectedCheckDigit);
        Assert.False(SwedishIdentityNumber.IsValid(text));
        Assert.False(SwedishIdentityNumber.TryParse(text, out SwedishIdentityNumber? number));
        Assert.Null(number);
    }

    [Fact]
    public void Parse_throws_for_null_and_names_the_parameter()
    {
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => SwedishIdentityNumber.Parse((string)null!)).ParamName);
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => IndividualIdentityNumber.Parse((string)null!)).ParamName);
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => Personnummer.Parse((string)null!)).ParamName);
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => Samordningsnummer.Parse((string)null!)).ParamName);
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => Organisationsnummer.Parse((string)null!)).ParamName);
        Assert.Equal("s", Assert.Throws<ArgumentNullException>(() => Personnummer.Parse((string)null!, TestNumbers.ReferenceDate)).ParamName);
    }

    [Fact]
    public void A_span_of_characters_is_read_like_a_string()
    {
        // The number sits in the middle of a line, as in a file with fixed positions. No string is made of it.
        ReadOnlySpan<char> line = "0042;19640823-3234;Stockholm";
        ReadOnlySpan<char> field = line[5..18];

        Assert.True(Personnummer.IsValid(field));
        Assert.True(Personnummer.TryParse(field, out Personnummer? number));
        Assert.Equal(number, Personnummer.Parse(field));
        Assert.Equal(number, Personnummer.Analyze(field).Number);
        Assert.Equal("196408233234", number.ToString());
    }
}
