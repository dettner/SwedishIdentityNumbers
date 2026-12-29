namespace SwedishIdentityNumbers.Tests;

public class SamordningsnummerTests
{
    /// <summary>
    /// Skatteverket's example, 701063-2391: "a man born on 3 October 1970 with the individual number 239".
    /// </summary>
    private static readonly Samordningsnummer SkatteverketsExample = Samordningsnummer.Parse(TestNumbers.Samordningsnummer);

    [Fact]
    public void It_holds_the_date_of_birth_with_60_added_to_the_day()
    {
        Assert.Equal(new DateOnly(1970, 10, 3), SkatteverketsExample.DateOfBirth);
    }

    [Fact]
    public void It_holds_the_individual_number()
    {
        Assert.Equal(239, SkatteverketsExample.IndividualNumber);
    }

    [Fact]
    public void It_holds_the_check_digit()
    {
        Assert.Equal(1, SkatteverketsExample.CheckDigit);
    }

    [Theory]
    [InlineData("197010632391", LegalSex.Male)] // The individual number 239 is odd.
    [InlineData("197010722390", LegalSex.Male)]
    [InlineData("191500722390", LegalSex.Male)]
    [InlineData("202601612381", LegalSex.Female)] // The individual number 238 is even.
    public void An_odd_individual_number_means_male_and_an_even_one_female(string text, LegalSex expected)
    {
        Assert.Equal(expected, Samordningsnummer.Parse(text).LegalSex);
    }

    [Theory]
    [InlineData("202601612381", 2026, 1, 1)] // The day 61 is the first of the month...
    [InlineData("202612912382", 2026, 12, 31)] // ...and 91 is the thirty-first.
    [InlineData("202002892392", 2020, 2, 29)] // A leap day.
    public void It_holds_any_day_of_the_year(string text, int year, int month, int day)
    {
        Assert.Equal(new DateOnly(year, month, day), Samordningsnummer.Parse(text).DateOfBirth);
    }

    /// <summary>
    /// These are all official test numbers from Skatteverket. A samordningsnummer can be given to someone whose date of
    /// birth is not fully known; the month or the day is then 00, and the day can be one that the month does not have.
    /// </summary>
    [Theory]
    [InlineData("191500722390")] // The month is not known: 00.
    [InlineData("191711602399")] // The day is not known: 60, which is 00 plus 60.
    [InlineData("193100602394")] // Neither is known.
    [InlineData("193002902397")] // 30 February.
    [InlineData("192004912388")] // 31 April.
    [InlineData("195102892386")] // 29 February in a year that was not a leap year.
    public void A_number_without_a_complete_date_of_birth_is_valid_and_has_no_date_of_birth(string text)
    {
        Samordningsnummer number = Samordningsnummer.Parse(text);

        Assert.Null(number.DateOfBirth);
        Assert.Equal(text, number.ToString());
    }

    [Fact]
    public void Create_adds_60_to_the_day_and_adds_the_check_digit()
    {
        Samordningsnummer number = Samordningsnummer.Create(new DateOnly(1970, 10, 3), individualNumber: 239);

        Assert.Equal(SkatteverketsExample, number);
        Assert.Equal("197010632391", number.ToString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000)]
    public void Create_turns_down_an_individual_number_outside_1_to_999(int individualNumber)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => Samordningsnummer.Create(new DateOnly(1970, 10, 3), individualNumber));

        Assert.Equal("individualNumber", exception.ParamName);
    }

    [Theory]
    [InlineData(1799, 12, 31)]
    [InlineData(2100, 1, 1)]
    public void Create_turns_down_a_date_of_birth_outside_1800_to_2099(int year, int month, int day)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => Samordningsnummer.Create(new DateOnly(year, month, day), 239));

        Assert.Equal("dateOfBirth", exception.ParamName);
    }

    [Theory]
    [InlineData(1800, 1, 1, 1, "180001610013")]
    [InlineData(2099, 12, 31, 999, "209912919991")]
    public void Create_accepts_the_first_and_the_last_of_what_is_allowed(int year, int month, int day, int individualNumber, string expected)
    {
        Samordningsnummer number = Samordningsnummer.Create(new DateOnly(year, month, day), individualNumber);

        Assert.Equal(expected, number.ToString());
        Assert.True(Samordningsnummer.IsValid(expected));
    }

    [Fact]
    public void A_samordningsnummer_is_not_a_personnummer()
    {
        // In version 1 of the library Samordningsnummer was derived from Personnummer, so that every method that asked
        // for a personnummer also took a samordningsnummer. Now they are two kinds of individual identity number.
        IndividualIdentityNumber number = SkatteverketsExample;

        Assert.False(number is Personnummer);
        Assert.False(Personnummer.IsValid(TestNumbers.Samordningsnummer));
    }
}
