using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>The details saved for one room in the JSON file.</summary>
    public sealed class RoomRecord
    {
        /// <summary>The code that identifies the room, such as LAB-201.</summary>
        public string Id { get; set; }

        /// <summary>The room name staff see in the menu.</summary>
        public string Name { get; set; }

        /// <summary>The type of room to create when the catalogue is loaded.</summary>
        public string RoomType { get; set; }

        /// <summary>How many students can sit in the room.</summary>
        public int Capacity { get; set; }

        /// <summary>The number of computers in a lab.</summary>
        public int? Workstations { get; set; }

        /// <summary>The equipment staff can use in this room.</summary>
        public List<string> Equipment { get; set; }
    }

    /// <summary>The date, times and room requirements for one teaching session.</summary>
    public sealed class TeachingSession
    {
        /// <summary>The module being taught.</summary>
        public string ModuleName { get; set; }

        /// <summary>The session date in yyyy-MM-dd format.</summary>
        public string Date { get; set; }

        /// <summary>The time the session starts, written as HH:mm.</summary>
        public string StartTime { get; set; }

        /// <summary>The time the room becomes free again, written as HH:mm.</summary>
        public string EndTime { get; set; }

        /// <summary>How many students will attend.</summary>
        public int Students { get; set; }

        /// <summary>The equipment the session needs.</summary>
        public List<string> RequiredEquipment { get; set; }
    }

    /// <summary>A teaching session booked into a particular room.</summary>
    public sealed class Booking
    {
        /// <summary>The ID of the room reserved for this session.</summary>
        public string RoomId { get; set; }

        /// <summary>The details of the class using the room.</summary>
        public TeachingSession Session { get; set; }
    }

    /// <summary>The rooms and bookings stored together in the JSON file.</summary>
    public sealed class BookingData
    {
        /// <summary>The rooms in the order they appear in the file.</summary>
        public List<RoomRecord> Rooms { get; set; }

        /// <summary>The sessions booked into those rooms.</summary>
        public List<Booking> Bookings { get; set; }
    }
}
