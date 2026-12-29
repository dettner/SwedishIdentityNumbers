# SwedishIdentityNumbers

[![NuGet](https://img.shields.io/nuget/v/SwedishIdentityNumbers)](https://www.nuget.org/packages/SwedishIdentityNumbers)
[![CI](https://github.com/dettner/SwedishIdentityNumbers/actions/workflows/ci.yml/badge.svg)](https://github.com/dettner/SwedishIdentityNumbers/actions/workflows/ci.yml)
[![Licence: MIT](https://img.shields.io/badge/licence-MIT-blue)](https://github.com/dettner/SwedishIdentityNumbers/blob/main/LICENSE)

A .NET library that parses, validates, examines and formats Swedish identity numbers: **personnummer**,
**samordningsnummer** and **organisationsnummer**.

```csharp
using SwedishIdentityNumbers;

if (Personnummer.TryParse("19640823-3234", out Personnummer? personnummer))
{
    DateOnly dateOfBirth = personnummer.DateOfBirth;   // 23 August 1964
    LegalSex legalSex = personnummer.LegalSex;         // LegalSex.Male
    string toStore = personnummer.ToString();          // "196408233234"
}
```

- **A number is either valid or it does not exist.** A `Personnummer`, a `Samordningsnummer` and an
  `Organisationsnummer` can only be obtained from text that is valid. They are immutable and compared by value.
- **Strict.** Ten or twelve digits, with an optional separator before the last four. Nothing is cleaned up on the quiet.
- **It tells you why.** `Analyze` reports what is wrong with a text, and which check digit it should have had.
- **It knows the century.** A ten-digit number is read as of a date, and the plus sign of those who have turned 100
  is understood and written.
- **The same everywhere.** No result depends on the culture of the thread or the machine.
- **It fits in.** JSON, model binding in ASP.NET Core, `IParsable<T>`, `ISpanFormattable`, sorting and hashing work
  without any setup.
- **Tested against the source.** Every one of the 47 754 test numbers that Skatteverket publishes is accepted, and
  an independent second implementation of the rules agrees on more than a million other texts.

The examples on this page use numbers that belong to nobody: the ones in Skatteverket's own brochures, Skatteverket's
[test numbers](#numbers-for-tests-and-examples) and Skatteverket's own organisationsnummer.

## Installation

```
dotnet add package SwedishIdentityNumbers
```

.NET 10 or later. No dependencies. Annotated as compatible with trimming and native AOT.

## The types

| Type | Accepts |
| --- | --- |
| `SwedishIdentityNumber` | any of the three kinds |
| `IndividualIdentityNumber` | a personnummer or a samordningsnummer: the number of a person |
| `Personnummer` | a personnummer |
| `Samordningsnummer` | a samordningsnummer |
| `Organisationsnummer` | an organisationsnummer |

Ask the type that says what you accept. The first two are abstract: what they give you is always one of the last three,
so the kind of a number is its type.

```csharp
SwedishIdentityNumber number = SwedishIdentityNumber.Parse("202100-5448");

if (number is Organisationsnummer organisationsnummer)
{
    int groupNumber = organisationsnummer.GroupNumber;   // 2
}
else if (number is IndividualIdentityNumber individual)
{
    DateOnly? dateOfBirth = individual.DateOfBirth;
}
```

A sole trader (enskild firma) has no organisationsnummer: the owner's personnummer is used. Where the number of any
business is accepted, ask `SwedishIdentityNumber`.

## Four ways to read a text

Every type has the same four static methods.

| Method | For | A text that is not valid gives |
| --- | --- | --- |
| `IsValid(text)` | a yes or a no | `false` |
| `TryParse(text, out number)` | input from a person or another system | `false` |
| `Parse(text)` | text that is supposed to be valid | a `FormatException` |
| `Analyze(text)` | telling someone what is wrong | an analysis with an `Error` |

Each of them takes a `string` or a `ReadOnlySpan<char>`, and can be given the date as of which a ten-digit number is
read; see [The century of a ten-digit number](#the-century-of-a-ten-digit-number).

An exception message never repeats the text it is about. An identity number is personal data, and exception messages
end up in logs.

## What a number tells

```csharp
Personnummer personnummer = Personnummer.Parse("19640823-3234");
DateOnly dateOfBirth = personnummer.DateOfBirth;             // 1964-08-23
LegalSex legalSex = personnummer.LegalSex;                   // Male: the birth number is odd
int birthNumber = personnummer.BirthNumber;                  // 323
int checkDigit = personnummer.CheckDigit;                    // 4

Samordningsnummer samordningsnummer = Samordningsnummer.Parse("19701063-2391");
DateOnly? born = samordningsnummer.DateOfBirth;              // 1970-10-03: the day is written as 63
int individualNumber = samordningsnummer.IndividualNumber;   // 239

Organisationsnummer organisationsnummer = Organisationsnummer.Parse("202100-5448");
int groupNumber = organisationsnummer.GroupNumber;           // 2
```

That is all there is to read. Skatteverket states that the date of birth and the sex are the only things that can be
read from a personnummer, and that the legal form of an organisation cannot be read from its organisationsnummer. The
library does not guess at more.

The date of birth of a samordningsnummer is `null` when the number does not hold a complete date, which happens when
the date of birth of the person was not fully known.

## Why a text is not valid

```csharp
SwedishIdentityNumberAnalysis<Personnummer> analysis = Personnummer.Analyze("640823-3235");

bool isValid = analysis.IsValid;                     // false
SwedishIdentityNumberError error = analysis.Error;   // InvalidCheckDigit
int? expected = analysis.ExpectedCheckDigit;         // 4
```

When the text is valid, `analysis.Number` is the number, of the type that was asked: here a `Personnummer`.

The checks are made in this order, and the first one that fails is reported:

| `SwedishIdentityNumberError` | The text |
| --- | --- |
| `Empty` | is `null`, empty or only white space |
| `InvalidFormat` | is not written in one of the accepted formats |
| `InvalidCentury` | has twelve digits that begin with something other than 18, 19 or 20, or 16 for an organisationsnummer |
| `InvalidDate` | has a date of birth that cannot be |
| `InvalidBirthNumber` | is a personnummer with the birth number 000 |
| `InvalidIndividualNumber` | is a samordningsnummer with the individual number 000 |
| `InvalidGroupNumber` | is an organisationsnummer that begins with 0 or 4 |
| `InvalidCheckDigit` | has another check digit than the one that follows from the other digits |
| `UnexpectedKind` | is a valid number, but of another kind than the type accepts |

Turning the reason into words for your users is up to you, in your language:

```csharp
static string Describe(SwedishIdentityNumberError error) => error switch
{
    SwedishIdentityNumberError.Empty => "Ange ett personnummer.",
    SwedishIdentityNumberError.InvalidFormat => "Skriv personnumret med tolv siffror, till exempel 19640823-3234.",
    SwedishIdentityNumberError.UnexpectedKind => "Det här är inte ett personnummer.",
    _ => "Personnumret är inte giltigt. Kontrollera siffrorna.",
};
```

## Accepted formats

| Written with | Personnummer | Organisationsnummer |
| --- | --- | --- |
| twelve digits | `196408233234` | `162021005448` |
| twelve digits and a hyphen | `19640823-3234` | `16202100-5448` |
| ten digits | `6408233234` | `2021005448` |
| ten digits and a hyphen | `640823-3234` | `202100-5448` |
| ten digits and a plus sign | `640823+3234` | |

A samordningsnummer is written like a personnummer. An organisationsnummer has ten digits; where twelve are required
it is written with 16 in front.

White space before and after the number is ignored. Everything else makes the text invalid: spaces inside the number,
other separators, letters, and digits other than 0 to 9. If your input can hold such things, remove them first, in the
way that suits where the text comes from. The library does not guess what was meant.

## The century of a ten-digit number

A personnummer or samordningsnummer written with ten digits does not say which century the person was born in. It is
therefore read as of a reference date: today's date in the local time zone, unless you give another.

- With a hyphen, or with no separator, the date of birth is the latest one that fits the digits and is not after the
  reference date.
- With a plus sign, the person turns 100 in the reference year or is older.

```csharp
DateOnly today = new(2026, 12, 29);

int year = Personnummer.Parse("121212-1212", today).DateOfBirth.Year;   // 2012
year = Personnummer.Parse("121212+1212", today).DateOfBirth.Year;       // 1912

// On 11 December 2012 nobody born the day after had been given a number yet.
year = Personnummer.Parse("121212-1212", new DateOnly(2012, 12, 11)).DateOfBirth.Year;   // 1912
```

Three things follow from this:

- **Store twelve digits.** That is what `ToString()` gives. The same ten digits mean one person today and another one
  a hundred years from now.
- **Write ten digits with the separator.** Without it, nothing says that someone has turned 100, and the number is
  read as that of a person a hundred years younger.
- **Twelve digits are taken at their word.** They are not compared with any date, so a date of birth in the future is
  valid, as it is for many of Skatteverket's test numbers. Compare `DateOfBirth` with your own clock if that matters
  to you.

## Writing a number

```csharp
Personnummer personnummer = Personnummer.Parse("19640823-3234");

string text = personnummer.ToString();                                             // "196408233234"
text = personnummer.ToString(SwedishIdentityNumberFormat.TenDigitsWithSeparator);  // "640823-3234"
text = $"{personnummer:12-}";                                                      // "19640823-3234"
```

| `SwedishIdentityNumberFormat` | Format string | Personnummer | Organisationsnummer |
| --- | --- | --- | --- |
| `TwelveDigits` | `12` | `196408233234` | `162021005448` |
| `TwelveDigitsWithSeparator` | `12-` | `19640823-3234` | `16202100-5448` |
| `TenDigits` | `10` | `6408233234` | `2021005448` |
| `TenDigitsWithSeparator` | `10-` | `640823-3234` | `202100-5448` |

`ToString()` gives the form to store: twelve digits for a personnummer or samordningsnummer, and ten digits for an
organisationsnummer. The format string `G`, or none, gives the same.

`TenDigitsWithSeparator` writes a plus sign instead of the hyphen from the year the person turns 100. It goes by
today's date unless you pass another: `personnummer.ToString(format, referenceDate)`.

`TryFormat` writes to a `Span<char>` without allocating memory.

## Check digits

The last digit of every number is a check digit, computed with the Luhn algorithm (in Sweden: modulus 10 with the
weights 2 and 1). It is there for you to use:

```csharp
int checkDigit = Luhn.ComputeCheckDigit("640823323");   // 4
bool isCorrect = Luhn.IsValid("6408233234");            // true

Personnummer personnummer = Personnummer.Create(new DateOnly(1964, 8, 23), birthNumber: 323);   // 19640823-3234
```

`Samordningsnummer.Create` does the same with a date of birth and an individual number.

## JSON, web APIs and databases

**System.Text.Json.** A number is written as a JSON string, in the form of `ToString()`, and read in any accepted
format. No converter has to be registered, source generation works, and a number can be the key of a dictionary.

```csharp
public record Employment(IndividualIdentityNumber Employee, Organisationsnummer Employer);

string json = JsonSerializer.Serialize(
    new Employment(Personnummer.Parse("19640823-3234"), Organisationsnummer.Parse("202100-5448")));
// {"Employee":"196408233234","Employer":"2021005448"}

Employment? employment = JsonSerializer.Deserialize<Employment>(json);
// employment.Employee is a Personnummer again.
```

**ASP.NET Core.** The types bind from the request body, the route and the query string, in minimal APIs and in MVC
controllers, and a text that is not valid gives 400 Bad Request. Prefer the body for the number of a person: an
address ends up in logs.

**Entity Framework Core.** Store the text, with a value conversion:

```csharp
builder.Property(customer => customer.Personnummer)
    .HasConversion(number => number.ToString(), text => Personnummer.Parse(text))
    .HasMaxLength(12)
    .IsUnicode(false);
```

**Collections.** Two numbers are equal when they are the same number, however they were written, so they work as keys
in dictionaries and sets. They sort by their twelve-digit form: organisationsnummer first, then persons by date of
birth.

## What valid means

A valid number is correctly formed. Whether it has been given to anyone is only known to Skatteverket.

**Personnummer**

- The date of birth is a date that exists, from 1800 to 2099.
- The birth number (födelsenummer), the three digits after the date, is 001 to 999: odd for men and even for women.
- The check digit is correct.

**Samordningsnummer**

- As a personnummer, with 60 added to the day: someone born on the 3rd has the day 63.
- When the date of birth was not fully known, the month or the day is 00, so that the day is written 60. Skatteverket's
  test numbers also hold days that the month does not have, such as 30 February. All of these are valid, and their
  `DateOfBirth` is `null`.

**Organisationsnummer**

- Ten digits, of which the third is 2 or higher. That is what sets it apart from a personnummer, where the third and
  fourth digits are the month.
- The first digit, the group number (gruppnummer), is 1, 2, 3, 5, 6, 7, 8 or 9.
- The check digit is correct.

The rules come from section 18 of the Population Registration Act
([folkbokföringslagen 1991:481](https://data.riksdagen.se/dokument/sfs-1991-481.html)), the Coordination Numbers Act
([lagen 2022:1697 om samordningsnummer](https://data.riksdagen.se/dokument/sfs-2022-1697.html)), the Act on Identity
Designations for Legal Persons
([lagen 1974:174](https://data.riksdagen.se/dokument/sfs-1974-174.html)), Skatteverket's brochures *Personnummer*
(SKV 704) and *Organisationsnummer* (SKV 709), Skatteverket's descriptions of the population register for those who
receive data from it, and the pattern for identity numbers in Skatteverket's XML schema for employer declarations.

## What the library does not do

- It does not tell whether a number is in use, or whose it is.
- It does not compute an age. `DateOfBirth` is there, and what "today" is in your system is yours to decide.
- It does not handle other numbers than these three, such as VAT numbers (momsregistreringsnummer) and the reserve
  numbers of health care.
- It does not hide digits. If you show or log numbers of persons, decide how in your own code.

## Numbers for tests and examples

Do not make up numbers for tests, and do not use real ones: a number that is correctly formed may well be somebody's.
Skatteverket publishes
[personnummer and samordningsnummer that are never given to anyone](https://www.skatteverket.se/omoss/digitalasamarbeten/omvaraoppnadata/testpersonnummersomoppendata.4.5b35a6251761e6914202df9.html)
as open data. This repository keeps a copy of them among its
[test data](https://github.com/dettner/SwedishIdentityNumbers/tree/main/tests/SwedishIdentityNumbers.Tests/TestData).

## Upgrading from version 1

Version 2 is a new library with the same purpose. The constructors and `TryCreate` have become `Parse` and `TryParse`,
a `Samordningsnummer` is no longer a `Personnummer`, the guess at the legal form of an organisation is gone, and much
that version 1 let through is now turned down. The
[changelog](https://github.com/dettner/SwedishIdentityNumbers/blob/main/CHANGELOG.md) lists every change and what to
write instead.

## Contributing

Questions, bug reports and pull requests are welcome; see
[CONTRIBUTING.md](https://github.com/dettner/SwedishIdentityNumbers/blob/main/CONTRIBUTING.md).

## Licence

[MIT](https://github.com/dettner/SwedishIdentityNumbers/blob/main/LICENSE)
