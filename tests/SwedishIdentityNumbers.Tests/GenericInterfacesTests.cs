using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The types implement the interfaces that generic code uses to parse and format: <see cref="IParsable{TSelf}"/>,
/// <see cref="ISpanParsable{TSelf}"/> and <see cref="ISpanFormattable"/>. The format provider that those interfaces
/// pass along is not used, since an identity number is written the same way in every culture.
/// </summary>
public class GenericInterfacesTests
{
    [Fact]
    public void Each_type_is_parsed_through_the_interface_as_through_its_own_methods()
    {
        Assert.IsType<Organisationsnummer>(Parse<SwedishIdentityNumber>("202100-5448"));
        Assert.IsType<Samordningsnummer>(Parse<IndividualIdentityNumber>("19701063-2391"));
        Assert.Equal(Personnummer.Parse(TestNumbers.Personnummer), Parse<Personnummer>("19640823-3234"));
        Assert.Equal(Samordningsnummer.Parse(TestNumbers.Samordningsnummer), Parse<Samordningsnummer>("19701063-2391"));
        Assert.Equal(Organisationsnummer.Parse(TestNumbers.Organisationsnummer), Parse<Organisationsnummer>("202100-5448"));

        Assert.IsType<Organisationsnummer>(ParseSpan<SwedishIdentityNumber>("202100-5448"));
        Assert.IsType<Samordningsnummer>(ParseSpan<IndividualIdentityNumber>("19701063-2391"));
        Assert.Equal(Personnummer.Parse(TestNumbers.Personnummer), ParseSpan<Personnummer>("19640823-3234"));
        Assert.Equal(Samordningsnummer.Parse(TestNumbers.Samordningsnummer), ParseSpan<Samordningsnummer>("19701063-2391"));
        Assert.Equal(Organisationsnummer.Parse(TestNumbers.Organisationsnummer), ParseSpan<Organisationsnummer>("202100-5448"));
    }

    [Fact]
    public void Each_type_turns_down_other_kinds_through_the_interface_too()
    {
        Assert.Throws<FormatException>(() => Parse<IndividualIdentityNumber>("202100-5448"));
        Assert.Throws<FormatException>(() => Parse<Personnummer>("19701063-2391"));
        Assert.Throws<FormatException>(() => Parse<Samordningsnummer>("19640823-3234"));
        Assert.Throws<FormatException>(() => Parse<Organisationsnummer>("19640823-3234"));
        Assert.Throws<FormatException>(() => ParseSpan<Personnummer>("202100-5448"));

        Assert.False(TryParse("202100-5448", out IndividualIdentityNumber? individual));
        Assert.False(TryParse("19701063-2391", out Personnummer? personnummer));
        Assert.False(TryParse("19640823-3234", out Samordningsnummer? samordningsnummer));
        Assert.False(TryParse("19640823-3234", out Organisationsnummer? organisationsnummer));
        Assert.False(TryParseSpan("202100-5448", out Personnummer? fromSpan));
        Assert.Null(individual);
        Assert.Null(personnummer);
        Assert.Null(samordningsnummer);
        Assert.Null(organisationsnummer);
        Assert.Null(fromSpan);
    }

    [Fact]
    public void TryParse_through_the_interface_gives_the_number()
    {
        Assert.True(TryParse("640823-3234", out SwedishIdentityNumber? any));
        Assert.True(TryParse("19640823-3234", out Personnummer? personnummer));
        Assert.True(TryParseSpan("19701063-2391", out Samordningsnummer? samordningsnummer));
        Assert.True(TryParseSpan("202100-5448", out Organisationsnummer? organisationsnummer));

        Assert.IsType<Personnummer>(any);
        Assert.Equal("196408233234", personnummer.ToString());
        Assert.Equal("197010632391", samordningsnummer.ToString());
        Assert.Equal("2021005448", organisationsnummer.ToString());
    }

    [Fact]
    public void Null_is_treated_as_by_the_types_own_methods()
    {
        Assert.Throws<ArgumentNullException>(() => Parse<Personnummer>(null!));
        Assert.False(TryParse(null, out Personnummer? number));
        Assert.Null(number);
    }

    [Fact]
    public void A_number_is_formatted_through_the_interfaces()
    {
        SwedishIdentityNumber number = Personnummer.Parse(TestNumbers.Personnummer);
        Span<char> destination = stackalloc char[13];

        Assert.Equal("19640823-3234", Format(number, "12-"));
        Assert.Equal("196408233234", Format(number, null));
        Assert.True(TryFormat(number, destination, out int charsWritten, "12-"));
        Assert.Equal("19640823-3234", destination[..charsWritten].ToString());
        Assert.False(TryFormat(number, destination[..12], out charsWritten, "12-"));
        Assert.Equal(0, charsWritten);
        Assert.True(TryFormat(number, destination, out charsWritten, default));
        Assert.Equal("196408233234", destination[..charsWritten].ToString());
    }

    private static T Parse<T>(string text)
        where T : IParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParse<T>(string? text, [NotNullWhen(true)] out T? result)
        where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseSpan<T>(ReadOnlySpan<char> text)
        where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseSpan<T>(ReadOnlySpan<char> text, [NotNullWhen(true)] out T? result)
        where T : ISpanParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static string Format<T>(T value, string? format)
        where T : IFormattable => value.ToString(format, CultureInfo.InvariantCulture);

    private static bool TryFormat<T>(T value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format)
        where T : ISpanFormattable => value.TryFormat(destination, out charsWritten, format, CultureInfo.InvariantCulture);
}
