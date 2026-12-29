namespace SwedishIdentityNumbers.Tests;

public class PersonnummerTests
{
    /// <summary>
    /// Skatteverket's example, 640823-3234: "a man born on 23 August 1964 with the birth number 323".
    /// </summary>
    private static readonly Personnummer SkatteverketsExample = Personnummer.Parse(TestNumbers.Personnummer);

    [Fact]
    public void It_holds_the_date_of_birth()
    {
        Assert.Equal(new DateOnly(1964, 8, 23), SkatteverketsExample.DateOfBirth);
    }

    [Fact]
    public void It_holds_the_birth_number()
    {
        Assert.Equal(323, SkatteverketsExample.BirthNumber);
    }

    [Fact]
    public void It_holds_the_check_digit()
    {
        Assert.Equal(4, SkatteverketsExample.CheckDigit);
    }

    [Theory]
    [InlineData("196408233234", LegalSex.Male)] // The birth number 323 is odd.
    [InlineData("199001012385", LegalSex.Female)] // The birth number 238 is even.
    [InlineData("199001032391", LegalSex.Male)]
    [InlineData("190001019801", LegalSex.Female)]
    public void An_odd_birth_number_means_male_and_an_even_one_female(string text, LegalSex expected)
    {
        Assert.Equal(expected, Personnummer.Parse(text).LegalSex);
    }

    [Fact]
    public void Its_date_of_birth_is_always_there()
    {
        // Seen as a personnummer the date of birth cannot be null. Seen as any individual identity number it can,
        // because a samordningsnummer need not hold a complete date.
        DateOnly asPersonnummer = SkatteverketsExample.DateOfBirth;
        DateOnly? asIndividualIdentityNumber = ((IndividualIdentityNumber)SkatteverketsExample).DateOfBirth;

        Assert.Equal(asPersonnummer, asIndividualIdentityNumber);
    }

    [Theory]
    [InlineData("200002292381", 2000, 2, 29)] // A leap day.
    [InlineData("189001019802", 1890, 1, 1)] // The earliest official test number.
    [InlineData("202712312384", 2027, 12, 31)] // The latest.
    [InlineData("201601012394", 2016, 1, 1)] // With ten digits it begins with 16, like a twelve-digit organisationsnummer.
    [InlineData("180001010016", 1800, 1, 1)] // The first day there can be...
    [InlineData("209912319994", 2099, 12, 31)] // ...and the last.
    public void It_holds_any_date_from_1800_to_2099(string text, int year, int month, int day)
    {
        Assert.Equal(new DateOnly(year, month, day), Personnummer.Parse(text).DateOfBirth);
    }

    [Fact]
    public void A_ten_digit_personnummer_that_begins_with_16_is_not_taken_for_an_organisationsnummer()
    {
        // Version 1 of the library removed a leading 16 from every number, so nobody born in 1916 or 2016 could be read.
        Personnummer number = Personnummer.Parse("160101-2394", TestNumbers.ReferenceDate);

        Assert.Equal(new DateOnly(2016, 1, 1), number.DateOfBirth);
    }

    [Fact]
    public void Create_adds_the_check_digit_to_a_date_of_birth_and_a_birth_number()
    {
        Personnummer number = Personnummer.Create(new DateOnly(1964, 8, 23), birthNumber: 323);

        Assert.Equal(SkatteverketsExample, number);
        Assert.Equal(4, number.CheckDigit);
    }

    [Theory]
    [InlineData(1800, 1, 1, 1, "180001010016")]
    [InlineData(1985, 1, 13, 999, "198501139995")]
    [InlineData(2000, 2, 29, 238, "200002292381")]
    [InlineData(2099, 12, 31, 999, "209912319994")]
    public void Create_accepts_the_first_and_the_last_of_what_is_allowed(int year, int month, int day, int birthNumber, string expected)
    {
        Personnummer number = Personnummer.Create(new DateOnly(year, month, day), birthNumber);

        Assert.Equal(expected, number.ToString());
        Assert.True(Personnummer.IsValid(expected));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000)]
    public void Create_turns_down_a_birth_number_outside_1_to_999(int birthNumber)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => Personnummer.Create(new DateOnly(1964, 8, 23), birthNumber));

        Assert.Equal("birthNumber", exception.ParamName);
    }

    [Theory]
    [InlineData(1799, 12, 31)]
    [InlineData(2100, 1, 1)]
    public void Create_turns_down_a_date_of_birth_outside_1800_to_2099(int year, int month, int day)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => Personnummer.Create(new DateOnly(year, month, day), 323));

        Assert.Equal("dateOfBirth", exception.ParamName);
    }
}
