using System.Collections.Generic;
using UniversityBooking;

namespace UniversityBookingTests
{
    internal static class TestData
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

    // The store double exercises BookingService without touching disk or sharing state between tests.
    internal sealed class MemoryStore : IBookingStore
    {
        public BookingData Data { get; set; } = TestData.Catalogue();
        public bool FailSave { get; set; }
        public bool FailLog { get; set; }
        public List<string> Log { get; } = new List<string>();

        public BookingData Load() { return Data; }

        public void Save(BookingData data)
        {
            if (FailSave) throw new StorageException("Fixture could not save.");
            Data = data;
        }

        public void WriteLog(string message)
        {
            if (FailLog) throw new StorageException("Fixture could not append.");
            Log.Add(message);
        }
    }
}
