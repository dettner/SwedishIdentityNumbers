using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SwedishIdentityNumbers.Serialization;

/// <summary>
/// Converts a Swedish identity number to and from a JSON string, also as the key of a dictionary.
/// </summary>
/// <typeparam name="T">
/// The type of identity number: <see cref="SwedishIdentityNumber"/> or one of its more specific types.
/// </typeparam>
/// <remarks>
/// <para>
/// The identity number types are marked to use this converter, so it does not have to be registered: they work with
/// <see cref="JsonSerializer"/> as they are, also with source generation.
/// </para>
/// <para>
/// A number is written as the text of <see cref="SwedishIdentityNumber.ToString()"/> and read in any of the
/// <see cref="SwedishIdentityNumber">accepted formats</see>. Reading a number of another kind than <typeparamref name="T"/>,
/// or anything that is not a valid number, throws a <see cref="JsonException"/>.
/// </para>
/// </remarks>
public sealed class SwedishIdentityNumberJsonConverter<T> : JsonConverter<T>
    where T : SwedishIdentityNumber, IParsable<T>
{
    /// <inheritdoc/>
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String
            ? Parse(ref reader)
            : throw new JsonException($"A {typeof(T).Name} must be a JSON string.");

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);

        writer.WriteStringValue(value.ToString());
    }

    /// <inheritdoc/>
    public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Parse(ref reader);

    /// <inheritdoc/>
    public override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);

        writer.WritePropertyName(value.ToString());
    }

    private static T Parse(ref Utf8JsonReader reader) =>
        T.TryParse(reader.GetString(), provider: null, out T? number)
            ? number
            : throw new JsonException($"The JSON string is not a valid {typeof(T).Name}.");
}
