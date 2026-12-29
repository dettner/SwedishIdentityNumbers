using System.Diagnostics.CodeAnalysis;
using SwedishIdentityNumbers.Parsing;

namespace SwedishIdentityNumbers;

public abstract partial class IndividualIdentityNumber : ISpanParsable<IndividualIdentityNumber>
{
    private const IdentityNumberKinds AcceptedKinds = IdentityNumberKinds.Individual;

    /// <summary>Parses a personnummer or a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The number: a <see cref="Personnummer"/> or a <see cref="Samordningsnummer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid personnummer or samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new IndividualIdentityNumber Parse(string s) =>
        IdentityNumberParser.Parse<IndividualIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a personnummer or a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>The number: a <see cref="Personnummer"/> or a <see cref="Samordningsnummer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid personnummer or samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new IndividualIdentityNumber Parse(string s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<IndividualIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Parses a personnummer or a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The number: a <see cref="Personnummer"/> or a <see cref="Samordningsnummer"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid personnummer or samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new IndividualIdentityNumber Parse(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Parse<IndividualIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses a personnummer or a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>The number: a <see cref="Personnummer"/> or a <see cref="Samordningsnummer"/>.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid personnummer or samordningsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new IndividualIdentityNumber Parse(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<IndividualIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Tries to parse a personnummer or a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, [NotNullWhen(true)] out IndividualIdentityNumber? result) =>
        TryParse(s.AsSpan(), out result);

    /// <summary>Tries to parse a personnummer or a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, DateOnly referenceDate, [NotNullWhen(true)] out IndividualIdentityNumber? result) =>
        TryParse(s.AsSpan(), referenceDate, out result);

    /// <summary>Tries to parse a personnummer or a samordningsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, [NotNullWhen(true)] out IndividualIdentityNumber? result)
    {
        result = IdentityNumberParser.TryParse<IndividualIdentityNumber>(s, referenceDate: null, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Tries to parse a personnummer or a samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <param name="result">The number, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, DateOnly referenceDate, [NotNullWhen(true)] out IndividualIdentityNumber? result)
    {
        result = IdentityNumberParser.TryParse<IndividualIdentityNumber>(s, referenceDate, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Determines whether a text is a valid personnummer or samordningsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid personnummer or samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Determines whether a text is a valid personnummer or samordningsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid personnummer or samordningsnummer, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid personnummer or samordningsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid personnummer or samordningsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<IndividualIdentityNumber> Analyze(string? s) =>
        IdentityNumberParser.Analyze<IndividualIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid personnummer or samordningsnummer and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<IndividualIdentityNumber> Analyze(string? s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<IndividualIdentityNumber>(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid personnummer or samordningsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<IndividualIdentityNumber> Analyze(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Analyze<IndividualIdentityNumber>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid personnummer or samordningsnummer and, if it is not, why, reading a ten-digit number as of the given date.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// The date as of which a ten-digit number is read: the date of birth is the latest one that fits the digits and is
    /// not after this date. A twelve-digit number is read the same whatever the date.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<IndividualIdentityNumber> Analyze(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<IndividualIdentityNumber>(s, referenceDate, AcceptedKinds);

    static IndividualIdentityNumber IParsable<IndividualIdentityNumber>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<IndividualIdentityNumber>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out IndividualIdentityNumber result) =>
        TryParse(s, out result);

    static IndividualIdentityNumber ISpanParsable<IndividualIdentityNumber>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<IndividualIdentityNumber>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out IndividualIdentityNumber result) =>
        TryParse(s, out result);
}
