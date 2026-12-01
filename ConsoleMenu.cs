using System;
using System.Collections.Generic;
using System.IO;

namespace UniversityBooking
{
    /// <summary>Shows the room menu and asks staff for the details of a session.</summary>
    internal sealed class RoomBookingMenu
    {
        private BookingService service;

        internal RoomBookingMenu(BookingService service)
        {
            this.service = service;
        }

        internal void Run()
        {
            Console.WriteLine("University room booking");
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 List rooms     2 Check a room          3 Book a room");
                Console.WriteLine("4 Find rooms     5 Sort by seats         6 List bookings     7 Exit");
                try
                {
                    switch (ReadAnswer("Menu choice (1-7)").Trim())
                    {
                        case "1": DisplayRooms(service.GetRooms()); break;
                        case "2": CheckOrBookRoom(false); break;
                        case "3": CheckOrBookRoom(true); break;
                        case "4": DisplayRooms(service.SearchRooms(ReadAnswer("Room ID or part of its name"))); break;
                        case "5": DisplayRooms(service.SortRoomsByCapacity()); break;
                        case "6": DisplayBookings(); break;
                        case "7":
                            Console.WriteLine("Goodbye.");
                            return;
                        default: Console.WriteLine("Choose a number between 1 and 7."); break;
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("No more input. Goodbye.");
                    return;
                }
                catch (BookingException error)
                {
                    Console.WriteLine("Request declined. " + error.Message);
                }
                catch (StorageException error)
                {
                    Console.WriteLine("Could not access the booking files. " + error.Message);
                }
            }
        }

        private void CheckOrBookRoom(bool saveBooking)
        {
            string roomId = ReadAnswer("Room ID");
            string moduleName = ReadAnswer("Module name");
            int studentCount;
            while (!int.TryParse(ReadAnswer("Number of students"), out studentCount) || studentCount <= 0)
                Console.WriteLine("Enter a positive whole number.");

            string equipmentInput = ReadAnswer("Equipment needed (separate items with commas, or leave blank)").Trim();
            var session = new TeachingSession
            {
                ModuleName = moduleName,
                Students = studentCount,
                RequiredEquipment = equipmentInput.Length == 0 ? new List<string>() : new List<string>(equipmentInput.Split(',')),
                Date = ReadAnswer("Session date (yyyy-MM-dd)").Trim(),
                StartTime = ReadAnswer("Start time (HH:mm)").Trim(),
                EndTime = ReadAnswer("End time (HH:mm)").Trim()
            };

            if (!saveBooking)
            {
                string reason = service.CheckSuitability(roomId, session);
                Console.WriteLine(reason == null ? "Suitable. The room is available." : "This room cannot be booked for this session. " + reason);
                return;
            }

            try
            {
                service.CreateBooking(roomId, session);
                Console.WriteLine("Booking confirmed. {0} | {1} | {2} {3}-{4}",
                    roomId.Trim(), moduleName.Trim(), session.Date, session.StartTime, session.EndTime);
            }
            finally
            {
                if (!string.IsNullOrEmpty(service.LastLogWarning))
                    Console.WriteLine("Could not write to the activity log. " + service.LastLogWarning);
            }
        }

        private static string ReadAnswer(string prompt)
        {
            Console.Write(prompt + ": ");
            string answer = Console.ReadLine();
            if (answer == null)
                throw new EndOfStreamException();
            return answer;
        }

        private static void DisplayRooms(List<Room> rooms)
        {
            if (rooms.Count == 0)
                Console.WriteLine("No matching rooms.");
            foreach (Room room in rooms)
            {
                var lab = room as ComputerLab;
                string workstationText = lab == null ? "" : " | workstations " + lab.Workstations;
                Console.WriteLine("{0} | {1} | {2} | capacity {3} | equipment {4}{5}",
                    room.Id, room.Name, room.RoomType, room.Capacity, FormatEquipment(room.Equipment), workstationText);
            }
        }

        private void DisplayBookings()
        {
            List<Booking> bookings = service.GetBookings();
            Console.WriteLine("Bookings: " + bookings.Count);
            foreach (Booking booking in bookings)
            {
                TeachingSession session = booking.Session;
                Console.WriteLine("{0} | {1} | {2} {3}-{4} | students {5} | equipment {6}",
                    booking.RoomId, session.ModuleName, session.Date, session.StartTime,
                    session.EndTime, session.Students, FormatEquipment(session.RequiredEquipment));
            }
        }

        private static string FormatEquipment(List<string> equipmentNames)
        {
            return equipmentNames.Count == 0 ? "none" : string.Join(", ", equipmentNames);
        }
    }
}
