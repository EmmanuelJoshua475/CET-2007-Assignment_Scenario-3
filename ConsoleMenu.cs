using System;
using System.Collections.Generic;
using System.IO;

namespace UniversityBooking
{
    /// <summary>Runs the staff menu and translates booking decisions into console feedback.</summary>
    internal sealed class ConsoleMenu
    {
        private readonly BookingService service;

        internal ConsoleMenu(BookingService service)
        {
            this.service = service;
        }

        internal void Run()
        {
            Console.WriteLine("University room booking");
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 View rooms     2 Check suitability     3 Create booking");
                Console.WriteLine("4 Search rooms   5 Sort by capacity      6 View bookings     7 Exit");
                try
                {
                    switch (Read("Choose 1-7").Trim())
                    {
                        case "1": DisplayRooms(service.GetRooms()); break;
                        case "2": RequestRoom(false); break;
                        case "3": RequestRoom(true); break;
                        case "4": DisplayRooms(service.SearchRooms(Read("Room ID or name"))); break;
                        case "5": DisplayRooms(service.SortRoomsByCapacity()); break;
                        case "6": DisplayBookings(); break;
                        case "7":
                            Console.WriteLine("Goodbye.");
                            return;
                        default: Console.WriteLine("Choose a number from 1 to 7."); break;
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("Input ended. Goodbye.");
                    return;
                }
                catch (BookingException error)
                {
                    Console.WriteLine("Request declined. " + error.Message);
                }
                catch (StorageException error)
                {
                    Console.WriteLine("Storage error. " + error.Message);
                }
            }
        }

        private void RequestRoom(bool create)
        {
            string roomId = Read("Room ID");
            string module = Read("Module name");
            int students;
            while (!int.TryParse(Read("Number of students"), out students) || students <= 0)
                Console.WriteLine("Enter a positive whole number.");

            string equipment = Read("Required equipment (comma-separated, or leave blank)").Trim();
            var session = new TeachingSession
            {
                ModuleName = module,
                Students = students,
                RequiredEquipment = equipment.Length == 0 ? new List<string>() : new List<string>(equipment.Split(',')),
                Date = Read("Date (yyyy-MM-dd)").Trim(),
                StartTime = Read("Start time (HH:mm)").Trim(),
                EndTime = Read("End time (HH:mm)").Trim()
            };

            if (!create)
            {
                string reason = service.CheckSuitability(roomId, session);
                Console.WriteLine(reason == null ? "Suitable. The room is available." : "Unsuitable. " + reason);
                return;
            }

            try
            {
                service.CreateBooking(roomId, session);
                Console.WriteLine("Booking confirmed. {0} | {1} | {2} {3}-{4}",
                    roomId.Trim(), module.Trim(), session.Date, session.StartTime, session.EndTime);
            }
            finally
            {
                if (!string.IsNullOrEmpty(service.LastLogWarning))
                    Console.WriteLine("Activity log warning. " + service.LastLogWarning);
            }
        }

        private static string Read(string prompt)
        {
            Console.Write(prompt + ": ");
            string line = Console.ReadLine();
            if (line == null)
                throw new EndOfStreamException();
            return line;
        }

        private static void DisplayRooms(List<Room> rooms)
        {
            if (rooms.Count == 0)
                Console.WriteLine("No matching rooms.");
            foreach (Room room in rooms)
            {
                var lab = room as ComputerLab;
                string workstations = lab == null ? "" : " | workstations " + lab.Workstations;
                Console.WriteLine("{0} | {1} | {2} | capacity {3} | equipment {4}{5}",
                    room.Id, room.Name, room.RoomType, room.Capacity, EquipmentText(room.Equipment), workstations);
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
                    session.EndTime, session.Students, EquipmentText(session.RequiredEquipment));
            }
        }

        private static string EquipmentText(List<string> items)
        {
            return items.Count == 0 ? "none" : string.Join(", ", items);
        }
    }
}
