namespace SwedishIdentityNumbers;

/// <summary>
/// The Luhn algorithm, in Sweden known as the modulus 10 method (10-modulmetoden) with the weights 2 and 1.
/// It produces the check digit of Swedish identity numbers, and of many other numbers such as payment card numbers.
/// </summary>
/// <remarks>
/// Counted from the right, every second digit is doubled, starting with the digit next to the check digit. The digits of
/// the products are then added together with the digits that were not doubled. The check digit is what must be added to
/// that sum to reach a multiple of ten.
/// </remarks>
public static class Luhn
{
    private const int MinimumLengthWithCheckDigit = 2;

    /// <summary>Computes the check digit that belongs after the given digits.</summary>
    /// <param name="digits">The digits without a check digit, for example the first nine of the ten digits of a personnummer.</param>
    /// <returns>The check digit, from 0 to 9.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="digits"/> is empty or holds other characters than the digits 0 to 9.
    /// </exception>
    public static int ComputeCheckDigit(ReadOnlySpan<char> digits)
    {
        if (digits.IsEmpty)
        {
            throw new ArgumentException("At least one digit is required.", nameof(digits));
        }

        if (!TryComputeSum(digits, isRightmostDoubled: true, out int sum))
        {
            throw new ArgumentException("Only the digits 0 to 9 are allowed.", nameof(digits));
        }

        return CheckDigitFor(sum);
    }

    /// <summary>Determines whether the last of the given digits is the correct check digit for the others.</summary>
    /// <param name="digits">The digits including the check digit.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="digits"/> consists of at least two of the digits 0 to 9 and the last one
    /// is the correct check digit; otherwise <see langword="false"/>.
    /// </returns>
    public static bool IsValid(ReadOnlySpan<char> digits) =>
        digits.Length >= MinimumLengthWithCheckDigit
        && TryComputeSum(digits, isRightmostDoubled: false, out int sum)
        && sum == 0;

    /// <summary>Computes the check digit that belongs after the digits of a non-negative number.</summary>
    internal static int ComputeCheckDigit(long digits)
    {
        int sum = 0;
        bool isDoubled = true;
        for (long remaining = digits; remaining > 0; remaining /= 10)
        {
            sum = Add(sum, (int)(remaining % 10), isDoubled);
            isDoubled = !isDoubled;
        }

        return CheckDigitFor(sum);
    }

    /// <summary>
    /// Adds up the weighted digits from the right. The sum is kept modulo 10, which is all that matters and cannot overflow.
    /// </summary>
    private static bool TryComputeSum(ReadOnlySpan<char> digits, bool isRightmostDoubled, out int sum)
    {
        sum = 0;
        bool isDoubled = isRightmostDoubled;
        for (int index = digits.Length - 1; index >= 0; index--)
        {
            if (!char.IsAsciiDigit(digits[index]))
            {
                return false;
            }

            sum = Add(sum, digits[index] - '0', isDoubled);
            isDoubled = !isDoubled;
        }

        return true;
    }

    private static int Add(int sum, int digit, bool isDoubled)
    {
        // The digits of a doubled digit add up to the product minus nine when the product has two digits: 7 * 2 = 14, and 1 + 4 = 5.
        int term = isDoubled ? digit * 2 : digit;
        return (sum + (term > 9 ? term - 9 : term)) % 10;
    }

    private static int CheckDigitFor(int sum) => (10 - sum) % 10;
}
