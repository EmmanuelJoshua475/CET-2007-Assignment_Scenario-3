using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityBooking;

namespace UniversityBookingTests
{
    [TestClass]
    [TestCategory("Unit")]
    public class TestFixture_RoomTests
    {
        [TestMethod]
        [Description("U-01")]
        public void Create_LectureTheatre_BuildsNamedSubtype()
        {
            Room room = RoomFactory.Create(BookingExamples.Room("C", "East Theatre", 120, "Lecture Theatre"));

            Assert.IsInstanceOfType(room, typeof(LectureTheatre));
            Assert.AreEqual("C", room.Id);
            Assert.AreEqual("East Theatre", room.Name);
            Assert.AreEqual(120, room.Capacity);
            CollectionAssert.AreEquivalent(new[] { "Projector", "Speakers" }, room.Equipment);
        }

        [TestMethod]
        [Description("U-02")]
        public void Create_UnknownRoomType_ThrowsBookingException()
        {
            RoomRecord record = BookingExamples.Room(type: "Observatory");
            Assert.ThrowsException<BookingException>(() => RoomFactory.Create(record));
        }

        [TestMethod]
        [Description("U-03")]
        public void CheckSuitability_ExactSeatingCapacity_ReturnsSuitable()
        {
            Room room = RoomFactory.Create(BookingExamples.Room());
            Assert.IsNull(room.CheckSuitability(BookingExamples.Session(30)));
        }

        [TestMethod]
        [Description("U-04")]
        public void CheckSuitability_OneStudentOverCapacity_ReturnsCapacityReason()
        {
            Room room = RoomFactory.Create(BookingExamples.Room());
            StringAssert.Contains(room.CheckSuitability(BookingExamples.Session(31)).ToLowerInvariant(), "capacity");
        }

        [TestMethod]
        [Description("U-05")]
        public void CheckSuitability_OneOfTwoItemsMissing_IdentifiesMissingEquipment()
        {
            Room room = RoomFactory.Create(BookingExamples.Room());
            TeachingSession session = BookingExamples.Session();
            session.RequiredEquipment.Add("Microscope");

            StringAssert.Contains(room.CheckSuitability(session).ToLowerInvariant(), "microscope");
        }

        [TestMethod]
        [Description("U-06")]
        public void CheckSuitability_MixedCaseEquipment_ReturnsSuitable()
        {
            Room room = RoomFactory.Create(BookingExamples.Room());
            TeachingSession session = BookingExamples.Session();
            session.RequiredEquipment = new List<string> { "PROJECTOR", "speakers" };

            Assert.IsNull(room.CheckSuitability(session));
        }

        [TestMethod]
        [Description("U-07")]
        public void CheckSuitability_ExactWorkstationCount_ReturnsSuitable()
        {
            Room room = RoomFactory.Create(BookingExamples.Room(type: "Computer Lab", workstations: 12));
            Assert.IsNull(room.CheckSuitability(BookingExamples.Session(12)));
        }

        [TestMethod]
        [Description("U-08")]
        public void CheckSuitability_OneStudentOverWorkstations_ReturnsWorkstationReason()
        {
            Room room = RoomFactory.Create(BookingExamples.Room(type: "Computer Lab", workstations: 12));
            StringAssert.Contains(room.CheckSuitability(BookingExamples.Session(13)).ToLowerInvariant(), "workstation");
        }

        [TestMethod]
        [Description("U-09")]
        public void Equipment_EditReturnedList_IsolatedFromRoom()
        {
            Room room = RoomFactory.Create(BookingExamples.Room());
            room.Equipment.Clear();

            CollectionAssert.AreEquivalent(new[] { "Projector", "Speakers" }, room.Equipment);
        }
    }
}
