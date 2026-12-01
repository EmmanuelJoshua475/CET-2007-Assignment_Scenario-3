using System;
using System.IO;

namespace UniversityBooking
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length > 1)
            {
                Console.Error.WriteLine("Supply at most one argument: the booking data directory.");
                return 2;
            }
            try
            {
                string directory = args.Length == 1 ? args[0] : "BookingData";
                string seed = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Booking Data", "Available_Rooms.json");
                using (var store = new JsonBookingStore(directory, seed))
                    new ConsoleMenu(new BookingService(store)).Run();
                return 0;
            }
            catch (StorageException error)
            {
                Console.Error.WriteLine("Cannot open the booking system. " + error.Message);
            }
            catch (BookingException error)
            {
                Console.Error.WriteLine("Invalid booking data. " + error.Message);
            }
            return 1;
        }
    }
}
