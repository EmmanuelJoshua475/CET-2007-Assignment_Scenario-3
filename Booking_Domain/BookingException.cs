using System;

namespace UniversityBooking
{
    /// <summary>Reports a room or session that fails a booking check.</summary>
    public sealed class BookingException : Exception
    {
        /// <summary>Keeps the reason for the failed check so the menu can show it.</summary>
        public BookingException(string message) : base(message) { }
    }
}
