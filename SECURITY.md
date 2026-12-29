# Security

## Supported versions

| Version | Corrections |
| --- | --- |
| 2.x | Yes |
| 1.x | No. Version 1 has faults that version 2 corrects; see the [changelog](CHANGELOG.md). |

## Reporting a vulnerability

Please do not open a public issue for a security problem. Report it in private instead: on the **Security** tab of the
repository, choose **Report a vulnerability**, or go straight to the
[form](https://github.com/dettner/SwedishIdentityNumbers/security/advisories/new).

Say what you called, what happened and what you expected. **Do not put a real personnummer or samordningsnummer in the
report.** Use one of [Skatteverket's test numbers](tests/SwedishIdentityNumbers.Tests/TestData/README.md), or describe
the number.

The library is maintained by one person in spare time. You will get an answer as soon as that allows.

## What counts

The library reads text that may come from anyone, and it handles personal data. These are security problems:

- A text that makes the library hang, crash the process, or use time or memory out of proportion to its length.
- A number, or a text that was supposed to be one, that ends up in an exception message.
- A text that is not a valid number but is accepted as one, when that can be used to get past a check.

A wrong answer that cannot be used for anything of the kind is an ordinary bug, and an ordinary
[issue](https://github.com/dettner/SwedishIdentityNumbers/issues) is the right place for it.
