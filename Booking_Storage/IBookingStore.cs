namespace UniversityBooking
{
    /// <summary>Reads and saves the room catalogue and keeps a log of booking attempts.</summary>
    public interface IBookingStore
    {
        /// <summary>Reads the rooms and their bookings.</summary>
        /// <returns>The rooms and bookings for the booking service to check.</returns>
        /// <exception cref="StorageException">The store could not read the catalogue.</exception>
        BookingData Load();

        /// <summary>Saves the full list of rooms and bookings together.</summary>
        /// <param name="data">The catalogue with the booking changes included.</param>
        /// <exception cref="StorageException">The store could not save the catalogue.</exception>
        void Save(BookingData data);

        /// <summary>Adds one booking outcome to the activity log.</summary>
        /// <param name="message">The booking outcome to write.</param>
        /// <exception cref="StorageException">The store could not add the entry to the log.</exception>
        void WriteLog(string message);
    }
}
