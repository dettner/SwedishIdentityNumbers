using System.Diagnostics.CodeAnalysis;

namespace SwedishIdentityNumbers;

/// <summary>
/// The outcome of examining a text that is supposed to be a Swedish identity number: either the number, or the reason
/// the text is not valid.
/// </summary>
/// <typeparam name="TNumber">
/// The type of number that was asked for: <see cref="SwedishIdentityNumber"/> for a number of any kind, or one of the
/// more specific types.
/// </typeparam>
/// <remarks>
/// An analysis is obtained from an <c>Analyze</c> method, for example <see cref="Personnummer.Analyze(string?)"/>.
/// </remarks>
public sealed class SwedishIdentityNumberAnalysis<TNumber>
    where TNumber : SwedishIdentityNumber
{
    internal SwedishIdentityNumberAnalysis(SwedishIdentityNumberError error, TNumber? number, int? expectedCheckDigit)
    {
        Error = error;
        Number = number;
        ExpectedCheckDigit = expectedCheckDigit;
    }

    /// <summary>
    /// Gets a value indicating whether the text is a valid number of the kind that was asked for.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Number))]
    public bool IsValid => Error == SwedishIdentityNumberError.None;

    /// <summary>
    /// Gets the reason the text is not valid, or <see cref="SwedishIdentityNumberError.None"/> when it is valid.
    /// </summary>
    public SwedishIdentityNumberError Error { get; }

    /// <summary>
    /// Gets the number, or <see langword="null"/> when the text is not valid. When a number of any kind was asked for,
    /// its type tells which kind it is: a <see cref="Personnummer"/>, a <see cref="Samordningsnummer"/> or an
    /// <see cref="Organisationsnummer"/>.
    /// </summary>
    public TNumber? Number { get; }

    /// <summary>
    /// Gets the check digit that follows from the first nine of the ten digits, or <see langword="null"/> when the text is
    /// empty or not in an accepted format.
    /// </summary>
    /// <remarks>
    /// When <see cref="Error"/> is <see cref="SwedishIdentityNumberError.InvalidCheckDigit"/>, this is the digit that would
    /// have made the number valid. That does not mean that it is the number that was intended: the mistake can just as
    /// well be in one of the other digits.
    /// </remarks>
    public int? ExpectedCheckDigit { get; }
}
