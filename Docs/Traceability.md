# Requirements and verification

The staff member is the user. Scenario 3 spans pp. 4–5 of Project Assignment.pdf. Course references below use PDF pages. Test IDs point to BookingTests/Cases.md and the machine results in Docs/Evidence. An observed staff workflow uses the working JSON catalogue. The provenance of the seed is recorded separately under S3-01.

| ID | Requirement and assignment page | Supporting week, topic, and page/slide | Implementation file and symbol | Test or verification evidence | Status |
|---|---|---|---|---|---|
| S3-01 | Use supplied room information and existing bookings (p. 4) | W7 pp. 17–23, loading existing records | Booking_Storage/JsonBookingStore.cs · Load; Booking Data/Available_Rooms.json | S-01, I-05; illustrative baseline only | Partial – original roster unavailable |
| S3-02 | Staff can view rooms (p. 4) | W6 pp. 22–23, list display | ConsoleMenu.cs · DisplayRooms | S-01 | Verified |
| S3-03 | Check suitability before committing (p. 4–5) | W4 pp. 12–15, guards | Booking_Domain/BookingService.cs · CheckSuitability | A-02 | Verified |
| S3-04 | Staff can create a booking when every check succeeds (p. 4–5) | W10 pp. 10–15, cross-component checks | Booking_Domain/BookingService.cs · CreateBooking | A-02, A-04 | Verified |
| S3-05 | Staff can search rooms by ID (p. 4–5) | W8 pp. 10–13, linear search | Booking_Domain/BookingService.cs · SearchRooms | A-01 | Verified |
| S3-06 | Staff can search rooms by name (p. 4–5) | W8 pp. 10–13, linear search | Booking_Domain/BookingService.cs · SearchRooms | A-01 | Verified |
| S3-07 | Staff can sort rooms by capacity (p. 4–5) | W8 pp. 27–30, insertion sort | Booking_Domain/BookingService.cs · SortRoomsByCapacity | I-04, A-01 | Verified |
| S3-08 | Staff can view bookings (p. 4) | W6 pp. 22–23, list display | ConsoleMenu.cs · DisplayBookings | S-01, A-02 | Verified |
| S3-09 | Staff can exit (p. 4) | W7 pp. 8–10, console | ConsoleMenu.cs · Run | S-01 | Verified |
| S3-10 | Represent Standard Room, Computer Lab and Lecture Theatre (p. 5) | W2 pp. 4–10, hierarchy | Booking_Domain/Room.cs · Room, StandardRoom, ComputerLab, LectureTheatre | U-01, U-03, U-07; S-01 | Verified |
| S3-11 | Keep room ID, name, capacity and available equipment (p. 5) | W1 pp. 11–16, properties | Booking_Storage/Records.cs · RoomRecord; Booking_Domain/Room.cs · Room | U-01, S-01 | Verified |
| S3-12 | Model module, student count, required equipment, date and start/end time (p. 5) | W1 pp. 6–16, objects | Booking_Storage/Records.cs · TeachingSession | U-10–16, S-01 | Verified |
| S3-13 | Require enough room capacity (p. 5) | W9 pp. 14–17, boundary data | Booking_Domain/Room.cs · Room.CheckSuitability | U-03/04 | Verified |
| S3-14 | Require all requested equipment (p. 5) | W6 pp. 18–24, lists | Booking_Domain/Room.cs · Room.CheckSuitability | U-05/06, A-03 | Verified |
| S3-15 | Require enough lab workstations for the students (p. 5) | W3 pp. 13–25, polymorphism | Booking_Domain/Room.cs · ComputerLab.CheckSuitability | U-07/08, A-03 | Verified |
| S3-16 | Reject overlapping bookings for the same room (p. 5) | W4 pp. 12–15, business guards | Booking_Domain/BookingRules.cs · Overlaps; Booking_Domain/BookingService.cs · CheckSuitability | U-17–20, S-02, A-04 | Verified |
| S3-17 | Save and load room and booking information using JSON (p. 5) | W7 pp. 14–23, round trip | Booking_Storage/JsonBookingStore.cs · Load, Save | I-05, S-01 | Verified |
| S3-18 | Record booking activity in a text log (p. 5) | W7 pp. 26–32, logging | Booking_Storage/JsonBookingStore.cs · WriteLog | I-01/03/05; Evidence/booking-activity.txt | Verified |
| S3-19 | Validate input and handle invalid bookings and unavailable rooms (p. 5) | W4 pp. 19–26, recover and continue | ConsoleMenu.cs · Run, RequestRoom; Booking_Domain/BookingService.cs · Prepare | S-02/05, A-03/04 | Verified |
| S3-20 | Handle missing or malformed room/booking data (p. 5) | W7 pp. 24–28, I/O failures | Booking_Storage/JsonBookingStore.cs · Load | S-01/03/04 | Verified |
| UML-01 | Class diagram shows main classes and relationships including inheritance and interfaces (p. 5) | W1 pp. 17–26, W2 pp. 18–23, class notation | Docs/University Room Booking UML.docx · pages 1–3 | Compared with Room, BookingService, IBookingStore and stored DTOs; four-page render inspected | Verified |
| UML-02 | At least one sequence diagram illustrates a core process (p. 5) | W2 pp. 24–28, sequence notation | Docs/University Room Booking UML.docx · page 4 | Compared with RequestRoom → CreateBooking → Prepare/Save/WriteLog; S-01 | Verified |
| T2-01 | Implement the selected university room booking scenario (p. 5) | W1 pp. 31–40, multi-class design | Program.cs · Main; ConsoleMenu.cs · Run | S-01–05, A-01–04 | Verified |
| T2-02 | Use C# (p. 5) | W1 pp. 6–10, classes and constructors | CET 2007 Assignment_Scenario 3.csproj · Compile | Release build | Verified |
| T2-03 | Provide a console application (p. 5) | W7 p. 9, presentation | Program.cs · Main | S-01–05 | Verified |
| T2-04 | Use Visual Studio 2026 (p. 5) | W9 pp. 21–27, 48, Visual Studio | UniversityBooking.sln and CET 2007 Assignment_Scenario 3.slnx · project references | Built using Visual Studio 2026 Community MSBuild 18. Interactive IDE session unverified. | Verified (toolchain) |
| T2-05 | Provide a fully functional application (p. 5) | W9 pp. 7–15, system and acceptance checks | ConsoleMenu.cs · Run; Booking_Domain/BookingService.cs · CreateBooking | All four test levels, using illustrative catalogue | Verified |
| T2-06 | Use classes (p. 5) | W1 pp. 6–10, class modelling | Booking_Domain/Room.cs · Room; Booking_Storage/Records.cs · TeachingSession | U-01, U-10 | Verified |
| T2-07 | Use inheritance (p. 5) | W2 pp. 4–10, derived classes | Booking_Domain/Room.cs · StandardRoom, ComputerLab, LectureTheatre | U-01/07/08 | Verified |
| T2-08 | Use interfaces (p. 5) | W2 pp. 11–18, contracts | Booking_Storage/IBookingStore.cs · IBookingStore; Booking_Storage/JsonBookingStore.cs · JsonBookingStore | I-02/05 | Verified |
| T2-09 | Use polymorphism (p. 5) | W3 pp. 13–25, runtime dispatch | Booking_Domain/Room.cs · ComputerLab.CheckSuitability | U-07/08 through Room reference | Verified |
| T2-10 | Encapsulate functionality and keep Program.cs minimal (p. 5) | W1 pp. 3–4, 11–16, modularity and properties | Program.cs · Main; Booking_Domain/Room.cs · Equipment | U-09, S-01; entry point delegates menu and rules | Verified |
| T2-11 | Use collections to manage system records (p. 6) | W6 pp. 18–24, lists | Booking_Domain/BookingService.cs · rooms, bookings | I-01/04 | Verified |
| T2-12 | Use generics to manage system records (p. 6) | W6 pp. 8–17, type parameters | Booking_Storage/Records.cs · BookingData.Rooms, BookingData.Bookings | I-05 | Verified |
| T2-13 | Save data to JSON (p. 6) | W7 pp. 14–16, serialisation | Booking_Storage/JsonBookingStore.cs · Save | I-05, S-01 | Verified |
| T2-14 | Load data from JSON (p. 6) | W7 pp. 17–23, deserialisation | Booking_Storage/JsonBookingStore.cs · Load | I-05, S-01 | Verified |
| T2-15 | Write logs to a TXT file (p. 6) | W7 pp. 26–32, logging | Booking_Storage/JsonBookingStore.cs · WriteLog | I-05; Evidence/booking-activity.txt | Verified |
| T2-16 | Handle missing files during I/O (p. 6) | W7 pp. 24–25, file recovery | Booking_Storage/JsonBookingStore.cs · Load | S-01/04 | Verified |
| T2-17 | Handle malformed data during I/O (p. 6) | W7 pp. 24–28, JSON exceptions | Booking_Storage/JsonBookingStore.cs · Load | S-03 | Verified |
| T2-18 | Implement at least one applicable search algorithm (p. 6) | W8 pp. 10–20, search | Booking_Domain/BookingService.cs · SearchRooms | A-01; explicit foreach scan | Verified |
| T2-19 | Implement at least one basic manual sort (p. 6) | W8 pp. 23–30, manual sorts | Booking_Domain/BookingService.cs · SortRoomsByCapacity | I-04, A-01; inspected manual shift and insertion | Verified |
| T2-20 | Demonstrate search on real system records (p. 6) | W8 pp. 10–13, searching a collection | ConsoleMenu.cs · Run, option 4 | A-01 actual console transcript | Verified |
| T2-21 | Demonstrate sorting on real system records (p. 6) | W8 pp. 27–30, insertion sort | ConsoleMenu.cs · Run, option 5 | A-01 actual console transcript | Verified |
| T2-22 | Handle invalid input with appropriate exception handling (p. 6) | W4 pp. 19–26, targeted recovery | ConsoleMenu.cs · Run, RequestRoom; Booking_Domain/BookingException.cs | S-02/05, A-03 | Verified |
| T2-23 | Handle file errors with appropriate exception handling (p. 6) | W4 pp. 21–23, W7 pp. 24–28, I/O | Program.cs · Main; Booking_Storage/JsonBookingStore.cs · Load, Save | S-03/04, I-02 | Verified |
| T2-24 | Apply suitable design patterns (p. 6) | W5 pp. 17–30, pattern selection | Booking_Domain/RoomFactory.cs · Create | U-01/02, A-03; rationale in Design.md | Verified |
| T2-25 | Explain the chosen patterns in the screencast (p. 6) | W5 pp. 12, 22–25, intent and structure | Booking_Domain/RoomFactory.cs · Create | Student records the explanation of the factory using their own screencast. | Pending – screencast |
| T2-26 | Justify the chosen patterns in the screencast (p. 6) | W5 pp. 31, 42–43, rationale | Docs/Design.md · Factory | Student explains the catalogue-to-subtype decision and why the client benefits. | Pending – screencast |
