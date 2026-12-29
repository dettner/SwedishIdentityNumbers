# Test data

`testpersonnummer.txt` and `testsamordningsnummer.txt` hold the test numbers that Skatteverket (the Swedish Tax
Agency) publishes as open data: 43 666 personnummer and 4 088 samordningsnummer, one twelve-digit number per line.

Skatteverket has set these numbers aside. They are never assigned to anyone, so they can be used in tests and
examples without touching anybody's personal data. Every number in the tests and in the documentation of this
repository that looks like the number of a person is one of them, or one of the examples in Skatteverket's own
brochures.

| | |
|---|---|
| Source | The datasets *Testpersonnummer* and *Testsamordningsnummer* in Skatteverket's open data catalogue, <https://skatteverket.entryscape.net/> |
| Licence | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| Retrieved | 29 December 2026 |
| Changes | The files of each dataset have been merged, duplicates removed and the lines sorted. |

The tests use the numbers as a ground truth: a library that rejects one of them is wrong.
