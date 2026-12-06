using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityBooking;

namespace UniversityBookingTests
{
    [TestClass, TestCategory("Integration")]
    public class TestFixture_BookingServiceTests
    {
        [TestMethod]
        public void LoadRooms_InvalidCapacity_LogsOnlyTheValidRoom()
        {
            var store = new InMemoryBookingStore();
            store.SavedCatalogue.Rooms[1].Capacity = -5;

            Assert.ThrowsException<BookingException>(() => new BookingService(store));

            CollectionAssert.AreEqual(new[] { "Created room A (capacity 30)" }, store.LogEntries);
        }

        [TestMethod]
        public void LoadRooms_DuplicateId_DoesNotLogASecondCreation()
        {
            var store = new InMemoryBookingStore();
            store.SavedCatalogue.Rooms[1].Id = "A";

            Assert.ThrowsException<BookingException>(() => new BookingService(store));

            CollectionAssert.AreEqual(new[] { "Created room A (capacity 30)" }, store.LogEntries);
        }

        [TestMethod, Description("I-01")]
        public void CreateBooking_RetryOccupiedRoom_PreservesFirstBooking()
        {
            var store = new InMemoryBookingStore();
            var service = new BookingService(store);
            int initialLogCount = store.LogEntries.Count;
            service.CreateBooking("a", BookingExamples.Session());
            Assert.ThrowsException<BookingException>(() => service.CreateBooking("A", BookingExamples.Session()));
            Assert.AreEqual(1, store.SavedCatalogue.Bookings.Count);
            Assert.AreEqual("A", store.SavedCatalogue.Bookings[0].RoomId);
            Assert.AreEqual(initialLogCount + 2, store.LogEntries.Count);
            StringAssert.StartsWith(store.LogEntries[initialLogCount], "Booked");
            StringAssert.StartsWith(store.LogEntries[initialLogCount + 1], "Rejected");
        }

        [TestMethod, Description("I-02")]
        public void CreateBooking_SaveFails_CanRetryWithoutPhantomBooking()
        {
            var store = new InMemoryBookingStore { FailSave = true };
            var service = new BookingService(store);
            Assert.ThrowsException<StorageException>(() => service.CreateBooking("A", BookingExamples.Session()));
            Assert.AreEqual(0, service.GetBookings().Count);
            store.FailSave = false;
            service.CreateBooking("A", BookingExamples.Session());
            Assert.AreEqual(1, store.SavedCatalogue.Bookings.Count);
        }

        [TestMethod, Description("I-03")]
        public void CreateBooking_LogFails_PreservesCommitAndReturnsWarning()
        {
            var store = new InMemoryBookingStore { FailLog = true };
            var service = new BookingService(store);
            service.CreateBooking("B", BookingExamples.Session());
            Assert.AreEqual(1, store.SavedCatalogue.Bookings.Count);
            Assert.IsNotNull(service.LastLogWarning);
        }

        [TestMethod, Description("I-04")]
        public void SortRoomsByCapacity_TiedRooms_PreservesOrderAndCatalogue()
        {
            var service = new BookingService(new InMemoryBookingStore());
            CollectionAssert.AreEqual(new[] {"B","A","C"}, service.SortRoomsByCapacity().ConvertAll(room => room.Id));
            CollectionAssert.AreEqual(new[] {"A","B","C"}, service.GetRooms().ConvertAll(room => room.Id));
        }
    }
}
