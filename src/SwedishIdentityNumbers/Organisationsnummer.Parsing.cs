using System.Diagnostics.CodeAnalysis;
using SwedishIdentityNumbers.Parsing;

namespace SwedishIdentityNumbers;

public sealed partial class Organisationsnummer : ISpanParsable<Organisationsnummer>
{
    private const IdentityNumberKinds AcceptedKinds = IdentityNumberKinds.Organisationsnummer;

    /// <summary>Parses an organisationsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The organisationsnummer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid organisationsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Organisationsnummer Parse(string s) =>
        IdentityNumberParser.Parse<Organisationsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses an organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns>The organisationsnummer.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid organisationsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Organisationsnummer Parse(string s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<Organisationsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Parses an organisationsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns>The organisationsnummer.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid organisationsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Organisationsnummer Parse(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Parse<Organisationsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Parses an organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns>The organisationsnummer.</returns>
    /// <exception cref="FormatException">
    /// <paramref name="s"/> is not a valid organisationsnummer. The message tells why, without repeating the text.
    /// </exception>
    public static new Organisationsnummer Parse(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Parse<Organisationsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Tries to parse an organisationsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The organisationsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, [NotNullWhen(true)] out Organisationsnummer? result) =>
        TryParse(s.AsSpan(), out result);

    /// <summary>Tries to parse an organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <param name="result">The organisationsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, DateOnly referenceDate, [NotNullWhen(true)] out Organisationsnummer? result) =>
        TryParse(s.AsSpan(), referenceDate, out result);

    /// <summary>Tries to parse an organisationsnummer.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="result">The organisationsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, [NotNullWhen(true)] out Organisationsnummer? result)
    {
        result = IdentityNumberParser.TryParse<Organisationsnummer>(s, referenceDate: null, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Tries to parse an organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to parse, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <param name="result">The organisationsnummer, or <see langword="null"/> if the text is not valid.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, DateOnly referenceDate, [NotNullWhen(true)] out Organisationsnummer? result)
    {
        result = IdentityNumberParser.TryParse<Organisationsnummer>(s, referenceDate, AcceptedKinds);
        return result is not null;
    }

    /// <summary>Determines whether a text is a valid organisationsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid([NotNullWhen(true)] string? s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Determines whether a text is a valid organisationsnummer.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s) =>
        IdentityNumberParser.IsValid(s, referenceDate: null, AcceptedKinds);

    /// <summary>Determines whether a text is a valid organisationsnummer. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to check, in one of the <see cref="SwedishIdentityNumber">accepted formats</see>.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns><see langword="true"/> if <paramref name="s"/> is a valid organisationsnummer; otherwise <see langword="false"/>.</returns>
    public static new bool IsValid(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.IsValid(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid organisationsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Organisationsnummer> Analyze(string? s) =>
        IdentityNumberParser.Analyze<Organisationsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid organisationsnummer and, if it is not, why. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Organisationsnummer> Analyze(string? s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<Organisationsnummer>(s, referenceDate, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid organisationsnummer and, if it is not, why.</summary>
    /// <param name="s">The text to examine.</param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Organisationsnummer> Analyze(ReadOnlySpan<char> s) =>
        IdentityNumberParser.Analyze<Organisationsnummer>(s, referenceDate: null, AcceptedKinds);

    /// <summary>Examines a text and tells whether it is a valid organisationsnummer and, if it is not, why. The reference date is not used: the method exists so that every identity number type has the same methods.</summary>
    /// <param name="s">The text to examine.</param>
    /// <param name="referenceDate">
    /// Not used. An organisationsnummer has no century to work out.
    /// </param>
    /// <returns>
    /// The outcome: the number, or the first reason the text is not valid.
    /// A valid number of another kind is reported as <see cref="SwedishIdentityNumberError.UnexpectedKind"/>.
    /// </returns>
    public static new SwedishIdentityNumberAnalysis<Organisationsnummer> Analyze(ReadOnlySpan<char> s, DateOnly referenceDate) =>
        IdentityNumberParser.Analyze<Organisationsnummer>(s, referenceDate, AcceptedKinds);

    static Organisationsnummer IParsable<Organisationsnummer>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Organisationsnummer>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Organisationsnummer result) =>
        TryParse(s, out result);

    static Organisationsnummer ISpanParsable<Organisationsnummer>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<Organisationsnummer>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Organisationsnummer result) =>
        TryParse(s, out result);
}
