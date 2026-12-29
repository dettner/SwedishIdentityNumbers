using System.Text.Json;
using System.Text.Json.Serialization;

namespace SwedishIdentityNumbers.Tests;

/// <summary>
/// The identity number types work with System.Text.Json as they are: nothing has to be registered.
/// </summary>
public class JsonTests
{
    private const string RegistrationJson =
        """{"Person":"196408233234","Contact":"197010632391","Party":"2021005448","Employer":"2021005448","Previous":null}""";

    private static readonly Registration TheRegistration = new(
        Person: Personnummer.Parse(TestNumbers.Personnummer),
        Contact: Samordningsnummer.Parse(TestNumbers.Samordningsnummer),
        Party: Organisationsnummer.Parse(TestNumbers.Organisationsnummer),
        Employer: Organisationsnummer.Parse(TestNumbers.Organisationsnummer),
        Previous: null);

    [Fact]
    public void A_number_is_written_as_a_string_in_the_form_to_store()
    {
        Assert.Equal(RegistrationJson, JsonSerializer.Serialize(TheRegistration));
    }

    [Fact]
    public void A_number_is_read_from_a_string_as_the_kind_it_is()
    {
        Registration? registration = JsonSerializer.Deserialize<Registration>(RegistrationJson);

        Assert.NotNull(registration);
        Assert.Equal(TheRegistration, registration);
        Assert.IsType<Samordningsnummer>(registration.Contact);
        Assert.IsType<Organisationsnummer>(registration.Party);
        Assert.Null(registration.Previous);
    }

    [Theory]
    [InlineData("\"196408233234\"")]
    [InlineData("\"19640823-3234\"")]
    [InlineData("\" 19640823-3234 \"")]
    [InlineData("\"\\u0031\\u0039640823-3234\"")] // The first two digits written as escape sequences.
    public void A_number_is_read_in_any_accepted_format(string json)
    {
        Assert.Equal(Personnummer.Parse(TestNumbers.Personnummer), JsonSerializer.Deserialize<Personnummer>(json));
    }

    [Fact]
    public void Null_is_read_as_null()
    {
        Assert.Null(JsonSerializer.Deserialize<Personnummer>("null"));
        Assert.Null(JsonSerializer.Deserialize<SwedishIdentityNumber>("null"));
    }

    [Theory]
    [InlineData("\"19640823-3235\"")] // The wrong check digit.
    [InlineData("\"2021005448\"")] // A valid number, but an organisationsnummer.
    [InlineData("\"\"")]
    [InlineData("196408233234")] // A JSON number, not a string.
    [InlineData("true")]
    [InlineData("{}")]
    [InlineData("[\"196408233234\"]")]
    public void Anything_but_a_valid_number_of_the_right_kind_in_a_string_throws_and_is_not_repeated(string json)
    {
        JsonException exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Personnummer>(json));

        Assert.DoesNotMatch(@"\d{4}", exception.Message);
    }

    [Fact]
    public void A_number_can_be_the_key_of_a_dictionary()
    {
        Dictionary<SwedishIdentityNumber, string> names = new()
        {
            [Personnummer.Parse(TestNumbers.Personnummer)] = "example",
            [Organisationsnummer.Parse(TestNumbers.Organisationsnummer)] = "Skatteverket",
        };

        string json = JsonSerializer.Serialize(names);
        Dictionary<SwedishIdentityNumber, string>? readBack = JsonSerializer.Deserialize<Dictionary<SwedishIdentityNumber, string>>(json);

        Assert.Equal("""{"196408233234":"example","2021005448":"Skatteverket"}""", json);
        Assert.Equal(names, readBack);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<Personnummer, string>>(json));
    }

    [Fact]
    public void The_types_work_with_source_generation_too()
    {
        string json = JsonSerializer.Serialize(TheRegistration, RegistrationJsonContext.Default.Registration);
        Registration? readBack = JsonSerializer.Deserialize(json, RegistrationJsonContext.Default.Registration);

        Assert.Equal(RegistrationJson, json);
        Assert.Equal(TheRegistration, readBack);
    }
}

internal sealed record Registration(
    Personnummer Person,
    IndividualIdentityNumber Contact,
    SwedishIdentityNumber Party,
    Organisationsnummer Employer,
    Samordningsnummer? Previous);

[JsonSerializable(typeof(Registration))]
internal sealed partial class RegistrationJsonContext : JsonSerializerContext;
