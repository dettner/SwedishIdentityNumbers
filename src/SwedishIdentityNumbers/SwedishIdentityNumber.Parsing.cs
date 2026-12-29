using System.Diagnostics.CodeAnalysis;
using SwedishIdentityNumbers.Parsing;

namespace SwedishIdentityNumbers;

public abstract partial class SwedishIdentityNumber : ISpanParsable<SwedishIdentityNumber>
{
    private const IdentityNumberKinds AcceptedKinds = IdentityNumberKinds.Any;

    /// <summary>Parses a Swedish identity number of any kind.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The number: a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or an <see cref="Organisationsnummer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid Swedish identity number of any kind. The message tells why, without repeating the text.
    /// </exception>
    public static SwedishIdentityNumber Parse(string s) =>
        IdentityNumberParser.Parse<SwedishIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns>The number: a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or an <see cref="Organisationsnummer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid Swedish identity number of any kind. The message tells why, without repeating the text.
    /// </exception>
    public static SwedishIdentityNumber Parse(string s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<SwedishIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Parses a Swedish identity number of any kind.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The number: a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or an <see cref="Organisationsnummer"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid Swedish identity number of any kind. The message tells why, without repeating the text.
    /// </exception>
    public static SwedishIdentityNumber Parse(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Parse<SwedishIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns>The number: a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or an <see cref="Organisationsnummer"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid Swedish identity number of any kind. The message tells why, without repeating the text.
    /// </exception>
    public static SwedishIdentityNumber Parse(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<SwedishIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Tries to parse a Swedish identity number of any kind.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, [NotNullWhen(true)] out SwedishIdentityNumber? result) =>
        TryParse(s.AsSpan(), out result);

    /// <summary>Tries to parse a Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, DateOnly referenceDate, [NotNullWhen(true)] out SwedishIdentityNumber? result) =>
        TryParse(s.AsSpan(), referenceDate, out result);

    /// <summary>Tries to parse a Swedish identity number of any kind.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, [NotNullWhen(true)] out SwedishIdentityNumber? result)
    {
        result = IdentityNumberParser.TryParse<SwedishIdentityNumber>(s, referenceDate: null, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Tries to parse a Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, DateOnly referenceDate, [NotNullWhen(true)] out SwedishIdentityNumber? result)
    {
        result = IdentityNumberParser.TryParse<SwedishIdentityNumber>(s, referenceDate, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Determines whether a text is a valid Swedish identity number of any kind.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool IsValid([NotNullWhen(true)] string? s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool IsValid([NotNullWhen(true)] string? s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Determines whether a text is a valid Swedish identity number of any kind.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(ReadOnlySpan<char> s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid Swedish identity number of any kind, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid Swedish identity number of any kind; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid Swedish identity number of any kind and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// </returns>
    public static SwedishIdentityNumberAnalysis<SwedishIdentityNumber> Analyze(string? s) =>
        IdentityNumberParser.Analyze<SwedishIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid Swedish identity number of any kind and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// </returns>
    public static SwedishIdentityNumberAnalysis<SwedishIdentityNumber> Analyze(string? s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<SwedishIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid Swedish identity number of any kind and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// </returns>
    public static SwedishIdentityNumberAnalysis<SwedishIdentityNumber> Analyze(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Analyze<SwedishIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid Swedish identity number of any kind and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit personnummer or samordningsnummer is read: the date of birth is the latest one
    /// that fits the digits and is not after this date. Twelve-digit numbers and organisationsnummer are read the same
    /// whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// </returns>
    public static SwedishIdentityNumberAnalysis<SwedishIdentityNumber> Analyze(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<SwedishIdentityNumber>(s, referenceDate, AcceptedKinds);

    static SwedishIdentityNumber IParsable<SwedishIdentityNumber>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<SwedishIdentityNumber>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out SwedishIdentityNumber result) =>
        TryParse(s, out result);

    static SwedishIdentityNumber ISpanParsable<SwedishIdentityNumber>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<SwedishIdentityNumber>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out SwedishIdentityNumber result) =>
        TryParse(s, out result);
}
