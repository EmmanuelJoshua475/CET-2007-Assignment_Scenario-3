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
                Console.Error.WriteLine("Enter just the booking folder path, or leave it out to use the default.");
                return 2;
            }
            try
            {
                string bookingFolder = args.Length == 1 ? args[0] : "BookingData";
                string starterFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Booking Data", "Available_Rooms.json");
                using (var store = new JsonBookingStore(bookingFolder, starterFile))
                    new RoomBookingMenu(new BookingService(store)).Run();
                return 0;
            }
            catch (StorageException error)
            {
                Console.Error.WriteLine("Could not open the booking system. " + error.Message);
            }
            catch (BookingException error)
            {
                Console.Error.WriteLine("There is a problem with the saved rooms or bookings. " + error.Message);
            }
            return 1;
        }
    }
}
