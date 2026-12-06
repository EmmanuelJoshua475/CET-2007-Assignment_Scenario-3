using System;
using System.Collections.Generic;
using System.Globalization;

namespace UniversityBooking
{
    /// <summary>Checks session details and whether two sessions on the same day overlap.</summary>
    public static class BookingRules
    {
        /// <summary>Returns the first problem with the session, or null if the details are valid.</summary>
        public static string ValidateSession(TeachingSession session)
        {
            if (session == null)
                return "Enter the details of the teaching session.";
            if (string.IsNullOrWhiteSpace(session.ModuleName))
                return "Enter the name of the module.";
            if (session.Students <= 0)
                return "A session needs at least one student.";
            if (session.RequiredEquipment == null)
                return "Include an equipment list. Leave it empty if the class needs nothing.";
            if (session.RequiredEquipment.Exists(string.IsNullOrWhiteSpace))
                return "Give each item of equipment a name.";

            DateTime date;
            if (!DateTime.TryParseExact(session.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
                return "Enter the session date as yyyy-MM-dd.";

            return CheckSessionTimes(session.StartTime, session.EndTime);
        }

        /// <summary>Checks whether two sessions on the same day use any of the same minutes.</summary>
        /// <param name="startA">Start time of the first session in HH:mm format.</param>
        /// <param name="endA">End time of the first session in HH:mm format.</param>
        /// <param name="startB">Start time of the second session in HH:mm format.</param>
        /// <param name="endB">End time of the second session in HH:mm format.</param>
        /// <returns>True if the sessions overlap. One can start as soon as the other ends.</returns>
        /// <exception cref="BookingException">A time is invalid or a session ends at or before its start.</exception>
        public static bool Overlaps(string startA, string endA, string startB, string endB)
        {
            string error = CheckSessionTimes(startA, endA) ?? CheckSessionTimes(startB, endB);
            if (error != null)
                throw new BookingException(error);

            // HH:mm always has two digits for each part, so the strings sort in time order.
            return string.CompareOrdinal(startA, endB) < 0 && string.CompareOrdinal(startB, endA) < 0;
        }

        private static string CheckSessionTimes(string start, string end)
        {
            DateTime parsedStart;
            DateTime parsedEnd;
            if (!DateTime.TryParseExact(start, "HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out parsedStart) ||
                !DateTime.TryParseExact(end, "HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out parsedEnd))
                return "Use HH:mm for both the start and end times.";
            if (parsedEnd.TimeOfDay <= parsedStart.TimeOfDay)
                return "The session must end after it starts, on the same day.";
            return null;
        }

        internal static List<string> CopyEquipment(List<string> equipmentNames)
        {
            List<string> trimmedNames = new List<string>();
            foreach (string item in equipmentNames)
                trimmedNames.Add(item.Trim());
            return trimmedNames;
        }

        internal static TeachingSession CopySession(TeachingSession session)
        {
            return new TeachingSession
            {
                ModuleName = session.ModuleName.Trim(),
                Students = session.Students,
                RequiredEquipment = CopyEquipment(session.RequiredEquipment),
                Date = session.Date,
                StartTime = session.StartTime,
                EndTime = session.EndTime
            };
        }
    }
}
