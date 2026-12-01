using System;

namespace UniversityBooking
{
    /// <summary>Builds the appropriate room subtype for a catalogue record.</summary>
    public static class RoomFactory
    {
        /// <summary>Checks required catalogue fields and constructs the named room type.</summary>
        /// <exception cref="BookingException">The record is incomplete, unsupported or invalid.</exception>
        public static Room Create(RoomRecord record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.Id) || string.IsNullOrWhiteSpace(record.Name))
                throw new BookingException("Each room needs an ID and a name.");
            if (record.Capacity <= 0)
                throw new BookingException("Room " + record.Id + " must have positive capacity.");
            if (record.Equipment == null || record.Equipment.Exists(string.IsNullOrWhiteSpace))
                throw new BookingException("Room " + record.Id + " needs an equipment list with valid names.");

            string type = (record.RoomType ?? "").Trim();
            if (type.Equals("Computer Lab", StringComparison.OrdinalIgnoreCase))
            {
                if (!record.Workstations.HasValue || record.Workstations.Value < 0)
                    throw new BookingException("Computer lab " + record.Id + " needs a non-negative workstation count.");
                return new ComputerLab(record);
            }
            if (type.Equals("Standard Room", StringComparison.OrdinalIgnoreCase))
                return new StandardRoom(record);
            if (type.Equals("Lecture Theatre", StringComparison.OrdinalIgnoreCase))
                return new LectureTheatre(record);
            throw new BookingException("Unknown room type '" + type + "' for " + record.Id + ".");
        }
    }
}
