# Changelog

All notable changes to this project are described in this file. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - Unreleased

Version 2 is a new library with the same purpose as version 1. The API has been redesigned, the rules have been
checked against the law and against Skatteverket's own test numbers, and much that version 1 let through is now
turned down. Code that uses version 1 has to be changed; [Upgrading from version 1](#upgrading-from-version-1) tells
how.

### Added

- `Parse`, `TryParse`, `IsValid` and `Analyze` on every identity number type, for `string` and `ReadOnlySpan<char>`.
- `IndividualIdentityNumber`, the common type of `Personnummer` and `Samordningsnummer`, for where the number of a
  person is accepted whichever of the two it is.
- `Analyze`, which gives a `SwedishIdentityNumberAnalysis<TNumber>`: the number, or a `SwedishIdentityNumberError`
  that tells what is wrong, and the check digit that the text should have had.
- Twelve-digit numbers are read: `196408233234`, `19640823-3234` and, for an organisationsnummer, `162021005448`.
- The century of a ten-digit personnummer or samordningsnummer is worked out from a reference date, which is today's
  date unless another is given, and the plus sign of those who have turned 100 is understood.
- Samordningsnummer for persons whose date of birth is not fully known are read. Their `DateOfBirth` is `null`.
- Formatting: `ToString(SwedishIdentityNumberFormat)`, the format strings `12`, `12-`, `10`, `10-` and `G`,
  `TryFormat`, `IFormattable` and `ISpanFormattable`. `ToString()` now returns the number.
- Numbers are compared by value: `Equals`, `GetHashCode`, `==`, `!=` and `IComparable<T>`.
- JSON: the types are written and read as strings by System.Text.Json, without any setup, also with source generation
  and as dictionary keys.
- A `TypeConverter`, `IParsable<T>` and `ISpanParsable<T>`, which make the types work in ASP.NET Core model binding
  and wherever else .NET converts text to objects.
- `Personnummer.Create` and `Samordningsnummer.Create`, which make a number from a date of birth and a birth number
  or individual number.
- `Luhn.ComputeCheckDigit` and `Luhn.IsValid`.
- `Personnummer.BirthNumber`, `Samordningsnummer.IndividualNumber`, `Organisationsnummer.GroupNumber` and
  `CheckDigit`.
- A symbol package and Source Link, so that a debugger can step into the source.

### Changed

- The package targets .NET 10 and .NET 11. Version 1 targeted .NET 7.
- A number is obtained from `Parse` or `TryParse`. The public constructors and `TryCreate` are gone.
- `Samordningsnummer` no longer derives from `Personnummer`. Both derive from `IndividualIdentityNumber`.
- `Samordningsnummer.DateOfBirth` is a `DateOnly?`.
- Input is read strictly: ten or twelve digits, with an optional hyphen or plus sign before the last four, and white
  space only before and after. Version 1 removed every character that was not a digit before it looked at the rest.
- Every text that is not a valid number makes `Parse` throw a `FormatException`. The message tells why, and never
  repeats the text.
- `LegalSex` is in the namespace `SwedishIdentityNumbers`, and `LegalSex.None` is called `LegalSex.Unknown`.
- With System.Text.Json a number is a string. In version 1 it was an object with the properties of the class.

### Removed

- `SwedishIdentityNumber.Number`. Use `ToString()`.
- `Organisationsnummer.ProbableSwedishCompanyForm` and `SwedishCompanyForm`. Skatteverket states that the legal form
  cannot be read from an organisationsnummer, and the guess was often wrong: municipalities and regions came out as
  religious communities.
- `ICheckDigitValidator` and `LuhnValidator`. Use `Luhn`.
- The namespaces `SwedishIdentityNumbers.Enums` and `SwedishIdentityNumbers.CheckDigitValidators`.
- `ValidationException` for a wrong check digit, and `ArgumentException` for an empty text.

### Fixed

- A twelve-digit personnummer was rejected.
- Nobody born in 1916 or 2016 could be read: a leading 16 was taken for the prefix of an organisationsnummer and
  removed.
- The century was a guess that depended on the settings of the machine. As a rule everyone born before 1950 got a
  date of birth a hundred years too late.
- The date of birth depended on the culture of the thread. With a Thai, Arabic or Persian culture it was wrong by
  decades.
- The plus sign was ignored.
- A samordningsnummer with an unknown month or day was rejected.
- Text with anything at all between, before and after the digits was accepted.
- A personnummer was accepted as an organisationsnummer, and so was `0000000000`.
- Two objects for the same number were not equal.
- The examples in the README threw exceptions.

### Upgrading from version 1

| Version 1 | Version 2 |
| --- | --- |
| `new Personnummer(text)` | `Personnummer.Parse(text)` |
| `Personnummer.TryCreate(text, out var number)` | `Personnummer.TryParse(text, out var number)` |
| `number.Number` | `number.ToString()`, or `number.ToString(SwedishIdentityNumberFormat.TenDigits)` for the same ten digits as before |
| `catch (ValidationException)` | `catch (FormatException)`, or better: `TryParse` or `Analyze` |
| a parameter of type `Personnummer` that was also given a `Samordningsnummer` | a parameter of type `IndividualIdentityNumber` |
| `using SwedishIdentityNumbers.Enums;` | remove it |
| `LegalSex.None` | `LegalSex.Unknown` |
| `organisationsnummer.ProbableSwedishCompanyForm` | nothing: look the organisation up in a register |
| `new LuhnValidator().Validate(digits)` | `Luhn.IsValid(digits)` |

Things to look out for:

- **Input that used to be accepted.** If your input holds spaces or other characters between the digits, remove them
  before you parse. Version 1 did that for you; version 2 does not.
- **Stored ten-digit numbers.** They can be read as before, but which century they are given now follows a rule; see
  [The century of a ten-digit number](https://github.com/dettner/SwedishIdentityNumbers#the-century-of-a-ten-digit-number).
  To read old data the way it was meant when it was written, pass the date it was written as the reference date.
  `ToString()` gives twelve digits, which is the form to store from now on.
- **Dates of birth.** They may differ from the ones version 1 gave, because version 1 was often wrong about the
  century.
- **JSON.** A number is now a string and not an object. Data that was written with version 1 has to be converted:
  take its `Number`.
- **Equality.** `==` and `Equals` now compare the numbers. Code that relied on two objects for the same number being
  different will behave differently.

## [1.0.3] - 2023-11-03

### Changed

- A wrong check digit throws a `ValidationException` instead of a `FormatException`.

## [1.0.0] to [1.0.2] - November 2023

The first versions, published without a changelog.

[2.0.0]: https://github.com/dettner/SwedishIdentityNumbers/releases/tag/v2.0.0
[1.0.3]: https://www.nuget.org/packages/SwedishIdentityNumbers/1.0.3
[1.0.0]: https://www.nuget.org/packages/SwedishIdentityNumbers/1.0.0
[1.0.2]: https://www.nuget.org/packages/SwedishIdentityNumbers/1.0.2
