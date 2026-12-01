using System;
using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>A room with fixed seating and equipment from the catalogue.</summary>
    public abstract class Room
    {
        private readonly List<string> equipment;

        /// <summary>Initialises common room information from a validated catalogue record.</summary>
        protected Room(RoomRecord record)
        {
            Id = record.Id.Trim();
            Name = record.Name.Trim();
            Capacity = record.Capacity;
            equipment = BookingRules.CopyEquipment(record.Equipment);
        }

        /// <summary>Gets the identifier used by booking records.</summary>
        public string Id { get; private set; }
        /// <summary>Gets the room name displayed to staff.</summary>
        public string Name { get; private set; }
        /// <summary>Gets the room's student seating capacity.</summary>
        public int Capacity { get; private set; }
        /// <summary>Gets a copy of the room's equipment list.</summary>
        public List<string> Equipment { get { return new List<string>(equipment); } }
        /// <summary>Gets the type label used in the catalogue and on screen.</summary>
        public abstract string RoomType { get; }

        /// <summary>Checks the session details, room capacity and all requested equipment.</summary>
        /// <returns>The first reason the room is unsuitable, or null when it meets these requirements.</returns>
        public virtual string CheckSuitability(TeachingSession session)
        {
            string error = BookingRules.ValidateSession(session);
            if (error != null)
                return error;
            if (session.Students > Capacity)
                return "Insufficient capacity. " + Id + " seats " + Capacity + " students.";
            foreach (string required in session.RequiredEquipment)
            {
                string item = required.Trim();
                if (!equipment.Exists(available => string.Equals(available, item, StringComparison.OrdinalIgnoreCase)))
                    return "Missing required equipment: " + item + ".";
            }
            return null;
        }

        internal virtual RoomRecord ToRecord()
        {
            return new RoomRecord
            {
                Id = Id, Name = Name, RoomType = RoomType, Capacity = Capacity, Equipment = Equipment
            };
        }
    }

    /// <summary>A general teaching room.</summary>
    public sealed class StandardRoom : Room
    {
        internal StandardRoom(RoomRecord record) : base(record) { }
        /// <inheritdoc/>
        public override string RoomType { get { return "Standard Room"; } }
    }

    /// <summary>A teaching room in which each attending student needs one workstation.</summary>
    public sealed class ComputerLab : Room
    {
        internal ComputerLab(RoomRecord record) : base(record)
        {
            Workstations = record.Workstations.Value;
        }

        /// <inheritdoc/>
        public override string RoomType { get { return "Computer Lab"; } }
        /// <summary>Gets the number of available workstations.</summary>
        public int Workstations { get; private set; }

        /// <summary>Checks the common requirements and one workstation per student.</summary>
        public override string CheckSuitability(TeachingSession session)
        {
            string reason = base.CheckSuitability(session);
            if (reason != null)
                return reason;
            if (session.Students > Workstations)
                return "Insufficient workstations. " + Id + " has " + Workstations + ".";
            return null;
        }

        internal override RoomRecord ToRecord()
        {
            RoomRecord record = base.ToRecord();
            record.Workstations = Workstations;
            return record;
        }
    }

    /// <summary>A lecture theatre with its own catalogue capacity.</summary>
    public sealed class LectureTheatre : Room
    {
        internal LectureTheatre(RoomRecord record) : base(record) { }
        /// <inheritdoc/>
        public override string RoomType { get { return "Lecture Theatre"; } }
    }
}
