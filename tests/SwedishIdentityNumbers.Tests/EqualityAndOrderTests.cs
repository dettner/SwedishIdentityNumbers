namespace SwedishIdentityNumbers.Tests;

public class EqualityAndOrderTests
{
    [Theory]
    [InlineData("196408233234", "19640823-3234")]
    [InlineData("196408233234", "640823-3234")]
    [InlineData("197010632391", "701063-2391")]
    [InlineData("2021005448", "16202100-5448")]
    public void The_same_number_is_equal_however_it_was_written(string first, string second)
    {
        SwedishIdentityNumber left = SwedishIdentityNumber.Parse(first, TestNumbers.ReferenceDate);
        SwedishIdentityNumber right = SwedishIdentityNumber.Parse(second, TestNumbers.ReferenceDate);

        Assert.NotSame(left, right);
        Assert.True(left.Equals(right));
        Assert.True(left.Equals((object)right));
        Assert.True(left == right);
        Assert.False(left != right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
        Assert.Equal(0, left.CompareTo(right));
    }

    [Theory]
    [InlineData("196408233234", "199001012385")] // Two personnummer.
    [InlineData("196408233234", "186408233234")] // The same ten digits, a hundred years apart.
    [InlineData("196408233234", "197010632391")] // A personnummer and a samordningsnummer.
    [InlineData("196408233234", "2021005448")] // A personnummer and an organisationsnummer.
    public void Different_numbers_are_not_equal(string first, string second)
    {
        SwedishIdentityNumber left = SwedishIdentityNumber.Parse(first);
        SwedishIdentityNumber right = SwedishIdentityNumber.Parse(second);

        Assert.False(left.Equals(right));
        Assert.False(left.Equals((object)right));
        Assert.False(left == right);
        Assert.True(left != right);
        Assert.NotEqual(0, left.CompareTo(right));
    }

    [Fact]
    public void A_number_is_equal_to_itself_seen_as_a_more_general_type()
    {
        Personnummer personnummer = Personnummer.Parse(TestNumbers.Personnummer);
        IndividualIdentityNumber individual = IndividualIdentityNumber.Parse(TestNumbers.Personnummer);
        SwedishIdentityNumber any = SwedishIdentityNumber.Parse(TestNumbers.Personnummer);

        Assert.True(personnummer == individual);
        Assert.True(individual == any);
        Assert.True(personnummer.Equals(any));
    }

    [Fact]
    public void Nothing_is_equal_to_null_but_null()
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(TestNumbers.Personnummer);
        SwedishIdentityNumber? nothing = null;

        Assert.False(number.Equals(nothing));
        Assert.False(number.Equals((object?)null));
        Assert.False(number == nothing);
        Assert.False(nothing == number);
        Assert.True(number != nothing);
        Assert.True(nothing == null);
        Assert.False(number.Equals("196408233234"));
    }

    [Fact]
    public void Numbers_work_as_keys()
    {
        // In version 1 of the library two instances of the same number were different keys.
        Dictionary<SwedishIdentityNumber, string> names = new()
        {
            [Personnummer.Parse("196408233234")] = "the example in the brochure",
            [Organisationsnummer.Parse("202100-5448")] = "Skatteverket",
        };

        Assert.Equal("the example in the brochure", names[Personnummer.Parse("19640823-3234")]);
        Assert.Equal("Skatteverket", names[SwedishIdentityNumber.Parse("162021005448")]);
        Assert.Single(new HashSet<SwedishIdentityNumber> { Personnummer.Parse("196408233234"), Personnummer.Parse("19640823-3234") });
    }

    [Fact]
    public void Numbers_are_sorted_by_their_twelve_digits()
    {
        string[] unsorted = ["199001012385", "2021005448", "197010632391", "189001019802", "5560360793", "197010189269", "196408233234"];

        string[] sorted = [.. unsorted.Select(SwedishIdentityNumber.Parse).Order().Select(number => number.ToString())];

        // First the organisations, which begin with 16 when written with twelve digits. Then the persons by date of
        // birth, where a samordningsnummer comes after the personnummer of the same month, since its day is 60 higher.
        Assert.Equal(
            ["2021005448", "5560360793", "189001019802", "196408233234", "197010189269", "197010632391", "199001012385"],
            sorted);
    }

    [Fact]
    public void Any_number_comes_after_null()
    {
        SwedishIdentityNumber number = SwedishIdentityNumber.Parse(TestNumbers.Personnummer);

        Assert.True(number.CompareTo(null) > 0);
        Assert.True(((IComparable)number).CompareTo(null) > 0);
    }

    [Fact]
    public void A_number_is_only_compared_with_another_number()
    {
        IComparable number = SwedishIdentityNumber.Parse(TestNumbers.Personnummer);

        Assert.Equal(0, number.CompareTo(Personnummer.Parse(TestNumbers.Personnummer)));
        Assert.Throws<ArgumentException>(() => number.CompareTo("196408233234"));
    }
}
