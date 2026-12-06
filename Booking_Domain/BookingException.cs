using System;

namespace UniversityBooking
{
    /// <summary>Identifies a room record or booking request that breaks a booking rule.</summary>
    public sealed class BookingException : Exception
    {
        /// <summary>Creates an exception with a reason suitable for the staff member.</summary>
        public BookingException(string message) : base(message) { }
    }
}
