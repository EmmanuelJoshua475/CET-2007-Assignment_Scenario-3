using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Text.Json;

namespace UniversityBooking
{
    /// <summary>Stores a room catalogue and reservations in one JSON file for one open staff session.</summary>
    public sealed class JsonBookingStore : IBookingStore, IDisposable
    {
        private readonly string dataPath;
        private readonly string logPath;
        private readonly string seedPath;
        private readonly FileStream sessionLock;
        private readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        private string loadedJson;

        /// <summary>Open the data folder exclusively; call Load to initialise or read the catalogue.</summary>
        /// <param name="workingDirectory">Writable folder for the live catalogue and activity log.</param>
        /// <param name="seedFile">Starting JSON used when the live catalogue is first created.</param>
        /// <exception cref="StorageException">The folder is unavailable or another session holds its lock.</exception>
        public JsonBookingStore(string workingDirectory, string seedFile)
        {
            try
            {
                Directory.CreateDirectory(workingDirectory);
                dataPath = Path.Combine(workingDirectory, "bookings.json");
                logPath = Path.Combine(workingDirectory, "activity.txt");
                seedPath = seedFile;
                string lockPath = Path.Combine(workingDirectory, "booking-store.lock");
                sessionLock = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Cannot open the booking folder '" + workingDirectory +
                    "'. Close another booking session or check folder permissions. " + ex.Message, ex);
            }
        }

        /// <inheritdoc/>
        public BookingData Load()
        {
            loadedJson = null;
            string sourcePath = dataPath;
            try
            {
                string json;
                bool firstUse = false;
                try
                {
                    json = File.ReadAllText(dataPath);
                }
                catch (FileNotFoundException)
                {
                    // A nonempty lock file marks a previously opened catalogue, even across restarts.
                    if (sessionLock.Length > 0)
                        throw new StorageException("The saved booking file is missing. Restore '" + dataPath + "' from a backup.");

                    firstUse = true;
                    sourcePath = seedPath;
                    json = File.ReadAllText(seedPath);
                }

                BookingData data = JsonSerializer.Deserialize<BookingData>(json);
                if (data == null || data.Rooms == null || data.Bookings == null)
                    throw new StorageException("Invalid booking data in '" + sourcePath + "'. Supply a JSON object with Rooms and Bookings arrays.");

                if (firstUse)
                    Commit(json, false);
                if (sessionLock.Length == 0)
                {
                    sessionLock.WriteByte(1);
                    sessionLock.Flush(true);
                }
                loadedJson = json;
                return data;
            }
            catch (JsonException ex)
            {
                throw new StorageException("Invalid JSON in '" + sourcePath + "'. Correct or restore the file. " + ex.Message, ex);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Cannot load booking data from '" + sourcePath +
                    "' into '" + dataPath + "'. Check the file and its permissions. " + ex.Message, ex);
            }
        }

        /// <inheritdoc/>
        public void Save(BookingData data)
        {
            if (loadedJson == null)
                throw new StorageException("Load the booking file successfully before saving changes.");

            try
            {
                // Preserve edits made by a person outside this program since the catalogue was loaded.
                if (!string.Equals(File.ReadAllText(dataPath), loadedJson, StringComparison.Ordinal))
                    throw new StorageException("The booking file has changed. Restart to review it before booking.");

                string json = JsonSerializer.Serialize(data, options);
                Commit(json, true);
                loadedJson = json;
            }
            catch (Exception ex) when (IsFileError(ex) || ex is JsonException)
            {
                throw new StorageException("Cannot save '" + dataPath +
                    "'. Check that the file exists and the folder is writable. " + ex.Message, ex);
            }
        }

        private void Commit(string json, bool replace)
        {
            // Stage beside the live file so the final move or replacement uses the same volume.
            string temporaryPath = dataPath + ".pending";
            try
            {
                File.WriteAllText(temporaryPath, json, new UTF8Encoding(false));
                if (replace)
                    File.Replace(temporaryPath, dataPath, null);
                else
                    File.Move(temporaryPath, dataPath);
            }
            finally
            {
                // Move/Replace consumes the pending file on success. A failed write may leave one.
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        /// <inheritdoc/>
        public void WriteLog(string message)
        {
            try
            {
                string timestamp = DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture);
                string singleLine = message.Replace('\r', ' ').Replace('\n', ' ');
                File.AppendAllText(logPath, timestamp + " " + singleLine + Environment.NewLine);
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                throw new StorageException("Cannot append to the activity log '" + logPath + "'. " + ex.Message, ex);
            }
        }

        private static bool IsFileError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException
                || ex is ArgumentException || ex is NotSupportedException;
        }

        /// <summary>Release the exclusive booking session. The first-use marker stays on disk.</summary>
        public void Dispose()
        {
            sessionLock.Dispose();
        }
    }
}
