# University Room Booking

A C# console application for staff to find teaching rooms, check suitability and reserve a session. Both projects target **.NET Framework 4.8**. Open **UniversityBooking.sln** or **CET 2007 Assignment_Scenario 3.slnx** in Visual Studio 2026 with the .NET desktop development workload and the 4.8 targeting pack.

## Build and run

1. Extract the complete ZIP into a writable Windows folder. It includes the project's NuGet packages for an offline build. A source-only checkout can use **Restore NuGet Packages** on the solution.
2. Select **Release / Any CPU**. Set the console application as the startup project, then choose **Build → Rebuild Solution** and press **Ctrl+F5**.
3. Choose **1** to inspect the rooms or **6** to see the existing reservation. Choose **2** to preview suitability, or **3** to book. The prompts ask for the room ID, module, student count, comma-separated equipment, date and times. Leave equipment blank when none is required. Use **4** to search, **5** to sort by increasing capacity and **7** to exit.

For a quick check, request STD-101 for *Design Studio*, 30 students, projector, on 2027-01-12 from 10:00 to 11:00. The existing Foundations session ends at 10:00. Expect confirmation. Repeat the request to see the overlap reason. Option 6 lists both sessions after a restart.

From **Developer PowerShell for Visual Studio 2026**, in the solution folder:

```powershell
msbuild UniversityBooking.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Release
& '.\bin\Release\CET 2007 Assignment_Scenario 3.exe'
```

## Data

The executable reads its starter catalogue from Booking Data/Available_Rooms.json beside the executable. It contains four illustrative rooms and one booking. The supplied assignment documents describe existing records but include no separate university roster. Supply a compatible seed and a fresh data directory to use a different catalogue. Review the JSON example for exact property names and types.

By default the working directory contains a BookingData subfolder. To select one explicitly, pass its path as the sole command-line argument. Working files are bookings.json, activity.txt (created when a booking attempt is logged), and booking-store.lock. Retain the lock marker across sessions. Its presence records first use. Only one application session can open a given store. On malformed records or loss of an established catalogue, the program identifies the problem. Restore the working file from a known-good copy before reopening. The separate seed keeps the initial example reproducible.

The booking checks permit adjacent sessions, compare equipment ignoring case, check every required item, and enforce both seating and workstation limits for labs. Equipment and attendance relate to a single room on one date. The application stores dates as yyyy-MM-dd and times as HH:mm. Search matches an exact ID or part of a name. Capacity ties keep their original catalogue order.

## Run the tests

Open **Test → Test Explorer → Run All** for the 25 MSTest cases. For all four levels use Developer PowerShell:

```powershell
vstest.console.exe '.\BookingTests\bin\Release\UniversityBookingTests.dll' /Logger:trx
.\BookingTests\Run-ConsoleCases.ps1
```

Run the script after building Release. It drives the executable in an isolated directory for each case and returns exit code 1 on an observed mismatch. Pass `-Evidence <output.json>` to save fresh transcripts. The same Release build and both test commands are configured for Windows in GitHub Actions.

## Verification and design files

| File | Contents |
|---|---|
| [Test cases and observed results](BookingTests/Cases.md) | 20 unit, 5 integration, 5 system and 4 acceptance cases |
| [Verification summary](Docs/Verification.md) | Build, test and document checks plus outstanding evidence |
| [Teaching reference](Docs/Teaching-reference.md) | Page-indexed notes for Weeks 1–11 and the Week 10 testing cross-reference |
| [Traceability matrix](Docs/Traceability.md) | Scenario, UML and individual Task 2 requirements |
| [Design decisions](Docs/Design.md) | Rules, pattern choice, algorithm and storage rationale |
| [UML document](Docs/University%20Room%20Booking%20UML.docx) | Class diagram in three views and a create-booking sequence |
| [Reusable UML skill](Skills/course-uml/SKILL.md) | Course notation, design procedure and code comparison |
