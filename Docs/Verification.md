# Verification summary · 30 November 2026

| Check | Actual result | Evidence |
|---|---|---|
| Framework | The console and MSTest project files both specify v4.8. The application configuration also specifies .NETFramework,Version=v4.8. | Inspect TargetFrameworkVersion in each .csproj and supportedRuntime in App.config. |
| Solution build | Visual Studio 2026 Community MSBuild rebuilt UniversityBooking.sln in Release with zero warnings and zero errors. The existing .slnx also built in Debug. | [Release build log](Evidence/release-build.txt) |
| Unit | 20 of 20 passed in VSTest. | [TRX results](Evidence/components.trx), cases U-01–20 |
| Integration | 5 of 5 passed, including a real file-store reopen and observable log content. | [TRX results](Evidence/components.trx), cases I-01–05 |
| System | 5 of 5 passed through the built executable. This includes malformed data preservation and loss of an established catalogue. | [Console output](Evidence/console-results.json), S-01–05 |
| Acceptance | 4 of 4 scripted staff-perspective cases passed. These exercise search/order, preview-before-booking, refusal reasons and durable reservation. | [Console output](Evidence/console-results.json), A-01–04 |
| Logging | A successful adjacent booking and a rejected duplicate produced separate timestamped entries. | [Observed TXT log](Evidence/booking-activity.txt) |
| UML | Four landscape pages rendered. The room hierarchy, persistent associations, interface realisation and booking message order were checked against source. The reusable skill passed its frontmatter validator. | [Word document](University%20Room%20Booking%20UML.docx) |
| Hosted CI | Not run. The workflow is included. Its build and test stages were exercised locally. | A push or PR in a GitHub repository with Actions enabled will run the hosted job. |

## Outstanding evidence

An extracted copy of the source ZIP built in Release using its bundled dependencies. The extracted executable and test project also passed the same 25 MSTest and nine console cases.

- **S3-01** is verified with the illustrative seed. A separate university-supplied room/booking dataset was absent from the listed materials. To verify compatibility, use those records in the documented schema, start in a fresh directory and compare options 1 and 6 with the original roster.
- **T2-25 and T2-26** require the student's own screencast explanation and justification of the factory. The rationale and source are available. No recording or personal demonstration is claimed.
- Visual Studio builds were verified with its installed MSBuild and VSTest. User interaction with the Visual Studio GUI, human staff acceptance, and a live hosted run have no recorded result. The acceptance evidence is an automated replay of the specified staff observations.

## Debugging a failed check

Run a single failing MSTest case using Test Explorer's Debug command. For an interval failure, break in BookingRules.Overlaps, inspect the four time arguments and both comparisons in Watch, and inspect Call Stack for the same-room/date caller. For a save error, follow CreateBooking into JsonBookingStore.Save and inspect the path and original exception. Rerun the failing check and the suite after the fix. These are reproducible investigation steps. A genuine personal debugging reflection and IDE screenshots belong to the student's separate assessment evidence.

