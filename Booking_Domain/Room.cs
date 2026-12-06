using System;
using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>The seats and equipment that all teaching rooms have in common.</summary>
    public abstract class Room
    {
        private readonly List<string> equipment;

        /// <summary>Reads the shared room details from a checked catalogue record.</summary>
        protected Room(RoomRecord record)
        {
            Id = record.Id.Trim();
            Name = record.Name.Trim();
            Capacity = record.Capacity;
            equipment = BookingRules.CopyEquipment(record.Equipment);
        }

        /// <summary>The room ID used when saving a booking.</summary>
        public string Id { get; private set; }
        /// <summary>The name shown in the room list.</summary>
        public string Name { get; private set; }
        /// <summary>The number of students the room can seat.</summary>
        public int Capacity { get; private set; }
        /// <summary>A copy of the equipment list that callers can change.</summary>
        public List<string> Equipment { get { return new List<string>(equipment); } }
        /// <summary>The room type shown in the menu and stored in the catalogue.</summary>
        public abstract string RoomType { get; }

        /// <summary>Checks the session details, then checks the seats and equipment.</summary>
        /// <returns>The first problem found, or null if the room meets the session requirements.</returns>
        public virtual string CheckSuitability(TeachingSession session)
        {
            string error = BookingRules.ValidateSession(session);
            if (error != null)
                return error;
            if (session.Students > Capacity)
                return "Insufficient capacity. " + Id + " seats " + Capacity + " students.";
            foreach (string requestedItem in session.RequiredEquipment)
            {
                string equipmentName = requestedItem.Trim();
                if (!equipment.Exists(available => string.Equals(available, equipmentName, StringComparison.OrdinalIgnoreCase)))
                    return "Missing required equipment: " + equipmentName + ".";
            }
            return null;
        }

        internal virtual RoomRecord ToRoomRecord()
        {
            return new RoomRecord
            {
                Id = Id, Name = Name, RoomType = RoomType, Capacity = Capacity, Equipment = Equipment
            };
        }
    }

    /// <summary>A teaching room with the usual seat and equipment checks.</summary>
    public sealed class StandardRoom : Room
    {
        internal StandardRoom(RoomRecord record) : base(record) { }
        /// <inheritdoc/>
        public override string RoomType { get { return "Standard Room"; } }
    }

    /// <summary>A teaching room where each student needs a computer.</summary>
    public sealed class ComputerLab : Room
    {
        internal ComputerLab(RoomRecord record) : base(record)
        {
            Workstations = record.Workstations.Value;
        }

        /// <inheritdoc/>
        public override string RoomType { get { return "Computer Lab"; } }
        /// <summary>The number of workstations in the lab.</summary>
        public int Workstations { get; private set; }

        /// <summary>Checks the seats and equipment before counting workstations.</summary>
        public override string CheckSuitability(TeachingSession session)
        {
            string reason = base.CheckSuitability(session);
            if (reason != null)
                return reason;
            if (session.Students > Workstations)
                return "Insufficient workstations. " + Id + " has " + Workstations + ".";
            return null;
        }

        internal override RoomRecord ToRoomRecord()
        {
            RoomRecord record = base.ToRoomRecord();
            record.Workstations = Workstations;
            return record;
        }
    }

    /// <summary>A lecture theatre with the seating capacity listed in its room record.</summary>
    public sealed class LectureTheatre : Room
    {
        internal LectureTheatre(RoomRecord record) : base(record) { }
        /// <inheritdoc/>
        public override string RoomType { get { return "Lecture Theatre"; } }
    }
}
