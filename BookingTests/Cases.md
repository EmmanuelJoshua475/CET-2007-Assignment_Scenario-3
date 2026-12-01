# Test cases and results

All cases were executed on Windows against the Release build. Each MSTest method has a Description attribute carrying its case ID. Actual assertion outcomes come from [the VSTest run](../Docs/Evidence/components.trx).

## Unit and integration

Each unit starts with fresh inputs. TestData defaults to room A, North Studio, 30 seats with Projector and Speakers, and a 12-student Software Design session requiring Projector, 2027-01-12 10:00–11:00. Each memory-store integration case starts with its own A/B/C catalogue and no bookings. I-05 starts with the four-room seed and its existing Foundations booking in a new temporary directory. U denotes an isolated rule or component. I denotes collaboration between components.

| ID | Linked requirements | Inputs or steps | Expected result | Actual observation and executable test | Status |
|---|---|---|---|---|---|
| U-01 | S3-10/11,T2-06/24 | Room record C, East Theatre, capacity 120; create through factory | LectureTheatre with C, East Theatre, 120, Projector and Speakers | All assertions satisfied (Create_LectureTheatre_BuildsNamedSubtype) | Passed |
| U-02 | T2-24,S3-20 | Create an Observatory record | BookingException | All assertions satisfied (Create_UnknownRoomType_ThrowsBookingException) | Passed |
| U-03 | S3-13 | Request 30 seats in room A (capacity 30) | Suitable (null) | All assertions satisfied (CheckSuitability_ExactSeatingCapacity_ReturnsSuitable) | Passed |
| U-04 | S3-13 | Request 31 seats in A | Reason contains capacity | All assertions satisfied (CheckSuitability_OneStudentOverCapacity_ReturnsCapacityReason) | Passed |
| U-05 | S3-14 | Require Projector and Microscope in A | Reason identifies Microscope | All assertions satisfied (CheckSuitability_OneOfTwoItemsMissing_IdentifiesMissingEquipment) | Passed |
| U-06 | S3-14 | Require PROJECTOR and speakers in A | Suitable (null) | All assertions satisfied (CheckSuitability_MixedCaseEquipment_ReturnsSuitable) | Passed |
| U-07 | S3-15,T2-09 | Request 12 workstations in a 12-workstation lab | Suitable (null) | All assertions satisfied (CheckSuitability_ExactWorkstationCount_ReturnsSuitable) | Passed |
| U-08 | S3-15,T2-09 | Request 13 in the same lab | Reason identifies workstations | All assertions satisfied (CheckSuitability_OneStudentOverWorkstations_ReturnsWorkstationReason) | Passed |
| U-09 | T2-10,S3-11 | Clear the list returned by Room.Equipment | A subsequent read still contains Projector and Speakers | All assertions satisfied (Equipment_EditReturnedList_IsolatedFromRoom) | Passed |
| U-10 | S3-12/19 | Set date to 2028-02-29 | Valid (null) | All assertions satisfied (ValidateSession_LeapDay_ReturnsValid) | Passed |
| U-11 | S3-12/19 | Set date to 2027-02-29 | Reason identifies date | All assertions satisfied (ValidateSession_ImpossibleDate_ReturnsReason) | Passed |
| U-12 | S3-12/19 | Use 10:00–10:00 | Validation reason | All assertions satisfied (ValidateSession_EndEqualsStart_ReturnsReason) | Passed |
| U-13 | S3-12/19 | Use 10:00–09:59 | Validation reason | All assertions satisfied (ValidateSession_EndBeforeStart_ReturnsReason) | Passed |
| U-14 | S3-12/19 | Set student count to 0 | Validation reason | All assertions satisfied (ValidateSession_ZeroStudents_ReturnsReason) | Passed |
| U-15 | S3-12/19 | Supply a whitespace module name | Validation reason | All assertions satisfied (ValidateSession_BlankModule_ReturnsReason) | Passed |
| U-16 | S3-12/19 | Use start time 24:01 | Validation reason | All assertions satisfied (ValidateSession_InvalidClockTime_ReturnsReason) | Passed |
| U-17 | S3-16 | Compare 09:00–10:00 with 10:00–11:00 in both orders | False both ways | All assertions satisfied (Overlaps_TouchingIntervals_ReturnsFalseBothWays) | Passed |
| U-18 | S3-16 | Compare 09:00–12:00 with 10:00–11:00 in both orders | True both ways | All assertions satisfied (Overlaps_ContainedInterval_ReturnsTrueBothWays) | Passed |
| U-19 | S3-16 | Compare 09:00–10:00 with 09:59–10:59 | True | All assertions satisfied (Overlaps_OneMinuteIntersection_ReturnsTrue) | Passed |
| U-20 | S3-16 | Compare 09:00–10:00 with itself | True | All assertions satisfied (Overlaps_IdenticalIntervals_ReturnsTrue) | Passed |
| I-01 | S3-04/16/18 | Book a, then submit the same time for A | Second request throws BookingException; one saved record for A; rejection logged | All assertions satisfied (CreateBooking_RetryOccupiedRoom_PreservesFirstBooking) | Passed |
| I-02 | S3-04,T2-23 | Simulate save failure, inspect state, restore writing and retry | StorageException; zero in-memory bookings after failure; retry saves one | All assertions satisfied (CreateBooking_SaveFails_CanRetryWithoutPhantomBooking) | Passed |
| I-03 | S3-04/18,T2-08 | Use a store that rejects log writes; book B | One committed booking plus a log warning | All assertions satisfied (CreateBooking_LogFails_PreservesCommitAndReturnsWarning) | Passed |
| I-04 | S3-07,T2-19 | Sort catalogue A(30), B(20), C(30) | B,A,C returned; source order still A,B,C | All assertions satisfied (SortRoomsByCapacity_TiedRooms_PreservesOrderAndCatalogue) | Passed |
| I-05 | S3-17/18,T2-13/14/15 | Book LAB-201 in an isolated real store; dispose and reopen | Restored second session Software Design; TXT contains Booked LAB-201 | All assertions satisfied (Load_AfterSave_RestoresBookingAndLog) | Passed |

## System and acceptance

Each case begins with a new directory and the bundled seed. Within a case, successive launches share the directory. Each arrow-separated value is one line of console input. “Blank” means press Enter. S denotes a whole-system case. A checks a staff member’s stated goal through the same executable. Acceptance was exercised by replaying staff inputs. No staff sign-off was obtained. Week 9 pp. 7 and 15 support the user perspective and results table. Week 8 pp. 10–13 and 27–30 support the search/order observations in A-01.

### S-01 · Book an adjacent session and restart

**Requirements** S3-02/04/08/09/17/18; T2-01/03/05/13–15. **Status** Passed.

1. Launch with inputs `1` → `3` → `std-101` → `Design Studio` → `30` → `PROJECTOR` → `2027-01-12` → `10:00` → `11:00` → `6` → `7`. Expect exit 0 and these messages in order: `Computing Lab`, `Booking confirmed.`, `Bookings: 2`, `STD-101 | Design Studio`, `Goodbye.`.
2. Launch with inputs `6` → `7`. Expect exit 0 and these messages in order: `Bookings: 2`, `STD-101 | Design Studio`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under S-01 in [the console transcripts](../Docs/Evidence/console-results.json).

### S-02 · Reject an overlapping session and recover at the menu

**Requirements** S3-16/19; T2-22. **Status** Passed.

1. Launch with inputs `x` → `3` → `STD-101` → `Conflict` → `5` → *blank* → `2027-01-12` → `09:59` → `11:00` → `6` → `7`. Expect exit 0 and these messages in order: `Choose a number`, `Request declined.`, `overlaps Foundations`, `Bookings: 1`, `Goodbye.`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under S-02 in [the console transcripts](../Docs/Evidence/console-results.json).

### S-03 · Preserve malformed working JSON

**Requirements** T2-16/17/23; S3-20. **Status** Passed.

1. Launch with inputs `7`. Expect exit 0 and these messages in order: `Goodbye.`.
2. Replace the working JSON with the literal `{broken`. Launch with empty input. Expect exit 1 and these messages in order: `Invalid JSON`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code, and verified that the damaged file still contained the original bytes. The full output is recorded under S-03 in [the console transcripts](../Docs/Evidence/console-results.json).

### S-04 · Report missing established data

**Requirements** T2-16/23; S3-20. **Status** Passed.

1. Launch with inputs `7`. Expect exit 0 and these messages in order: `Goodbye.`.
2. Remove the working bookings.json from this test directory. Launch with empty input. Expect exit 1 and these messages in order: `saved booking file is missing`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code, and verified the missing file was not silently replaced. The full output is recorded under S-04 in [the console transcripts](../Docs/Evidence/console-results.json).

### S-05 · Correct erroneous student input and finish the same booking

**Requirements** S3-19; T2-22. **Status** Passed.

1. Launch with inputs `3` → `LAB-201` → `Testing` → `abc` → `0` → `24` → `projector` → `2027-01-12` → `09:00` → `10:00` → `7`. Expect exit 0 and these messages in order: `Enter a positive whole number.`, `Enter a positive whole number.`, `Booking confirmed.`, `Goodbye.`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under S-05 in [the console transcripts](../Docs/Evidence/console-results.json).

### A-01 · As staff, find a room by ID or partial name and compare capacities

**Requirements** S3-05/06/07; T2-20/21. **Status** Passed.

1. Launch with inputs `4` → `std-101` → `4` → `puting` → `4` → `absent99` → `5` → `7`. Expect exit 0 and these messages in order: `STD-101 | Seminar Room`, `LAB-201 | Computing Lab`, `No matching rooms.`, `STD-102 | Tutorial Room`, `LAB-201 | Computing Lab`, `STD-101 | Seminar Room`, `THE-301 | Lecture Theatre`, `Goodbye.`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under A-01 in [the console transcripts](../Docs/Evidence/console-results.json).

### A-02 · As a lecturer, check a 24-student lab, see no new booking, then reserve it

**Requirements** S3-03/04/12/15; UML-02. **Status** Passed.

1. Launch with inputs `2` → `LAB-201` → `Lab skills` → `24` → `projector` → `2027-01-12` → `09:00` → `10:00` → `6` → `3` → `LAB-201` → `Lab skills` → `24` → `projector` → `2027-01-12` → `09:00` → `10:00` → `6` → `7`. Expect exit 0 and these messages in order: `Suitable. The room is available.`, `Bookings: 1`, `Booking confirmed.`, `Bookings: 2`, `LAB-201 | Lab skills`, `Goodbye.`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under A-02 in [the console transcripts](../Docs/Evidence/console-results.json).

### A-03 · As staff, learn why the requested rooms cannot host my session

**Requirements** S3-13/14/15/19. **Status** Passed.

1. Launch with inputs `3` → `LAB-201` → `Lab` → `25` → *blank* → `2027-01-12` → `10:00` → `11:00` → `3` → `STD-102` → `Talk` → `13` → *blank* → `2027-01-12` → `10:00` → `11:00` → `3` → `THE-301` → `Talk` → `90` → `projector,piano` → `2027-01-12` → `10:00` → `11:00` → `3` → `UNKNOWN` → `Talk` → `9` → *blank* → `2027-01-12` → `10:00` → `11:00` → `6` → `7`. Expect exit 0 and these messages in order: `Insufficient workstations`, `Insufficient capacity`, `Missing required equipment: piano`, `Unknown room`, `Bookings: 1`, `Goodbye.`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under A-03 in [the console transcripts](../Docs/Evidence/console-results.json).

### A-04 · As staff, keep the first reservation after another request for its time

**Requirements** S3-16/17/18. **Status** Passed.

1. Launch with inputs `3` → `std-101` → `Design Studio` → `30` → `PROJECTOR` → `2027-01-12` → `10:00` → `11:00` → `3` → `std-101` → `Design Studio` → `30` → `PROJECTOR` → `2027-01-12` → `10:00` → `11:00` → `6` → `7`. Expect exit 0 and these messages in order: `Booking confirmed.`, `Request declined.`, `overlaps Design Studio`, `Bookings: 2`, `Goodbye.`.
2. Launch with inputs `6` → `7`. Expect exit 0 and these messages in order: `Bookings: 2`, `Design Studio`.

**Actual result** The runner observed the listed fragments in order and the expected process exit code. The full output is recorded under A-04 in [the console transcripts](../Docs/Evidence/console-results.json).
