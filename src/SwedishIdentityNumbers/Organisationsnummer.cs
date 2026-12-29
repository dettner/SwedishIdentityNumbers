using System.ComponentModel;
using System.Text.Json.Serialization;
using SwedishIdentityNumbers.Serialization;

namespace SwedishIdentityNumbers;

/// <summary>
/// A Swedish organisation number (organisationsnummer), which identifies a legal person: a company, an association,
/// a foundation, a public authority, a municipality and so on.
/// </summary>
/// <remarks>
/// <para>
/// An organisationsnummer has ten digits, of which the last is a check digit (kontrollsiffra), as laid down in the Act
/// on Identity Designations for Legal Persons (lagen 1974:174 om identitetsbeteckning för juridiska personer m.fl.).
/// The third digit is always at least 2, which sets it apart from a personnummer. Where twelve digits are required it
/// is written with the prefix 16.
/// </para>
/// <para>
/// A sole trader (enskild firma) has no organisationsnummer of its own: the owner's personnummer is used. Where the
/// number of any business is accepted, use <see cref="SwedishIdentityNumber"/>.
/// </para>
/// <para>See <see cref="SwedishIdentityNumber"/> for the accepted formats.</para>
/// </remarks>
[JsonConverter(typeof(SwedishIdentityNumberJsonConverter<Organisationsnummer>))]
[TypeConverter(typeof(SwedishIdentityNumberTypeConverter<Organisationsnummer>))]
public sealed partial class Organisationsnummer : SwedishIdentityNumber
{
    /// <summary>The two digits that stand where a personnummer has the century, when twelve digits are required.</summary>
    internal const int TwelveDigitPrefix = 16;

    internal Organisationsnummer(long twelveDigits)
        : base(twelveDigits)
    {
    }

    /// <summary>
    /// Gets the group number (gruppnummer), which is the first of the ten digits: from 1 to 9, but never 4.
    /// </summary>
    /// <remarks>
    /// The group number was once tied to the kind of organisation. Skatteverket now states that the legal form cannot be
    /// read from an organisationsnummer, so the library does not try to.
    /// </remarks>
    public int GroupNumber => (int)(TwelveDigits / 1_000_000_000 % 10);

    private protected override SwedishIdentityNumberFormat DefaultFormat => SwedishIdentityNumberFormat.TenDigits;

    private protected override char GetTenDigitSeparator(DateOnly? referenceDate) => '-';
}
