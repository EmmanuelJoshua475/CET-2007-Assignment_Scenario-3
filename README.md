# University Room Booking System

For Scenario 3 of my CET 2007 assignment, I developed a C# console application that university staff can use to book rooms for teaching sessions.

## Purpose of the application

A lecturer might find a room with enough seats for a class and still have a problem if the room is missing a projector or is already booked. I wanted staff to be able to check all of this before making a booking.

Staff can search for a room by its ID or name, list rooms in order of capacity and view existing bookings. When they select a room, the program checks the class size, equipment and timetable. If the room is unsuitable, it explains why.

## Design choices for the program

### Classes and inheritance

I created an abstract class called `Room` because every room has an ID, a name, a seating capacity and a list of equipment. `StandardRoom`, `ComputerLab` and `LectureTheatre` all inherit these details from [Room](Booking_Domain/Room.cs). I added the `Workstations` property to `ComputerLab` because that is the only room type where each student needs a computer.

### Polymorphism

I made `CheckSuitability()` a virtual method in `Room` so that a room type can change how it checks a session. Standard rooms and lecture theatres use the checks in the base class. A computer lab overrides the method, runs the same checks and then compares the number of students with the number of workstations.

For example, `LAB-201` has 30 seats but only 24 computers. A class of 25 would fit in the room, but one student would be without a computer. The lab rejects the request even though there are five spare seats.

### Interfaces and encapsulation

I used the [IBookingStore](Booking_Storage/IBookingStore.cs) interface to keep file handling separate from the booking rules. It defines `Load()`, `Save()` and `WriteLog()`. The application uses `JsonBookingStore`, while my [booking tests](BookingTests/BookingServiceTests.cs) can use an in-memory store to check what happens when a save fails.

I gave `Id`, `Name` and `Capacity` private setters so the menu can display those values without changing them. I also return a copy of the equipment list. Removing a projector from that copy would leave the room’s own list unchanged.

### Design patterns

I used the **Simple Factory** pattern in [RoomFactory](Booking_Domain/RoomFactory.cs). When the program loads a room from JSON, `RoomFactory.Create()` reads its `RoomType` and creates the matching object. This keeps the code for choosing between the three room types in one place.

I used the **Singleton** pattern for [ActivityLogger](Booking_Storage/ActivityLogger.cs). Its constructor is private, and `ActivityLogger.Instance` gives the program the same logger each time. It adds a timestamp to each entry in `activity.txt`, including successful bookings and the reasons for rejected requests.

### Searching and sorting algorithms

I used a linear search in `SearchRooms()` because a search can match more than one room. For example, entering `Room` finds both the Seminar Room and the Tutorial Room. Entering the full ID `STD-101` finds just the Seminar Room.

In `SortRoomsByCapacity()`, I used bubble sort to compare neighbouring rooms and swap them if the larger one comes first. I sorted a copy of the list so staff can still see the original order when they choose **List rooms**.

### Preventing double bookings

In [BookingService](Booking_Domain/BookingService.cs), I check existing bookings for the same room on the same date. The sample timetable has a Foundations class in `STD-101` from 09:00 to 10:00. A second class starting at 09:59 would clash with Foundations, but a 10:00 start is fine because the first class has finished.

### Error handling and exceptions

I used `int.TryParse()` to check the number of students. If someone enters a word, zero or a negative number, the menu asks again.

I used `BookingException` for problems such as a clash and `StorageException` for problems reading or saving files. The program saves the booking to `bookings.json` before confirming it. If the save fails, the slot stays free so staff can try again.

## How to run the program

1. Clone the repository or download and extract the whole ZIP folder.
2. Open [UniversityBooking.sln](UniversityBooking.sln) in Visual Studio 2026 on Windows with the **.NET desktop development** workload and **.NET Framework 4.8 targeting pack** installed.
3. In Solution Explorer, right-click the solution and select **Restore NuGet Packages**. Then right-click **University Room Booking** and select **Set as Startup Project**.
4. Press **F5** or click the green **Start** button to open the console menu.

To try a booking with the [sample data](Booking%20Data/Available_Rooms.json), choose **2 – Check a room**. Enter `STD-101`, `Design Studio`, `30`, `projector`, `2027-01-12`, `10:00` and `11:00` in that order.

Checking the room leaves it free. Choose **3 – Book a room** and enter the same details to reserve it. Close the program with **7**, run it again and choose **6 – List bookings**. You should see both Foundations and Design Studio because the program reloads the saved bookings from the `BookingData` folder.
