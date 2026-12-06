using System;
using System.Globalization;
using System.IO;

namespace UniversityBooking
{
    /// <summary>Writes booking activity for all the stores in this program.</summary>
    public sealed class ActivityLogger
    {
        private static Lazy<ActivityLogger> instance =
            new Lazy<ActivityLogger>(() => new ActivityLogger());
        private readonly object writeLock = new object();

        private ActivityLogger() { }

        /// <summary>Gets the same logger for each booking store.</summary>
        public static ActivityLogger Instance { get { return instance.Value; } }

        /// <summary>Writes the time and message on one line in the store's log file.</summary>
        internal void AppendEntry(string logPath, string message)
        {
            lock (writeLock)
            {
                string timestamp = DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture);
                string logLine = message.Replace('\r', ' ').Replace('\n', ' ');
                File.AppendAllText(logPath, timestamp + " " + logLine + Environment.NewLine);
            }
        }
    }
}
