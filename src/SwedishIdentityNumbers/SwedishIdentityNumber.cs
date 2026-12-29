using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using SwedishIdentityNumbers.Serialization;

namespace SwedishIdentityNumbers;

/// <summary>
/// A Swedish identity number (identitetsbeteckning): a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or
/// an <see cref="Organisationsnummer"/>.
/// </summary>
/// <remarks>
/// <para>
/// An instance always holds a valid number. It is obtained from the static methods <c>Parse</c>, <c>TryParse</c> and
/// <c>Analyze</c>. They exist on this type, where they accept every kind of number, and on each of the more specific
/// types, where they accept only that kind. Instances are immutable and are compared by value.
/// </para>
/// <para>
/// Valid means correctly formed. Whether a number has been assigned to anyone is only known to the authority that
/// assigns it.
/// </para>
/// <para>
/// <b>Accepted formats.</b> White space before and after the number is ignored. Apart from that, the text must be
/// written in exactly one of these ways, with the digits 0 to 9:
/// </para>
/// <list type="bullet">
/// <item><description>
/// Twelve digits: <c>196408233234</c>. An organisationsnummer then has the prefix 16: <c>162021005448</c>.
/// </description></item>
/// <item><description>
/// Twelve digits with a hyphen before the last four: <c>19640823-3234</c>, <c>16202100-5448</c>.
/// </description></item>
/// <item><description>
/// Ten digits: <c>6408233234</c>, <c>2021005448</c>.
/// </description></item>
/// <item><description>
/// Ten digits with a hyphen before the last four: <c>640823-3234</c>, <c>202100-5448</c>. A personnummer or
/// samordningsnummer can have a plus sign instead of the hyphen: <c>640823+3234</c>.
/// </description></item>
/// </list>
/// <para>
/// <b>The century of a ten-digit number.</b> A personnummer or samordningsnummer written with ten digits does not tell
/// which century the person was born in. It is therefore read as of a reference date, which is today's date in the
/// local time zone unless another date is given. With a hyphen or without a separator, the date of birth is the latest
/// one that fits the digits and is not after the reference date. A plus sign means that the person turns 100 in the
/// reference year or is older, so the year of birth is the latest one that fits the digits and is at least a hundred
/// years before the reference year. Twelve-digit numbers need no such interpretation and are the form to store.
/// </para>
/// <para>
/// <b>Format strings.</b> In an interpolated string or a composite format string, <c>12</c> gives
/// <see cref="SwedishIdentityNumberFormat.TwelveDigits"/>, <c>12-</c> gives
/// <see cref="SwedishIdentityNumberFormat.TwelveDigitsWithSeparator"/>, <c>10</c> gives
/// <see cref="SwedishIdentityNumberFormat.TenDigits"/> and <c>10-</c> gives
/// <see cref="SwedishIdentityNumberFormat.TenDigitsWithSeparator"/>. <c>G</c> or no format string gives the same text as
/// <see cref="ToString()"/>.
/// </para>
/// <para>
/// <b>Personal data.</b> The number of a person is personal data. The library never puts a number, or a text that was
/// supposed to be one, in an exception message.
/// </para>
/// </remarks>
[JsonConverter(typeof(SwedishIdentityNumberJsonConverter<SwedishIdentityNumber>))]
[TypeConverter(typeof(SwedishIdentityNumberTypeConverter<SwedishIdentityNumber>))]
[SuppressMessage(
    "Design",
    "CA1036:Override methods on comparable types",
    Justification = "Numbers can be sorted, but one identity number is not less than another in any meaningful way.")]
public abstract partial class SwedishIdentityNumber
    : IEquatable<SwedishIdentityNumber>, IComparable<SwedishIdentityNumber>, IComparable
{
    private readonly long _twelveDigits;

    private protected SwedishIdentityNumber(long twelveDigits) => _twelveDigits = twelveDigits;

    /// <summary>Gets the check digit (kontrollsiffra), which is the last digit of the number.</summary>
    public int CheckDigit => (int)(_twelveDigits % 10);

    /// <summary>
    /// Gets the number as an integer with twelve digits. That is the whole state of an identity number: every property
    /// is worked out from it.
    /// </summary>
    private protected long TwelveDigits => _twelveDigits;

    /// <summary>Determines whether two numbers are the same number.</summary>
    /// <param name="left">The first number.</param>
    /// <param name="right">The second number.</param>
    /// <returns><see langword="true"/> if the numbers are the same, or both are <see langword="null"/>; otherwise <see langword="false"/>.</returns>
    public static bool operator ==(SwedishIdentityNumber? left, SwedishIdentityNumber? right) =>
        left is null ? right is null : left.Equals(right);

    /// <summary>Determines whether two numbers are different numbers.</summary>
    /// <param name="left">The first number.</param>
    /// <param name="right">The second number.</param>
    /// <returns><see langword="true"/> if the numbers are different, or only one is <see langword="null"/>; otherwise <see langword="false"/>.</returns>
    public static bool operator !=(SwedishIdentityNumber? left, SwedishIdentityNumber? right) => !(left == right);

    /// <summary>Determines whether this number is the same number as another.</summary>
    /// <param name="other">The number to compare with.</param>
    /// <returns><see langword="true"/> if the numbers are the same; otherwise <see langword="false"/>.</returns>
    public bool Equals(SwedishIdentityNumber? other) => other is not null && _twelveDigits == other._twelveDigits;

    /// <summary>Determines whether an object is an identity number and the same number as this.</summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true"/> if <paramref name="obj"/> is the same number; otherwise <see langword="false"/>.</returns>
    public sealed override bool Equals(object? obj) => Equals(obj as SwedishIdentityNumber);

    /// <summary>Returns a hash code that is the same for numbers that are the same.</summary>
    /// <returns>The hash code.</returns>
    public sealed override int GetHashCode() => _twelveDigits.GetHashCode();

    /// <summary>
    /// Compares this number with another for sorting, by their twelve-digit forms. Every organisationsnummer therefore
    /// comes before every personnummer and samordningsnummer, which in turn come in the order of their dates of birth.
    /// </summary>
    /// <param name="other">The number to compare with.</param>
    /// <returns>
    /// A negative number if this number comes before <paramref name="other"/>, zero if they are the same and a positive
    /// number if this number comes after <paramref name="other"/> or <paramref name="other"/> is <see langword="null"/>.
    /// </returns>
    public int CompareTo(SwedishIdentityNumber? other) =>
        other is null ? 1 : _twelveDigits.CompareTo(other._twelveDigits);

    int IComparable.CompareTo(object? obj) => obj switch
    {
        null => 1,
        SwedishIdentityNumber other => CompareTo(other),
        _ => throw new ArgumentException($"The object must be a {nameof(SwedishIdentityNumber)}.", nameof(obj)),
    };
}
