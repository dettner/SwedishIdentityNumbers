namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// Why a text is not a valid number: every reason, and the order in which the reasons are looked for.
/// </summary>
public class AnalysisTests
{
    [Theory]
    [InlineData("17640823-3234")] // Too early.
    [InlineData("006408233234")]
    [InlineData("166408233234")] // 16 goes before an organisationsnummer, and this is the digits of a personnummer.
    [InlineData("21640823-3234")] // Too late: nobody is born in the 2100s yet.
    [InlineData("996408233234")]
    [InlineData("217010632391")] // The same goes for a samordningsnummer.
    public void A_century_other_than_18_19_and_20_is_not_valid(string text)
    {
        Assert.Equal(SwedishIdentityNumberError.InvalidCentury, SwedishIdentityNumber.Analyze(text).Error);
    }

    [Theory]
    [InlineData("180001010016")]
    [InlineData("209912319994")]
    public void The_first_and_the_last_year_of_those_centuries_are_valid(string text)
    {
        Assert.True(SwedishIdentityNumber.Analyze(text).IsValid);
    }

    [Theory]
    [InlineData("196400233234")] // The month 00.
    [InlineData("196413013234")] // The month 13.
    [InlineData("196408003234")] // The day 00.
    [InlineData("196408323234")] // The day 32.
    [InlineData("196402303234")] // 30 February.
    [InlineData("196302293234")] // 29 February in a year that is not a leap year.
    [InlineData("190002292381")] // 1900 was not a leap year, though it can be divided by four.
    [InlineData("196408593234")] // The day 59 is neither a day nor a day plus 60.
    [InlineData("197013632391")] // The month 13 in a samordningsnummer.
    [InlineData("197010922391")] // The day 92, which is 32 plus 60.
    [InlineData("197010992391")]
    [InlineData("202021005448")] // An organisationsnummer after 20 instead of 16 is read as a date.
    [InlineData("192021005448")]
    public void A_date_of_birth_that_cannot_be_is_not_valid(string text)
    {
        Assert.Equal(SwedishIdentityNumberError.InvalidDate, SwedishIdentityNumber.Analyze(text).Error);
    }

    [Theory]
    [InlineData("196408230008")]
    [InlineData("640823-0008")]
    public void The_birth_number_000_is_not_valid_though_the_check_digit_is_right(string text)
    {
        Assert.Equal(
            SwedishIdentityNumberError.InvalidBirthNumber,
            SwedishIdentityNumber.Analyze(text, TestNumbers.ReferenceDate).Error);
    }

    [Theory]
    [InlineData("197010630007")]
    [InlineData("701063-0007")]
    public void The_individual_number_000_is_not_valid_though_the_check_digit_is_right(string text)
    {
        Assert.Equal(
            SwedishIdentityNumberError.InvalidIndividualNumber,
            SwedishIdentityNumber.Analyze(text, TestNumbers.ReferenceDate).Error);
    }

    [Theory]
    [InlineData("002100-5442")]
    [InlineData("402100-5444")]
    [InlineData("164021005444")]
    public void The_group_numbers_0_and_4_are_not_valid_though_the_check_digit_is_right(string text)
    {
        Assert.Equal(SwedishIdentityNumberError.InvalidGroupNumber, SwedishIdentityNumber.Analyze(text).Error);
    }

    [Theory]
    [InlineData("640823-3235", 4)]
    [InlineData("19640823-3230", 4)]
    [InlineData("701063-2390", 1)]
    [InlineData("202100-5449", 8)]
    [InlineData("162021005440", 8)]
    public void A_wrong_check_digit_is_not_valid_and_the_right_one_is_told(string text, int expectedCheckDigit)
    {
        SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(text, TestNumbers.ReferenceDate);

        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, analysis.Error);
        Assert.Equal(expectedCheckDigit, analysis.ExpectedCheckDigit);
        Assert.Null(analysis.Number);
    }

    [Theory]
    [InlineData("176413010005", SwedishIdentityNumberError.InvalidCentury)] // Wrong century, date, birth number and check digit.
    [InlineData("196413010005", SwedishIdentityNumberError.InvalidDate)] // Wrong date, birth number and check digit.
    [InlineData("196408230005", SwedishIdentityNumberError.InvalidBirthNumber)] // Wrong birth number and check digit.
    [InlineData("197010630005", SwedishIdentityNumberError.InvalidIndividualNumber)]
    [InlineData("402100-5449", SwedishIdentityNumberError.InvalidGroupNumber)] // Wrong group number and check digit.
    public void The_first_thing_that_is_wrong_is_the_one_reported(string text, SwedishIdentityNumberError expected)
    {
        Assert.Equal(expected, SwedishIdentityNumber.Analyze(text).Error);
    }

    [Theory]
    [InlineData("196413013233")] // Not valid: the month is 13.
    [InlineData("196408230008")] // Not valid: the birth number is 000.
    [InlineData("002100-5442")] // Not valid: the group number is 0.
    public void The_check_digit_is_worked_out_whenever_there_are_ten_digits(string text)
    {
        SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze(text);

        Assert.False(analysis.IsValid);
        Assert.Equal(text[^1] - '0', analysis.ExpectedCheckDigit);
    }

    [Fact]
    public void A_valid_text_gives_the_number()
    {
        SwedishIdentityNumberAnalysis<SwedishIdentityNumber> analysis = SwedishIdentityNumber.Analyze("640823-3234", TestNumbers.ReferenceDate);

        Assert.True(analysis.IsValid);
        Assert.Equal(SwedishIdentityNumberError.None, analysis.Error);
        Assert.Equal(Personnummer.Parse(TestNumbers.Personnummer), analysis.Number);
        Assert.IsType<Personnummer>(analysis.Number);
        Assert.Equal(4, analysis.ExpectedCheckDigit);
    }

    [Fact]
    public void The_number_has_the_type_that_was_asked_for()
    {
        SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze(TestNumbers.Personnummer);

        // No cast is needed, and once IsValid is true the compiler knows that the number is there.
        DateOnly? dateOfBirth = analysis.IsValid ? analysis.Number.DateOfBirth : null;

        Assert.Equal(new DateOnly(1964, 8, 23), dateOfBirth);
    }

    [Fact]
    public void A_valid_number_of_another_kind_than_the_one_asked_for_is_reported_as_such()
    {
        SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze("202100-5448");

        Assert.False(analysis.IsValid);
        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, analysis.Error);
        Assert.Null(analysis.Number);
        Assert.Equal(8, analysis.ExpectedCheckDigit);
    }

    [Fact]
    public void A_text_that_is_not_valid_at_all_is_reported_the_same_whatever_kind_is_asked_for()
    {
        const string wrongCheckDigit = "640823-3235";

        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, SwedishIdentityNumber.Analyze(wrongCheckDigit).Error);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, IndividualIdentityNumber.Analyze(wrongCheckDigit).Error);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, Personnummer.Analyze(wrongCheckDigit).Error);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, Samordningsnummer.Analyze(wrongCheckDigit).Error);
        Assert.Equal(SwedishIdentityNumberError.InvalidCheckDigit, Organisationsnummer.Analyze(wrongCheckDigit).Error);
    }
}
