using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace SwedishIdentityNumbers.Serialization;

/// <summary>
/// Converts a Swedish identity number from a string, for the parts of .NET that find their conversions through
/// <see cref="TypeDescriptor"/>: configuration binding, ASP.NET Core MVC model binding, and libraries such as Json.NET.
/// </summary>
/// <remarks>
/// Converting to a string needs no code here: the base class calls <see cref="SwedishIdentityNumber.ToString()"/>.
/// </remarks>
[SuppressMessage(
    "Performance",
    "CA1812:Avoid uninstantiated internal classes",
    Justification = "TypeDescriptor creates the converter from the TypeConverterAttribute on each identity number type.")]
internal sealed class SwedishIdentityNumberTypeConverter<T> : TypeConverter
    where T : SwedishIdentityNumber, IParsable<T>
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string text ? T.Parse(text, culture) : base.ConvertFrom(context, culture, value);
}
