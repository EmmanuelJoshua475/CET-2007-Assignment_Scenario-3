using System;
using System.Collections.Generic;
using System.Globalization;

namespace UniversityBooking
{
    /// <summary>Checks session input and compares teaching intervals on one calendar day.</summary>
    public static class BookingRules
    {
        /// <summary>Returns the first input error, or null when a session is well formed.</summary>
        public static string ValidateSession(TeachingSession session)
        {
            if (session == null)
                return "Teaching session details are required.";
            if (string.IsNullOrWhiteSpace(session.ModuleName))
                return "Enter a module name.";
            if (session.Students <= 0)
                return "The number of students must be positive.";
            if (session.RequiredEquipment == null)
                return "Provide the required equipment list. Use an empty list if none is needed.";
            if (session.RequiredEquipment.Exists(string.IsNullOrWhiteSpace))
                return "Equipment names cannot be blank.";

            DateTime date;
            if (!DateTime.TryParseExact(session.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
                return "Enter a valid date in yyyy-MM-dd format.";

            return CheckTimes(session.StartTime, session.EndTime);
        }

        /// <summary>Checks whether two same-day time intervals share any occupied minutes.</summary>
        /// <param name="startA">Start of the first interval in HH:mm format.</param>
        /// <param name="endA">End of the first interval in HH:mm format.</param>
        /// <param name="startB">Start of the second interval in HH:mm format.</param>
        /// <param name="endB">End of the second interval in HH:mm format.</param>
        /// <returns>True for an intersection. Intervals touching at an endpoint are adjacent.</returns>
        /// <exception cref="BookingException">A time is malformed or an interval has no positive duration.</exception>
        public static bool Overlaps(string startA, string endA, string startB, string endB)
        {
            string error = CheckTimes(startA, endA) ?? CheckTimes(startB, endB);
            if (error != null)
                throw new BookingException(error);

            // Zero-padded 24-hour times compare in chronological order.
            return string.CompareOrdinal(startA, endB) < 0 && string.CompareOrdinal(startB, endA) < 0;
        }

        private static string CheckTimes(string start, string end)
        {
            DateTime startValue;
            DateTime endValue;
            if (!DateTime.TryParseExact(start, "HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out startValue) ||
                !DateTime.TryParseExact(end, "HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out endValue))
                return "Enter valid start and end times in HH:mm format.";
            if (endValue.TimeOfDay <= startValue.TimeOfDay)
                return "The end time must be later than the start time on the same date.";
            return null;
        }

        internal static List<string> CopyEquipment(List<string> items)
        {
            List<string> copy = new List<string>();
            foreach (string item in items)
                copy.Add(item.Trim());
            return copy;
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
