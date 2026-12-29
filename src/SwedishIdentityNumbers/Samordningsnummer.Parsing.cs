using System.Diagnostics.CodeAnalysis;
using SwedishIdentityNumbers.Parsing;

namespace SwedishIdentityNumbers;

public sealed partial class Samordningsnummer : ISpanParsable<Samordningsnummer>
{
    private const IdentityNumberKinds AcceptedKinds = IdentityNumberKinds.Samordningsnummer;

    /// <summary>Parses a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The samordningsnummer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Samordningsnummer Parse(string s) =>
        IdentityNumberParser.Parse<Samordningsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>The samordningsnummer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Samordningsnummer Parse(string s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<Samordningsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Parses a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The samordningsnummer.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Samordningsnummer Parse(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Parse<Samordningsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>The samordningsnummer.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Samordningsnummer Parse(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<Samordningsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Tries to parse a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The samordningsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, [NotNullWhen(true)] out Samordningsnummer? result) =>
        TryParse(s.AsSpan(), out result);

    /// <summary>Tries to parse a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <param name="result">The samordningsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, DateOnly referenceDate, [NotNullWhen(true)] out Samordningsnummer? result) =>
        TryParse(s.AsSpan(), referenceDate, out result);

    /// <summary>Tries to parse a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The samordningsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, [NotNullWhen(true)] out Samordningsnummer? result)
    {
        result = IdentityNumberParser.TryParse<Samordningsnummer>(s, referenceDate: null, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Tries to parse a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <param name="result">The samordningsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, DateOnly referenceDate, [NotNullWhen(true)] out Samordningsnummer? result)
    {
        result = IdentityNumberParser.TryParse<Samordningsnummer>(s, referenceDate, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Determines whether a text is a valid samordningsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Determines whether a text is a valid samordningsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid samordningsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Samordningsnummer> Analyze(string? s) =>
        IdentityNumberParser.Analyze<Samordningsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid samordningsnummer and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Samordningsnummer> Analyze(string? s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<Samordningsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid samordningsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Samordningsnummer> Analyze(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Analyze<Samordningsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid samordningsnummer and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Samordningsnummer> Analyze(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<Samordningsnummer>(s, referenceDate, AcceptedKinds);

    static Samordningsnummer IParsable<Samordningsnummer>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Samordningsnummer>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Samordningsnummer result) =>
        TryParse(s, out result);

    static Samordningsnummer ISpanParsable<Samordningsnummer>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<Samordningsnummer>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Samordningsnummer result) =>
        TryParse(s, out result);
}
