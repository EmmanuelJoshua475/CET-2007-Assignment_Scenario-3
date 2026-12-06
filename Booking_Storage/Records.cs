using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>Room description in the JSON catalogue.</summary>
    public sealed class RoomRecord
    {
        /// <summary>Unique university room identifier.</summary>
        public string Id { get; set; }

        /// <summary>Name shown in the staff directory.</summary>
        public string Name { get; set; }

        /// <summary>Room category used by the room factory.</summary>
        public string RoomType { get; set; }

        /// <summary>Number of student seats.</summary>
        public int Capacity { get; set; }

        /// <summary>Available workstations for a computer lab.</summary>
        public int? Workstations { get; set; }

        /// <summary>Equipment available for teaching in the room.</summary>
        public List<string> Equipment { get; set; }
    }

    /// <summary>Teaching requirements and the requested time interval on one day.</summary>
    public sealed class TeachingSession
    {
        /// <summary>Module for which staff need the room.</summary>
        public string ModuleName { get; set; }

        /// <summary>Calendar date in yyyy-MM-dd form.</summary>
        public string Date { get; set; }

        /// <summary>Inclusive starting time in 24-hour HH:mm form.</summary>
        public string StartTime { get; set; }

        /// <summary>Exclusive finishing time in 24-hour HH:mm form.</summary>
        public string EndTime { get; set; }

        /// <summary>Number of students who need places.</summary>
        public int Students { get; set; }

        /// <summary>Equipment needed for this session.</summary>
        public List<string> RequiredEquipment { get; set; }
    }

    /// <summary>An accepted teaching session and the identifier of its reserved room.</summary>
    public sealed class Booking
    {
        /// <summary>Identifier matching a room in the catalogue.</summary>
        public string RoomId { get; set; }

        /// <summary>The scheduled teaching session.</summary>
        public TeachingSession Session { get; set; }
    }

    /// <summary>One JSON document containing the room directory and its bookings.</summary>
    public sealed class BookingData
    {
        /// <summary>Room records in catalogue order.</summary>
        public List<RoomRecord> Rooms { get; set; }

        /// <summary>Reservations referring to the room directory.</summary>
        public List<Booking> Bookings { get; set; }
    }
}
