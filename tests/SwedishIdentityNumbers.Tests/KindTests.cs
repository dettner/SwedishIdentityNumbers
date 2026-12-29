using System.Reflection;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// Each type accepts its own kinds of numbers and no others, through every one of its static methods.
/// </summary>
public class KindTests
{
    private static readonly Type[] IdentityNumberTypes =
    [
        typeof(SwedishIdentityNumber),
        typeof(IndividualIdentityNumber),
        typeof(Personnummer),
        typeof(Samordningsnummer),
        typeof(Organisationsnummer),
    ];

    private static readonly string[] NamesOfMethodsThatReadText = ["Parse", "TryParse", "IsValid", "Analyze"];

    [Fact]
    public void A_personnummer_is_accepted_as_a_personnummer_an_individual_identity_number_and_an_identity_number()
    {
        const string text = TestNumbers.Personnummer;

        Assert.IsType<Personnummer>(SwedishIdentityNumber.Parse(text));
        Assert.IsType<Personnummer>(IndividualIdentityNumber.Parse(text));
        Assert.IsType<Personnummer>(Personnummer.Parse(text));
        Assert.False(Samordningsnummer.IsValid(text));
        Assert.False(Organisationsnummer.IsValid(text));
    }

    [Fact]
    public void A_samordningsnummer_is_accepted_as_a_samordningsnummer_an_individual_identity_number_and_an_identity_number()
    {
        const string text = TestNumbers.Samordningsnummer;

        Assert.IsType<Samordningsnummer>(SwedishIdentityNumber.Parse(text));
        Assert.IsType<Samordningsnummer>(IndividualIdentityNumber.Parse(text));
        Assert.IsType<Samordningsnummer>(Samordningsnummer.Parse(text));
        Assert.False(Personnummer.IsValid(text));
        Assert.False(Organisationsnummer.IsValid(text));
    }

    [Fact]
    public void An_organisationsnummer_is_accepted_as_an_organisationsnummer_and_an_identity_number()
    {
        const string text = TestNumbers.Organisationsnummer;

        Assert.IsType<Organisationsnummer>(SwedishIdentityNumber.Parse(text));
        Assert.IsType<Organisationsnummer>(Organisationsnummer.Parse(text));
        Assert.False(IndividualIdentityNumber.IsValid(text));
        Assert.False(Personnummer.IsValid(text));
        Assert.False(Samordningsnummer.IsValid(text));
    }

    [Fact]
    public void A_number_of_another_kind_is_turned_down_by_every_method()
    {
        const string text = TestNumbers.Organisationsnummer;

        Assert.False(Personnummer.IsValid(text));
        Assert.False(Personnummer.IsValid(text.AsSpan()));
        Assert.False(Personnummer.IsValid(text, TestNumbers.ReferenceDate));
        Assert.False(Personnummer.IsValid(text.AsSpan(), TestNumbers.ReferenceDate));

        Assert.False(Personnummer.TryParse(text, out Personnummer? fromString));
        Assert.False(Personnummer.TryParse(text.AsSpan(), out Personnummer? fromSpan));
        Assert.False(Personnummer.TryParse(text, TestNumbers.ReferenceDate, out Personnummer? fromStringAsOfDate));
        Assert.False(Personnummer.TryParse(text.AsSpan(), TestNumbers.ReferenceDate, out Personnummer? fromSpanAsOfDate));
        Assert.Null(fromString);
        Assert.Null(fromSpan);
        Assert.Null(fromStringAsOfDate);
        Assert.Null(fromSpanAsOfDate);

        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, Personnummer.Analyze(text).Error);
        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, Personnummer.Analyze(text.AsSpan()).Error);
        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, Personnummer.Analyze(text, TestNumbers.ReferenceDate).Error);
        Assert.Equal(SwedishIdentityNumberError.UnexpectedKind, Personnummer.Analyze(text.AsSpan(), TestNumbers.ReferenceDate).Error);

        Assert.Throws<FormatException>(() => Personnummer.Parse(text));
        Assert.Throws<FormatException>(() => Personnummer.Parse(text.AsSpan()));
        Assert.Throws<FormatException>(() => Personnummer.Parse(text, TestNumbers.ReferenceDate));
        Assert.Throws<FormatException>(() => Personnummer.Parse(text.AsSpan(), TestNumbers.ReferenceDate));
    }

    [Theory]
    [InlineData("", "The value is not a valid Swedish identity number. It is empty.")]
    [InlineData("640823 3234", "The value is not a valid Swedish identity number. It must be ten or twelve digits, optionally with a separator before the last four.")]
    [InlineData("17640823-3234", "The value is not a valid Swedish identity number. The century is not valid.")]
    [InlineData("19640230-3234", "The value is not a valid Swedish identity number. The date of birth is not valid.")]
    [InlineData("19640823-0008", "The value is not a valid Swedish identity number. The birth number 000 is not used.")]
    [InlineData("19701063-0007", "The value is not a valid Swedish identity number. The individual number 000 is not used.")]
    [InlineData("402100-5444", "The value is not a valid Swedish identity number. The group number is not used.")]
    [InlineData("19640823-3235", "The value is not a valid Swedish identity number. The check digit is not correct.")]
    public void The_exception_says_what_is_wrong(string text, string expectedMessage)
    {
        FormatException exception = Assert.Throws<FormatException>(() => SwedishIdentityNumber.Parse(text));

        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public void The_exception_says_which_kind_was_expected_and_which_kind_it_was()
    {
        Assert.Equal(
            "The value is not a valid personnummer. It is an organisationsnummer.",
            Assert.Throws<FormatException>(() => Personnummer.Parse(TestNumbers.Organisationsnummer)).Message);
        Assert.Equal(
            "The value is not a valid samordningsnummer. It is a personnummer.",
            Assert.Throws<FormatException>(() => Samordningsnummer.Parse(TestNumbers.Personnummer)).Message);
        Assert.Equal(
            "The value is not a valid organisationsnummer. It is a samordningsnummer.",
            Assert.Throws<FormatException>(() => Organisationsnummer.Parse(TestNumbers.Samordningsnummer)).Message);
        Assert.Equal(
            "The value is not a valid personnummer or samordningsnummer. It is an organisationsnummer.",
            Assert.Throws<FormatException>(() => IndividualIdentityNumber.Parse(TestNumbers.Organisationsnummer)).Message);
    }

    [Theory]
    [InlineData("19640823-3235")]
    [InlineData("19640230-3234")]
    [InlineData("1964-08-23-3234")]
    [InlineData("202100-5448")]
    [InlineData("my number is 196408233234")]
    public void The_exception_never_repeats_the_text(string text)
    {
        // An identity number is personal data, and exception messages end up in logs.
        FormatException exception = Assert.Throws<FormatException>(() => Samordningsnummer.Parse(text));

        Assert.DoesNotMatch(@"\d{4}", exception.Message);
        Assert.DoesNotContain(text, exception.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// C# lets a static method of a base class be called through a derived class. If <see cref="Personnummer"/> did not
    /// declare, say, IsValid itself, then Personnummer.IsValid would silently be the method of the base class, which
    /// accepts every kind of number. So every type must declare the whole set.
    /// </summary>
    [Fact]
    public void Every_type_declares_the_same_methods_for_reading_text_so_that_none_is_inherited_from_a_less_strict_type()
    {
        string[] expected = SignaturesOfMethodsThatReadText(typeof(SwedishIdentityNumber));

        Assert.Equal(16, expected.Length);
        Assert.All(IdentityNumberTypes, type => Assert.Equal(expected, SignaturesOfMethodsThatReadText(type)));
    }

    [Fact]
    public void The_types_that_can_be_derived_from_have_no_other_static_methods_that_could_be_inherited()
    {
        Type[] baseTypes = [typeof(SwedishIdentityNumber), typeof(IndividualIdentityNumber)];

        Assert.All(baseTypes, type => Assert.All(
            DeclaredPublicStaticMethods(type),
            method => Assert.Contains(method.Name, NamesOfMethodsThatReadText)));
    }

    private static string[] SignaturesOfMethodsThatReadText(Type type) =>
    [
        .. DeclaredPublicStaticMethods(type)
            .Where(method => NamesOfMethodsThatReadText.Contains(method.Name))
            .Select(method => $"{NameOf(method.ReturnType)} {method.Name}({string.Join(", ", method.GetParameters().Select(parameter => NameOf(parameter.ParameterType)))})")
            .Order(StringComparer.Ordinal),
    ];

    private static IEnumerable<MethodInfo> DeclaredPublicStaticMethods(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName);

    /// <summary>Names a type, with every identity number type called Self so that the types can be compared.</summary>
    private static string NameOf(Type type) =>
        type.IsByRef ? NameOf(type.GetElementType()!) + "&"
        : IdentityNumberTypes.Contains(type) ? "Self"
        : type.Name;
}
