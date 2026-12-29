using System.ComponentModel;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// Much of .NET converts strings through <see cref="TypeDescriptor"/>: configuration binding, ASP.NET Core MVC model
/// binding and Json.NET, to name three. Every identity number type has a converter for them to find.
/// </summary>
public class TypeConverterTests
{
    [Theory]
    [InlineData(typeof(SwedishIdentityNumber), "202100-5448", typeof(Organisationsnummer))]
    [InlineData(typeof(IndividualIdentityNumber), "19701063-2391", typeof(Samordningsnummer))]
    [InlineData(typeof(Personnummer), "19640823-3234", typeof(Personnummer))]
    [InlineData(typeof(Samordningsnummer), "19701063-2391", typeof(Samordningsnummer))]
    [InlineData(typeof(Organisationsnummer), "202100-5448", typeof(Organisationsnummer))]
    public void A_number_is_converted_from_a_string_and_back(Type type, string text, Type expectedType)
    {
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        Assert.True(converter.CanConvertFrom(typeof(string)));
        Assert.True(converter.CanConvertTo(typeof(string)));

        object? number = converter.ConvertFromInvariantString(text);

        Assert.IsType(expectedType, number);
        Assert.Equal(SwedishIdentityNumber.Parse(text), number);
        Assert.Equal(number.ToString(), converter.ConvertToInvariantString(number));
    }

    [Theory]
    [InlineData(typeof(Personnummer), "202100-5448")] // Another kind.
    [InlineData(typeof(Organisationsnummer), "19640823-3234")]
    [InlineData(typeof(IndividualIdentityNumber), "202100-5448")]
    [InlineData(typeof(SwedishIdentityNumber), "19640823-3235")] // The wrong check digit.
    [InlineData(typeof(SwedishIdentityNumber), "")]
    public void A_string_that_is_not_a_valid_number_of_the_right_kind_throws(Type type, string text)
    {
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        Assert.Throws<FormatException>(() => converter.ConvertFromInvariantString(text));
    }

    [Fact]
    public void Nothing_but_a_string_is_converted()
    {
        TypeConverter converter = TypeDescriptor.GetConverter(typeof(Personnummer));

        Assert.False(converter.CanConvertFrom(typeof(long)));
        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(196408233234L));
    }
}
