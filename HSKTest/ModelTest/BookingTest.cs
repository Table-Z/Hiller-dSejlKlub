using HSKlib.Exceptions;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace HSKTest.ModelTest
{
    public class BookingTest
    {
        [TestMethod]

        public void TestExceptions()
        {
            Member testMember7 = new Member("Louise", "Jacobsen", 27, "Ringstedgade 5", "98324583", "louise.jaconsen@example.com", true);
            SailBoat testSailBoat5 = new SailBoat("Wayfarer", "fiberglass", "Farfarer", "2019", "DEN5543", "FGHIJ12345D123", 483, false, 8, SailBoatType.Wayfarer);
            DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly testFromTime = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly testToTime = TimeOnly.FromDateTime(DateTime.Now);
            Booking testBooking = new Booking(dateOnly, testFromTime, testToTime, testMember7, testSailBoat5);

            Assert.ThrowsExactly<BookingRegistrationException>(() => testBooking.Date = DateOnly.FromDateTime(DateTime.Now.AddDays(2)));
            Assert.ThrowsExactly<BookingRegistrationException>(() => testBooking.FromTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(14)));
            Assert.ThrowsExactly<BookingRegistrationException>(() => testBooking.ToTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(12)));
            Assert.ThrowsExactly<BookingRegistrationException>(() => testBooking.BookingMember = default);
            Assert.ThrowsExactly<BookingRegistrationException>(() => testBooking.BookedBoat = default);
        }

        [TestMethod]

        public void TestConfirmBooking()
        {
            Member member6 = new Member("Erik", "Hansen", 30, "Vestergade 2", "63654932", "erik.hansen@example.com", true);
            SailBoat sailBoat4 = new SailBoat("Laserjolle", "fiberglass", "Laserfocus", "2020", "DEN2353", "ABCDE12345C400", 423, false, 8, SailBoatType.LaserJolle);
            DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly testFromTime = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly testToTime = TimeOnly.FromDateTime(DateTime.Now);

            Booking testConfirmBooking = new Booking(dateOnly, testFromTime, testToTime, member6, sailBoat4);

            bool result = testConfirmBooking.ConfirmBooking();

            Assert.IsTrue(result);

        }

        public void TestAgeRequirementNotMet()
        {
            Member member7 = new Member("Emil", "Jensen", 3, "Østergade 5", "61254932", "emil.jensen@example.com", true);
            SailBoat sailBoat5 = new SailBoat("Laserjolle", "fiberglass", "Prime", "2019", "DEN1234", "FGHIJ12345D200", 423, false, 8, SailBoatType.LaserJolle);
            DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly fromTime = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly toTime = TimeOnly.FromDateTime(DateTime.Now);

            Booking testAgeRequirementNotMet = new Booking(dateOnly, fromTime, toTime, member7, sailBoat5);

            bool result = testAgeRequirementNotMet.AgeRequirementMet();

            Assert.IsFalse(result);
        }

        public void TestCOCRequirementNotMet()
        {
            Member member8 = new Member("Gitte", "Johansen", 25, "Fuglevej 30", "98254920", "gitte.johansen@example.com", false);
            SailBoat sailBoat6 = new SailBoat("Wayfarer", "fiberglass", "Optimistic", "2020", "DEN4321", "FGHFHG2345E432", 483, true, 8, SailBoatType.Wayfarer);
            DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly fromTime = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly toTime = TimeOnly.FromDateTime(DateTime.Now);

            Booking testCocRequirementNotMet = new Booking(dateOnly, fromTime, toTime, member8, sailBoat6);

            bool result = testCocRequirementNotMet.COCRequiremenMet();

            Assert.IsFalse(result);

        }
    }
}
