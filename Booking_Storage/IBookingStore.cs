namespace UniversityBooking
{
    /// <summary>Loads and saves booking snapshots and records activity for staff.</summary>
    public interface IBookingStore
    {
        /// <summary>Read the room directory and its reservations.</summary>
        /// <returns>The data to validate before use.</returns>
        /// <exception cref="StorageException">The stored data cannot be read.</exception>
        BookingData Load();

        /// <summary>Commit a complete validated snapshot.</summary>
        /// <param name="data">The room directory and bookings after the proposed change.</param>
        /// <exception cref="StorageException">The snapshot could not be committed.</exception>
        void Save(BookingData data);

        /// <summary>Append one booking activity to the text log.</summary>
        /// <param name="message">The outcome to record.</param>
        /// <exception cref="StorageException">The activity log could not be written.</exception>
        void WriteLog(string message);
    }
}
