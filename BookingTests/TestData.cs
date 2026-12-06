using System.Collections.Generic;
using UniversityBooking;

namespace UniversityBookingTests
{
    internal static class BookingExamples
    {
        public static TeachingSession Session(int students = 12, string start = "10:00", string end = "11:00")
        {
            return new TeachingSession
            {
                ModuleName = "Software Design", Students = students,
                Date = "2027-01-12", StartTime = start, EndTime = end,
                RequiredEquipment = new List<string> { "Projector" }
            };
        }

        public static RoomRecord Room(string id = "A", string name = "North Studio", int capacity = 30,
            string type = "Standard Room", int? workstations = null)
        {
            return new RoomRecord
            {
                Id = id, Name = name, Capacity = capacity, RoomType = type,
                Equipment = new List<string> { "Projector", "Speakers" }, Workstations = workstations
            };
        }

        public static BookingData Catalogue()
        {
            return new BookingData
            {
                Rooms = new List<RoomRecord> {
                    Room(), Room("B", "South Lab", 20, "Computer Lab", 12),
                    Room("C", "East Theatre", 30, "Lecture Theatre")
                },
                Bookings = new List<Booking>()
            };
        }
    }

    // Each test gets its own rooms, bookings and log entries in memory.
    internal sealed class InMemoryBookingStore : IBookingStore
    {
        public BookingData SavedCatalogue { get; set; } = BookingExamples.Catalogue();
        public bool FailSave { get; set; }
        public bool FailLog { get; set; }
        public List<string> LogEntries { get; } = new List<string>();

        public BookingData Load() { return SavedCatalogue; }

        public void Save(BookingData data)
        {
            if (FailSave) throw new StorageException("The test store could not save the bookings.");
            SavedCatalogue = data;
        }

        public void WriteLog(string message)
        {
            if (FailLog) throw new StorageException("The test store could not write the log entry.");
            LogEntries.Add(message);
        }
    }
}
