using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

public class LuhnTests
{
    [Theory]
    [InlineData("640823323", 4)] // Skatteverket's example of a personnummer, 640823-3234.
    [InlineData("701063239", 1)] // Skatteverket's example of a samordningsnummer, 701063-2391.
    [InlineData("202100544", 8)] // Skatteverket's organisationsnummer, 202100-5448.
    [InlineData("7992739871", 3)] // The example that is used to explain the algorithm all over the world.
    [InlineData("0", 0)]
    [InlineData("000000000", 0)]
    [InlineData("5", 9)] // 5 doubled is 10, and 1 + 0 is 1.
    [InlineData("9", 1)] // 9 doubled is 18, and 1 + 8 is 9.
    public void The_check_digit_is_computed_from_the_digits_before_it(string digits, int expected)
    {
        Assert.Equal(expected, Luhn.ComputeCheckDigit(digits));
    }

    [Theory]
    [InlineData("6408233234")]
    [InlineData("7010632391")]
    [InlineData("2021005448")]
    [InlineData("79927398713")]
    [InlineData("00")]
    public void Digits_that_end_with_the_right_check_digit_are_valid(string digits)
    {
        Assert.True(Luhn.IsValid(digits));
    }

    [Theory]
    [InlineData("6408233235")]
    [InlineData("79927398710")]
    [InlineData("01")]
    public void Digits_that_end_with_another_digit_are_not_valid(string digits)
    {
        Assert.False(Luhn.IsValid(digits));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")] // A check digit with nothing to check.
    [InlineData("640823-3234")]
    [InlineData("6408233234 ")]
    [InlineData("64082e3234")]
    [InlineData("\u0660\u0667")] // Arabic-Indic digits. Version 1 of the library took these for valid.
    [InlineData("\uFF10\uFF10")] // Fullwidth digits.
    public void Anything_but_at_least_two_of_the_digits_0_to_9_is_not_valid(string digits)
    {
        Assert.False(Luhn.IsValid(digits));
    }

    [Theory]
    [InlineData("")]
    [InlineData("640823-323")]
    [InlineData(" 640823323")]
    [InlineData("\u0660\u0667")]
    public void A_check_digit_is_only_computed_for_the_digits_0_to_9(string digits)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => Luhn.ComputeCheckDigit(digits));

        Assert.Equal("digits", exception.ParamName);
    }

    [Fact]
    public void The_computed_check_digit_is_the_only_valid_one_for_digits_of_any_length()
    {
        Random random = new(20261229);

        for (int length = 1; length <= 200; length++)
        {
            string digits = string.Concat(Enumerable.Range(0, length).Select(_ => (char)('0' + random.Next(10))));

            int checkDigit = Luhn.ComputeCheckDigit(digits);

            for (int lastDigit = 0; lastDigit <= 9; lastDigit++)
            {
                string withLastDigit = string.Create(CultureInfo.InvariantCulture, $"{digits}{lastDigit}");
                Assert.Equal(lastDigit == checkDigit, Luhn.IsValid(withLastDigit));
            }
        }
    }

    [Fact]
    public void Very_many_digits_do_not_overflow()
    {
        // A million nines without a check digit: each doubled nine counts as 9, so the sum is a multiple of ten
        // exactly when the number of nines is.
        string nines = new('9', 1_000_000);

        Assert.Equal(0, Luhn.ComputeCheckDigit(nines));
        Assert.True(Luhn.IsValid(nines + "0"));
    }

    /// <summary>
    /// What the check digit is there for: it catches every mistyped digit, and every swap of two digits next to each
    /// other except 0 and 9.
    /// </summary>
    [Fact]
    public void One_wrong_digit_or_two_swapped_digits_make_an_official_test_number_invalid()
    {
        foreach (string text in TestNumbers.OfficialPersonnummer.Where((_, index) => index % 50 == 0))
        {
            char[] tenDigits = text[2..].ToCharArray();

            for (int position = 0; position < tenDigits.Length; position++)
            {
                char original = tenDigits[position];

                for (char other = '0'; other <= '9'; other++)
                {
                    if (other != original)
                    {
                        tenDigits[position] = other;
                        Assert.False(Luhn.IsValid(tenDigits), $"{text} with {other} at position {position}");
                        Assert.False(SwedishIdentityNumber.IsValid(tenDigits, TestNumbers.ReferenceDate));
                    }
                }

                tenDigits[position] = original;
            }

            for (int position = 0; position < tenDigits.Length - 1; position++)
            {
                (char first, char second) = (tenDigits[position], tenDigits[position + 1]);
                bool isCaught = first != second && (first, second) is not (('0', '9') or ('9', '0'));

                if (isCaught)
                {
                    (tenDigits[position], tenDigits[position + 1]) = (second, first);
                    Assert.False(Luhn.IsValid(tenDigits), $"{text} with positions {position} and {position + 1} swapped");
                    (tenDigits[position], tenDigits[position + 1]) = (first, second);
                }
            }
        }
    }
}
