using System;

namespace UniversityBooking
{
    /// <summary>Creates the kind of room named in the catalogue.</summary>
    public static class RoomFactory
    {
        /// <summary>Checks the room details before creating the room.</summary>
        /// <exception cref="BookingException">The record is missing a required value or contains invalid room details.</exception>
        public static Room Create(RoomRecord record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.Id) || string.IsNullOrWhiteSpace(record.Name))
                throw new BookingException("Enter both an ID and a name for each room.");
            if (record.Capacity <= 0)
                throw new BookingException("Room " + record.Id + " must have at least one seat.");
            if (record.Equipment == null || record.Equipment.Exists(string.IsNullOrWhiteSpace))
                throw new BookingException("Room " + record.Id + " needs an equipment list with a name for each item.");

            string roomType = (record.RoomType ?? "").Trim();
            if (roomType.Equals("Computer Lab", StringComparison.OrdinalIgnoreCase))
            {
                if (!record.Workstations.HasValue || record.Workstations.Value < 0)
                    throw new BookingException("Computer lab " + record.Id + " needs a workstation count of zero or more.");
                return new ComputerLab(record);
            }
            if (roomType.Equals("Standard Room", StringComparison.OrdinalIgnoreCase))
                return new StandardRoom(record);
            if (roomType.Equals("Lecture Theatre", StringComparison.OrdinalIgnoreCase))
                return new LectureTheatre(record);
            throw new BookingException("Unknown room type '" + roomType + "' for " + record.Id + ".");
        }
    }
}
