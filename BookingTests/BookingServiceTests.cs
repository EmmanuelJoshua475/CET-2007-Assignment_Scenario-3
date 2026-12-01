using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityBooking;

namespace UniversityBookingTests
{
    [TestClass, TestCategory("Integration")]
    public class TestFixture_BookingServiceTests
    {
        [TestMethod, Description("I-01")]
        public void CreateBooking_RetryOccupiedRoom_PreservesFirstBooking()
        {
            var store = new MemoryStore();
            var service = new BookingService(store);
            service.CreateBooking("a", TestData.Session());
            Assert.ThrowsException<BookingException>(() => service.CreateBooking("A", TestData.Session()));
            Assert.AreEqual(1, store.Data.Bookings.Count);
            Assert.AreEqual("A", store.Data.Bookings[0].RoomId);
            StringAssert.StartsWith(store.Log[1], "Rejected");
        }

        [TestMethod, Description("I-02")]
        public void CreateBooking_SaveFails_CanRetryWithoutPhantomBooking()
        {
            var store = new MemoryStore { FailSave = true };
            var service = new BookingService(store);
            Assert.ThrowsException<StorageException>(() => service.CreateBooking("A", TestData.Session()));
            Assert.AreEqual(0, service.GetBookings().Count);
            store.FailSave = false;
            service.CreateBooking("A", TestData.Session());
            Assert.AreEqual(1, store.Data.Bookings.Count);
        }

        [TestMethod, Description("I-03")]
        public void CreateBooking_LogFails_PreservesCommitAndReturnsWarning()
        {
            var store = new MemoryStore { FailLog = true };
            var service = new BookingService(store);
            service.CreateBooking("B", TestData.Session());
            Assert.AreEqual(1, store.Data.Bookings.Count);
            Assert.IsNotNull(service.LastLogWarning);
        }

        [TestMethod, Description("I-04")]
        public void SortRoomsByCapacity_TiedRooms_PreservesOrderAndCatalogue()
        {
            var service = new BookingService(new MemoryStore());
            CollectionAssert.AreEqual(new[] {"B","A","C"}, service.SortRoomsByCapacity().ConvertAll(r => r.Id));
            CollectionAssert.AreEqual(new[] {"A","B","C"}, service.GetRooms().ConvertAll(r => r.Id));
        }
    }
}
