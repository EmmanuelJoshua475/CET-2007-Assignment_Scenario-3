using System;
using System.IO;
using System.Security;
using System.Text;
using System.Text.Json;

namespace UniversityBooking
{
    /// <summary>Keeps rooms and bookings in a JSON file that one staff session can open at a time.</summary>
    public sealed class JsonBookingStore : IBookingStore, IDisposable
    {
        private readonly string bookingFilePath;
        private readonly string logPath;
        private readonly string seedPath;
        private readonly FileStream sessionLock;
        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        private string lastKnownJson;

        /// <summary>Locks the booking folder. Load reads the saved file or sets it up on first use.</summary>
        /// <param name="workingDirectory">Folder for the saved bookings and activity log.</param>
        /// <param name="seedFile">JSON file to copy when the folder is used for the first time.</param>
        /// <exception cref="StorageException">The folder cannot be opened or another booking session is using it.</exception>
        public JsonBookingStore(string workingDirectory, string seedFile)
        {
            try
            {
                Directory.CreateDirectory(workingDirectory);
                bookingFilePath = Path.Combine(workingDirectory, "bookings.json");
                logPath = Path.Combine(workingDirectory, "activity.txt");
                seedPath = seedFile;
                string lockPath = Path.Combine(workingDirectory, "booking-store.lock");
                sessionLock = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Cannot open the booking folder '" + workingDirectory +
                    "'. Close any other session using this folder and check that you can write to it. " + ex.Message, ex);
            }
        }

        /// <inheritdoc/>
        public BookingData Load()
        {
            lastKnownJson = null;
            string sourcePath = bookingFilePath;
            try
            {
                string json;
                bool usingStarterFile = false;
                try
                {
                    json = File.ReadAllText(bookingFilePath);
                }
                catch (FileNotFoundException)
                {
                    // A byte in the lock file means this folder already had a booking file.
                    if (sessionLock.Length > 0)
                        throw new StorageException("The saved booking file is missing. Restore '" + bookingFilePath + "' from a backup.");

                    usingStarterFile = true;
                    sourcePath = seedPath;
                    json = File.ReadAllText(seedPath);
                }

                BookingData data = JsonSerializer.Deserialize<BookingData>(json);
                if (data == null || data.Rooms == null || data.Bookings == null)
                    throw new StorageException("Invalid booking data in '" + sourcePath + "'. The JSON file needs a Rooms list and a Bookings list.");

                if (usingStarterFile)
                    WriteBookingFile(json, false);
                if (sessionLock.Length == 0)
                {
                    sessionLock.WriteByte(1);
                    sessionLock.Flush(true);
                }
                lastKnownJson = json;
                return data;
            }
            catch (JsonException ex)
            {
                throw new StorageException("Invalid JSON in '" + sourcePath + "'. Check the JSON or restore a backup. " + ex.Message, ex);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Cannot load booking data from '" + sourcePath +
                    "' into '" + bookingFilePath + "'. Check that you can read the source file and write to the booking folder. " + ex.Message, ex);
            }
        }

        /// <inheritdoc/>
        public void Save(BookingData data)
        {
            if (lastKnownJson == null)
                throw new StorageException("Open and load the booking file before saving changes.");

            try
            {
                // Check for edits made outside the program before overwriting the file.
                if (!string.Equals(File.ReadAllText(bookingFilePath), lastKnownJson, StringComparison.Ordinal))
                    throw new StorageException("The booking file changed after it was loaded. Restart and check it before booking.");

                string json = JsonSerializer.Serialize(data, jsonOptions);
                WriteBookingFile(json, true);
                lastKnownJson = json;
            }
            catch (Exception ex) when (IsFileError(ex) || ex is JsonException)
            {
                throw new StorageException("Cannot save '" + bookingFilePath +
                    "'. Check that the file exists and that you can write to its folder. " + ex.Message, ex);
            }
        }

        private void WriteBookingFile(string json, bool replaceExistingFile)
        {
            // Write the temporary file in the same folder so it can be moved into place.
            string temporaryPath = bookingFilePath + ".pending";
            try
            {
                File.WriteAllText(temporaryPath, json, new UTF8Encoding(false));
                if (replaceExistingFile)
                    File.Replace(temporaryPath, bookingFilePath, null);
                else
                    File.Move(temporaryPath, bookingFilePath);
            }
            finally
            {
                // A failed write or move can leave the temporary file behind.
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        /// <inheritdoc/>
        public void WriteLog(string message)
        {
            try
            {
                ActivityLogger.Instance.AppendEntry(logPath, message);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Could not write to the activity log '" + logPath + "'. " + ex.Message, ex);
            }
        }

        private static bool IsFileError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException
                || ex is ArgumentException || ex is NotSupportedException;
        }

        /// <summary>Closes the lock so the next session can open the folder. The marker stays on disk.</summary>
        public void Dispose()
        {
            sessionLock.Dispose();
        }
    }
}
