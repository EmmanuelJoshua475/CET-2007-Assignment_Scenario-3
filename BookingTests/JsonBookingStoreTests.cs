using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityBooking;

namespace UniversityBookingTests
{
    [TestClass, TestCategory("Integration")]
    public class TestFixture_JsonBookingStoreTests
    {
        [TestMethod, Description("I-05")]
        public void Load_AfterSave_RestoresBookingAndLog()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            string seed = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Booking Data", "Available_Rooms.json");
            try
            {
                using (var store = new JsonBookingStore(path, seed))
                    new BookingService(store).CreateBooking("LAB-201", TestData.Session());
                using (var store = new JsonBookingStore(path, seed))
                    Assert.AreEqual("Software Design", new BookingService(store).GetBookings()[1].Session.ModuleName);
                StringAssert.Contains(File.ReadAllText(Path.Combine(path, "activity.txt")), "Booked LAB-201");
            }
            finally { if (Directory.Exists(path)) Directory.Delete(path, true); }
        }
    }
}
