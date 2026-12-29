# Contributing

Questions, bug reports and pull requests are welcome.

## Never a real number

**Do not write a real personnummer or samordningsnummer in an issue, a pull request, a test or a commit.** A number
that is correctly formed may well be somebody's, and what is written here is public for good.

- Use one of [Skatteverket's test numbers](tests/SwedishIdentityNumbers.Tests/TestData/README.md), which are never
  given to anyone.
- If a problem only shows with one particular number, describe the number instead of writing it: how it is written,
  which century it is from, what is special about it.

A security problem is reported in private; see [SECURITY.md](SECURITY.md).

## Building and testing

You need the .NET SDK that [global.json](global.json) names, or a later one with the same first two numbers, and the
.NET 10 runtime: the tests run on both .NET 10 and .NET 11.

```
dotnet build
dotnet test
```

Both are run from the root of the repository. Some more that are good to know:

| To | Run |
| --- | --- |
| run the tests of one class | `dotnet test --filter-class SwedishIdentityNumbers.Tests.CenturyTests` |
| run the tests on one framework | `dotnet test --framework net11.0` |
| tidy up the formatting | `dotnet format` |
| make the package | `dotnet pack --configuration Release`, which writes to `artifacts/package/release` |

A warning fails the build, and in the library every analyzer rule is on. The few rules that are off are listed in
[.editorconfig](.editorconfig) and [tests/.editorconfig](tests/.editorconfig), each with its reason.

## How the code is laid out

```
src/SwedishIdentityNumbers/          the library
    *.cs                             the types that are written in code that uses the library
    Parsing/                         what reads a text and decides whether it is a valid number
    Serialization/                   the converters that System.Text.Json and TypeDescriptor find
tests/SwedishIdentityNumbers.Tests/  the tests
    TestData/                        Skatteverket's test numbers
```

- **The folder is the namespace.** The project folder is `SwedishIdentityNumbers`, and a subfolder is a namespace
  below it. The build fails if a file says otherwise.
- **The project folder holds the types that are written in code that uses the library, and only them.** What works
  behind them is in a subfolder that is named after what it does, not after what kind of thing it is. One type there
  is public all the same: `SwedishIdentityNumberJsonConverter<T>`, because the source generator of System.Text.Json
  writes code that creates it in the assembly that uses the library.
- **A type that is written in several files** has one file for each part: `Personnummer.cs` is the type itself and
  `Personnummer.Parsing.cs` its methods for reading text.

## What to keep true

- **A number is either valid or it does not exist.** There are no public constructors. An instance comes from the
  parser or from `Create`, and both check everything.
- **The rules are in one place.** All reading of text ends up in
  [IdentityNumberParser](src/SwedishIdentityNumbers/Parsing/IdentityNumberParser.cs).
- **The five `*.Parsing.cs` files are alike, word for word**, apart from the name of the type and the kinds of number
  it accepts. Every identity number type has the same sixteen static methods, and C# has no way to write them once
  and have each type return itself. A change to one of the files is made to all five. `KindTests` fails if they drift
  apart.
- **Nothing depends on the culture**, and nothing depends on the clock except the reference date that is used when the
  caller gives none.
- **No number in an exception message.** Exception messages end up in logs.
- **A rule has a source.** A change to what is valid comes with a reference to the law or to something Skatteverket
  has published. The sources are listed under *What valid means* in the [README](README.md).
- **The three kinds of number keep their Swedish names**, which are the names in the law. Everything else is in
  English.

## Tests

- The name of a test is a sentence that says something true about the library.
- [ReadmeExamplesTests](tests/SwedishIdentityNumbers.Tests/ReadmeExamplesTests.cs) holds every example and claim of
  the README. When one of the two is changed, so is the other.
- [ReferenceImplementationTests](tests/SwedishIdentityNumbers.Tests/ReferenceImplementationTests.cs) compares the
  library with a second implementation of the rules, written in another way. A change to the rules is made in both.
- [OfficialTestNumbersTests](tests/SwedishIdentityNumbers.Tests/OfficialTestNumbersTests.cs) reads every one of
  Skatteverket's test numbers. A library that turns one of them down is wrong.

## Pull requests

- One subject for each pull request.
- Whatever a user of the package can notice gets a line in [CHANGELOG.md](CHANGELOG.md), under the version that is
  coming.
- The CI workflow builds, tests and packs on Linux and on Windows, and has to pass.

## Releasing

This part is for the maintainer.

**The version comes from the git tag.** It is not written in any file. The tag `v2.1.0` makes the commit it points
at version 2.1.0, and the commits after it build as pre-releases of 2.1.1 ([MinVer](https://github.com/adamralph/minver)
works this out). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html): the first number is raised
when code that uses the package has to be changed, the second when something is added, and the third for corrections.

**A version on nuget.org is there for good.** It can be hidden, but not replaced or removed, and its number cannot be
used again. So, when in doubt, publish a pre-release first: the tag `v2.1.0-rc.1` gives the version 2.1.0-rc.1.

To release:

1. See that main holds what the version is to hold, and that CI has passed.
2. In [CHANGELOG.md](CHANGELOG.md), give the coming version its number and today's date. Commit that to main.
3. Tag that commit and push the tag:

   ```
   git switch main
   git pull
   git tag -a v2.1.0 -m "Version 2.1.0"
   git push origin v2.1.0
   ```

4. The [Release workflow](.github/workflows/release.yml) now builds, tests and packs, checks that the package has the
   version of the tag, publishes it to nuget.org and creates the release on GitHub. Follow it on the Actions tab.
5. When the package is on nuget.org, set `PackageValidationBaselineVersion` in
   [the project file](src/SwedishIdentityNumbers/SwedishIdentityNumbers.csproj) to the version that was just released.
   From then on, packing fails if a change would break code that uses that version.

Set up once, before the first release:

1. On nuget.org, choose **Trusted Publishing** under your user name and add a policy with Repository Owner `dettner`,
   Repository `SwedishIdentityNumbers`, Workflow File `release.yml` and Environment `nuget`. No API key is needed
   after that: nuget.org trusts this workflow in this repository, and nothing else.
2. On GitHub, under **Settings**, **Secrets and variables**, **Actions**, add the repository secret `NUGET_USER` with
   your user name on nuget.org (not the e-mail address).
3. If you want to approve every publication by hand, add yourself as a required reviewer of the environment `nuget`,
   under **Settings**, **Environments**. The environment is created the first time the workflow runs.
