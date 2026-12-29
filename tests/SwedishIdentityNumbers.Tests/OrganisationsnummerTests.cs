namespace SwedishIdentityNumbers.Tests;

public class OrganisationsnummerTests
{
    /// <summary>Skatteverket's own organisationsnummer, 202100-5448.</summary>
    private static readonly Organisationsnummer Skatteverket = Organisationsnummer.Parse(TestNumbers.Organisationsnummer);

    [Fact]
    public void It_holds_the_group_number()
    {
        Assert.Equal(2, Skatteverket.GroupNumber);
    }

    [Fact]
    public void It_holds_the_check_digit()
    {
        Assert.Equal(8, Skatteverket.CheckDigit);
    }

    /// <summary>
    /// The numbers of some well-known organisations. An organisationsnummer is public and identifies no person.
    /// </summary>
    [Theory]
    [InlineData("202100-5448", 2)] // Skatteverket, a government agency.
    [InlineData("202100-5489", 2)] // Bolagsverket, a government agency.
    [InlineData("212000-0142", 2)] // Stockholms kommun, a municipality.
    [InlineData("556036-0793", 5)] // Saab AB, a limited company.
    [InlineData("556012-5790", 5)] // AB Volvo, a limited company.
    public void The_numbers_of_real_organisations_are_valid(string text, int expectedGroupNumber)
    {
        Organisationsnummer number = Organisationsnummer.Parse(text);

        Assert.Equal(expectedGroupNumber, number.GroupNumber);
    }

    [Fact]
    public void The_legal_form_is_not_guessed_from_the_number()
    {
        // Version 1 of the library told the "probable company form" from the first digits, and called Stockholms kommun
        // a religious community. Skatteverket states that the legal form cannot be read from the number, so there is
        // no such property any more: all the number tells is its group number.
        Organisationsnummer stockholmsKommun = Organisationsnummer.Parse("212000-0142");

        Assert.Equal(2, stockholmsKommun.GroupNumber);
        Assert.Null(typeof(Organisationsnummer).GetProperty("ProbableSwedishCompanyForm"));
    }

    [Fact]
    public void A_third_digit_below_two_is_not_an_organisationsnummer_even_with_the_right_check_digit()
    {
        // The check digit of 551234-5678 is right, but the third digit of an organisationsnummer is always at least 2,
        // so that it cannot be taken for a personnummer. The digits are therefore read as a date, which they are not.
        const string text = "551234-5678";

        Assert.True(Luhn.IsValid("5512345678"));
        Assert.False(Organisationsnummer.IsValid(text));
        Assert.Equal(SwedishIdentityNumberError.InvalidDate, Organisationsnummer.Analyze(text).Error);
    }

    [Fact]
    public void A_personnummer_is_not_an_organisationsnummer()
    {
        // A sole trader uses the owner's personnummer, but that does not make it an organisationsnummer. Where the
        // number of any business is accepted, SwedishIdentityNumber is the type to use.
        Assert.False(Organisationsnummer.IsValid(TestNumbers.Personnummer));
        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, Organisationsnummer.Analyze(TestNumbers.Personnummer).Error);
        Assert.True(SwedishIdentityNumber.IsValid(TestNumbers.Personnummer));
    }

    [Theory]
    [InlineData("162021005448")]
    [InlineData("16202100-5448")]
    public void With_twelve_digits_it_begins_with_16(string text)
    {
        Assert.Equal(Skatteverket, Organisationsnummer.Parse(text));
    }

    [Theory]
    [InlineData("192021005448")]
    [InlineData("202021005448")]
    [InlineData("002021005448")]
    [InlineData("172021005448")]
    public void With_twelve_digits_it_begins_with_nothing_but_16(string text)
    {
        Assert.False(Organisationsnummer.IsValid(text));
        Assert.False(SwedishIdentityNumber.IsValid(text));
    }

    [Theory]
    [InlineData("002100-5442")]
    [InlineData("402100-5444")]
    public void The_group_numbers_0_and_4_are_not_used(string text)
    {
        Assert.True(Luhn.IsValid(text.Replace("-", string.Empty, StringComparison.Ordinal)));
        Assert.False(Organisationsnummer.IsValid(text));
    }

    [Fact]
    public void An_organisationsnummer_that_begins_with_16_is_read_as_ten_digits_when_it_has_ten()
    {
        // 165560-3601 is made up, but correctly formed: ten digits that happen to begin with 16.
        Organisationsnummer number = Organisationsnummer.Parse("1655603601");

        Assert.Equal(1, number.GroupNumber);
        Assert.Equal("1655603601", number.ToString());
        Assert.Equal("161655603601", number.ToString(SwedishIdentityNumberFormat.TwelveDigits));
    }
}
