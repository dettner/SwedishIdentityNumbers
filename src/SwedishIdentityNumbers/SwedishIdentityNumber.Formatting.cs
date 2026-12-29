using System.Diagnostics;

namespace SwedishIdentityNumbers;

public abstract partial class SwedishIdentityNumber : ISpanFormattable
{
    /// <summary>Twelve digits and a separator.</summary>
    private const int MaxFormattedLength = 13;

    private const int DigitsAfterSeparator = 4;

    /// <summary>Gets the format of <see cref="ToString()"/>: the shortest one that tells everything about the number.</summary>
    private protected abstract SwedishIdentityNumberFormat DefaultFormat { get; }

    /// <summary>
    /// Returns the number in the form to store: twelve digits for a personnummer or samordningsnummer, for example
    /// <c>196408233234</c>, and ten digits for an organisationsnummer, for example <c>2021005448</c>.
    /// </summary>
    /// <returns>The number as digits only.</returns>
    public sealed override string ToString() => Format(DefaultFormat, referenceDate: null);

    /// <summary>Returns the number in the given format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The formatted number.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="format"/> is not a defined format.</exception>
    /// <remarks>
    /// <see cref="SwedishIdentityNumberFormat.TenDigitsWithSeparator"/> uses today's date in the local time zone to
    /// choose between a hyphen and a plus sign.
    /// </remarks>
    public string ToString(SwedishIdentityNumberFormat format) => Format(format, referenceDate: null);

    /// <summary>Returns the number in the given format, as it is written on the given date.</summary>
    /// <param name="format">The format.</param>
    /// <param name="referenceDate">
    /// The date that decides the separator of <see cref="SwedishIdentityNumberFormat.TenDigitsWithSeparator"/>: a plus
    /// sign from the year the person turns 100. It is not used for the other formats, nor for an organisationsnummer.
    /// </param>
    /// <returns>The formatted number.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="format"/> is not a defined format.</exception>
    public string ToString(SwedishIdentityNumberFormat format, DateOnly referenceDate) => Format(format, referenceDate);

    /// <summary>Tries to write the number in the given format to a span of characters, without allocating memory.</summary>
    /// <param name="destination">The span to write to. No format is longer than 13 characters.</param>
    /// <param name="charsWritten">The number of characters written, or zero if <paramref name="destination"/> is too short.</param>
    /// <param name="format">The format.</param>
    /// <returns><see langword="true"/> if the number was written; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="format"/> is not a defined format.</exception>
    /// <remarks>
    /// <see cref="SwedishIdentityNumberFormat.TenDigitsWithSeparator"/> uses today's date in the local time zone to
    /// choose between a hyphen and a plus sign.
    /// </remarks>
    public bool TryFormat(Span<char> destination, out int charsWritten, SwedishIdentityNumberFormat format) =>
        TryFormatCore(destination, out charsWritten, format, referenceDate: null);

    /// <summary>
    /// Tries to write the number in the given format, as it is written on the given date, to a span of characters,
    /// without allocating memory.
    /// </summary>
    /// <param name="destination">The span to write to. No format is longer than 13 characters.</param>
    /// <param name="charsWritten">The number of characters written, or zero if <paramref name="destination"/> is too short.</param>
    /// <param name="format">The format.</param>
    /// <param name="referenceDate">
    /// The date that decides the separator of <see cref="SwedishIdentityNumberFormat.TenDigitsWithSeparator"/>: a plus
    /// sign from the year the person turns 100. It is not used for the other formats, nor for an organisationsnummer.
    /// </param>
    /// <returns><see langword="true"/> if the number was written; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="format"/> is not a defined format.</exception>
    public bool TryFormat(Span<char> destination, out int charsWritten, SwedishIdentityNumberFormat format, DateOnly referenceDate) =>
        TryFormatCore(destination, out charsWritten, format, referenceDate);

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) =>
        Format(ParseFormat(format), referenceDate: null);

    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormatCore(destination, out charsWritten, ParseFormat(format), referenceDate: null);

    /// <summary>
    /// Chooses the separator of the ten-digit form as of the given date, or as of today when no date is given.
    /// </summary>
    private protected abstract char GetTenDigitSeparator(DateOnly? referenceDate);

    private SwedishIdentityNumberFormat ParseFormat(ReadOnlySpan<char> format) => format switch
    {
        "" or "G" or "g" => DefaultFormat,
        "12" => SwedishIdentityNumberFormat.TwelveDigits,
        "12-" => SwedishIdentityNumberFormat.TwelveDigitsWithSeparator,
        "10" => SwedishIdentityNumberFormat.TenDigits,
        "10-" => SwedishIdentityNumberFormat.TenDigitsWithSeparator,
        _ => throw new FormatException("The format string is not supported. Use \"G\", \"12\", \"12-\", \"10\" or \"10-\"."),
    };

    private string Format(SwedishIdentityNumberFormat format, DateOnly? referenceDate)
    {
        Span<char> buffer = stackalloc char[MaxFormattedLength];
        bool isFormatted = TryFormatCore(buffer, out int charsWritten, format, referenceDate);
        Debug.Assert(isFormatted, "The buffer holds the longest format.");
        return new string(buffer[..charsWritten]);
    }

    private bool TryFormatCore(Span<char> destination, out int charsWritten, SwedishIdentityNumberFormat format, DateOnly? referenceDate)
    {
        (int digitCount, bool hasSeparator) = format switch
        {
            SwedishIdentityNumberFormat.TwelveDigits => (12, false),
            SwedishIdentityNumberFormat.TwelveDigitsWithSeparator => (12, true),
            SwedishIdentityNumberFormat.TenDigits => (10, false),
            SwedishIdentityNumberFormat.TenDigitsWithSeparator => (10, true),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "The format is not defined."),
        };

        int length = hasSeparator ? digitCount + 1 : digitCount;
        if (destination.Length < length)
        {
            charsWritten = 0;
            return false;
        }

        // The digits are written from the right. Only as many as the format has are written, so the ten-digit forms
        // lose the two leading digits: the century, or the prefix 16 of an organisationsnummer.
        long remaining = _twelveDigits;
        int position = length;
        for (int digitsWritten = 0; digitsWritten < digitCount; digitsWritten++)
        {
            if (hasSeparator && digitsWritten == DigitsAfterSeparator)
            {
                destination[--position] = digitCount == 12 ? '-' : GetTenDigitSeparator(referenceDate);
            }

            destination[--position] = (char)('0' + (int)(remaining % 10));
            remaining /= 10;
        }

        charsWritten = length;
        return true;
    }
}
