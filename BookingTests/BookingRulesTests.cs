using Microsoft.VisualStudio.TestTools.UnitTesting;
using UniversityBooking;

namespace UniversityBookingTests
{
    [TestClass]
    [TestCategory("Unit")]
    public class TestFixture_BookingRulesTests
    {
        [TestMethod]
        [Description("U-10")]
        public void ValidateSession_LeapDay_ReturnsValid()
        {
            TeachingSession session = BookingExamples.Session();
            session.Date = "2028-02-29";
            Assert.IsNull(BookingRules.ValidateSession(session));
        }

        [TestMethod]
        [Description("U-11")]
        public void ValidateSession_ImpossibleDate_ReturnsReason()
        {
            TeachingSession session = BookingExamples.Session();
            session.Date = "2027-02-29";
            StringAssert.Contains(BookingRules.ValidateSession(session).ToLowerInvariant(), "date");
        }

        [TestMethod]
        [Description("U-12")]
        public void ValidateSession_EndEqualsStart_ReturnsReason()
        {
            Assert.IsNotNull(BookingRules.ValidateSession(BookingExamples.Session(start: "10:00", end: "10:00")));
        }

        [TestMethod]
        [Description("U-13")]
        public void ValidateSession_EndBeforeStart_ReturnsReason()
        {
            Assert.IsNotNull(BookingRules.ValidateSession(BookingExamples.Session(start: "10:00", end: "09:59")));
        }

        [TestMethod]
        [Description("U-14")]
        public void ValidateSession_ZeroStudents_ReturnsReason()
        {
            Assert.IsNotNull(BookingRules.ValidateSession(BookingExamples.Session(0)));
        }

        [TestMethod]
        [Description("U-15")]
        public void ValidateSession_BlankModule_ReturnsReason()
        {
            TeachingSession session = BookingExamples.Session();
            session.ModuleName = "  ";
            Assert.IsNotNull(BookingRules.ValidateSession(session));
        }

        [TestMethod]
        [Description("U-16")]
        public void ValidateSession_InvalidClockTime_ReturnsReason()
        {
            Assert.IsNotNull(BookingRules.ValidateSession(BookingExamples.Session(start: "24:01")));
        }

        [TestMethod]
        [Description("U-17")]
        public void Overlaps_TouchingIntervals_ReturnsFalseBothWays()
        {
            Assert.IsFalse(BookingRules.Overlaps("09:00", "10:00", "10:00", "11:00"));
            Assert.IsFalse(BookingRules.Overlaps("10:00", "11:00", "09:00", "10:00"));
        }

        [TestMethod]
        [Description("U-18")]
        public void Overlaps_ContainedInterval_ReturnsTrueBothWays()
        {
            Assert.IsTrue(BookingRules.Overlaps("09:00", "12:00", "10:00", "11:00"));
            Assert.IsTrue(BookingRules.Overlaps("10:00", "11:00", "09:00", "12:00"));
        }

        [TestMethod]
        [Description("U-19")]
        public void Overlaps_OneMinuteIntersection_ReturnsTrue()
        {
            Assert.IsTrue(BookingRules.Overlaps("09:00", "10:00", "09:59", "10:59"));
        }

        [TestMethod]
        [Description("U-20")]
        public void Overlaps_IdenticalIntervals_ReturnsTrue()
        {
            Assert.IsTrue(BookingRules.Overlaps("09:00", "10:00", "09:00", "10:00"));
        }
    }
}
