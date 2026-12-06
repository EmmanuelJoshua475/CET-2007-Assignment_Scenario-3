# Design and implementation notes

## Design before implementation

The staff member uses seven console actions (Scenario 3, pp. 4–5). A single booking request follows this sequence: staff → console → BookingService → Room suitability → existing bookings → IBookingStore.Save → activity log → confirmation. A refusal returns its reason before saving. Viewing suitability performs the same checks on the same session without registering a booking. The diagrams will show the main classes and a concrete booking sequence (Task 1, p. 5).

| Design decision | Why it fits this system | Teaching evidence (PDF pages) |
|---|---|---|
| Console and minimal Main | Staff use a menu. Program starts the application, while ConsoleMenu prompts, displays results and recovers from input errors. | W1 pp. 3–4, W4 pp. 21–26, W7 pp. 8–10 |
| Abstract Room family | StandardRoom, ComputerLab and LectureTheatre share identity, name, capacity and equipment. A lab also checks its workstation count. Theatre capacity comes from its record. | W2 pp. 4–10, W3 pp. 13–25 |
| Factory | Turn a room type in JSON into a concrete Room in one place. Check unknown types on loading. Dispatch suitability through the Room base reference. | W5 pp. 22–25, W3 pp. 14–18 |
| Typed records and store interface | A BookingData snapshot contains room records and bookings. Each Booking refers to one room by stable ID and one TeachingSession. Load domain rooms via the factory. Constructor-injected IBookingStore isolates persistence in tests. | W6 pp. 15–24, W7 pp. 14–23, W10 pp. 10–16 |
| Search and sort | Linear search checks each room for an exact ID or partial name match. Bubble sort compares neighbouring rooms by capacity and swaps them when the larger room comes first. Equal capacities keep their order. Sorting a copy preserves catalogue order. A pass with no swaps ends the sort early. Worst-case time is O(n²), with O(n) storage for the returned copy. | W8 pp. 10–13, 21–26, W6 pp. 18–23 |
| Booking boundaries | Check every required item, accept equal capacity/workstations and reject a positive-duration intersection for the same room and date. End-to-start adjacency is permitted. Trim text and compare identifiers/equipment ignoring case. Exact ID or partial name supports staff search. | Scenario p. 5 supplies the constraints. W4 pp. 12–15, W8 pp. 10–13 and W9 pp. 14–17, 33–35 support the validation, lookup and boundary checks. |
| Durable changes | Keep the seed separate from working JSON. Validate read data, stage a new snapshot, replace after a complete write, then publish the in-memory result. Single-writer access prevents conflicting updates. Report log failure separately from the booking outcome. | W7 pp. 8–12, 23–34 and W4 pp. 21–25 inform the file handling. Staging and writer exclusion are file-operation details for preserving saved bookings. |
| Test and debug | MSTest covers rules and collaborations. Real console transcripts check workflow and staff-visible outcomes. Use Test Explorer, Locals/Watch and Call Stack to investigate a failing assertion. Release build and test form the local and CI checks. | W9 pp. 7, 15–35, 40–52, W10 pp. 5–20, 34–50 |

## Data and scope

No standalone room roster or historical booking file was among the eleven named PDFs. The delivered starter records are illustrative teaching data. Actual departmental records can replace them using the documented JSON format. A session uses one calendar date, positive student count and 24-hour minute times. Past dates are valid historical data. The brief sets no minimum size for a lecture theatre, no fixed opening hours and no user accounts. These choices keep the booking checks tied to the stated rules.

The student explains and justifies the design pattern in their own screencast (Task 2, p. 6). Week 9 p. 7 supplies the acceptance definition and p. 15 the case-record format. Week 8 supplies observable search and sort examples.
