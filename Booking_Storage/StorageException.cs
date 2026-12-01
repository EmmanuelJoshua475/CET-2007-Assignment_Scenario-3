using System;

namespace UniversityBooking
{
    /// <summary>A storage failure that can be reported to the person using the console.</summary>
    public sealed class StorageException : Exception
    {
        /// <summary>Describe a storage problem and the action staff can take.</summary>
        public StorageException(string message) : base(message) { }

        /// <summary>Describe a storage failure while retaining its cause for debugging.</summary>
        public StorageException(string message, Exception cause) : base(message, cause) { }
    }
}
