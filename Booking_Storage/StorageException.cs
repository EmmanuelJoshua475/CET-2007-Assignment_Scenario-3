using System;

namespace UniversityBooking
{
    /// <summary>Reports a problem with the booking files.</summary>
    public sealed class StorageException : Exception
    {
        /// <summary>Uses the supplied message to explain the file problem.</summary>
        public StorageException(string message) : base(message) { }

        /// <summary>Keeps the original error alongside the message shown to staff.</summary>
        public StorageException(string message, Exception cause) : base(message, cause) { }
    }
}
