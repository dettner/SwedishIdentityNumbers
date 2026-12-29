using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The culture of the thread makes no difference. Version 1 of the library read the date of birth with the current
/// culture, and so with its calendar: under a Thai culture someone born in 1987 came out as born in 2044.
/// </summary>
public class CultureTests
{
    [Theory]
    [InlineData("")] // The invariant culture.
    [InlineData("sv-SE")]
    [InlineData("en-US")]
    [InlineData("th-TH")] // The Thai Buddhist calendar, where this year is 2569.
    [InlineData("ar-SA")] // The Umm al-Qura calendar, and Arabic-Indic digits.
    [InlineData("fa-IR")] // The Persian calendar.
    [InlineData("ja-JP")]
    public void A_number_is_read_and_written_the_same_in_every_culture(string cultureName)
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        CultureInfo originalUICulture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);

            Personnummer number = Personnummer.Parse("640823-3234", TestNumbers.ReferenceDate);

            Assert.Equal(new DateOnly(1964, 8, 23), number.DateOfBirth);
            Assert.Equal(323, number.BirthNumber);
            Assert.Equal("196408233234", number.ToString());
            Assert.Equal("640823-3234", number.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator, TestNumbers.ReferenceDate));
            Assert.Equal("19640823-3234", $"{number:12-}");
            Assert.Equal("196408233234", string.Format(CultureInfo.CurrentCulture, "{0}", number));
            Assert.Equal(number, Personnummer.Create(new DateOnly(1964, 8, 23), 323));
            Assert.Equal(new DateOnly(1970, 10, 3), Samordningsnummer.Parse("701063-2391", TestNumbers.ReferenceDate).DateOfBirth);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUICulture;
        }
    }
}
