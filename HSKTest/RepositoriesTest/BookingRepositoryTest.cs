using System;
using System.Collections.Generic;
using System.Text;
using HSKlib.Exceptions;
using HSKlib.Model;
using HSKlib.Repository;

namespace HSKTest.RepositoriesTest
{
    [TestClass]
    public class BookingRepositoryTest
    {
        BookingRepository? testRepository;
        Member? testMember;
        SailBoat? testSail;
        Booking? testBooking1;
        Booking? testBooking2;
        



        [TestInitialize]

        public void TestInitialize()
        {
            testRepository = new BookingRepository();
            testMember = new Member("Louise", "Jensen", 30, "Holbækvej 234", "43235432", "louise.Jensen@example.com", true);
            testSail = new SailBoat("Laserjolle", "fiberglass", "Bubmblebee", "2020", "DEN1234", "FGHIH12345D200", 423, true, 8, SailBoatType.LaserJolle);
            testBooking1 = new Booking(DateOnly.FromDateTime(DateTime.Now), new TimeOnly(18, 30), new TimeOnly(10, 30), testMember, testSail);
            testBooking2 = new Booking(DateOnly.FromDateTime(DateTime.Now), new TimeOnly(18, 0), new TimeOnly(10, 30), testMember, testSail);


        }

        [TestMethod]

        public void TestAdd()
        {
            int expected = 2;

            testRepository.Add(testBooking1);
            testRepository.Add(testBooking2);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);

        }

        public void TestDelete()
        {
            int expected = 0;

            testRepository.Add(testBooking1);
            testRepository.Delete(testBooking1.Id);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);
            
        }

        public void TestUpdate()
        {
            Booking expected = testBooking2;

            testRepository.Add(testBooking1);
            testRepository.Update(testBooking1.Id, testBooking2);

            Booking actual = testRepository.Get(testBooking2.Id);

            Assert.AreEqual(expected, actual);
        }

        public void TestGet()
        {
            Booking expected = testBooking1;

            testRepository.Add(testBooking1);

            Booking actual = testRepository.Get(testBooking1.Id);

            Assert.AreEqual(expected, actual);
        }

        public void TestGetall()
        {
            int expected = 2;

            testRepository.Add(testBooking1);
            testRepository.Add(testBooking2);

            int actual = testRepository.GetAll().Count;

            Assert.AreEqual(expected, actual);

        }


        [TestMethod]
        public void TestGetByOverDeadline()
        {
            int expected = 0;
            if (testBooking1.ToTime < TimeOnly.FromDateTime(DateTime.Now)) { expected++; }
            if (testBooking2.ToTime < TimeOnly.FromDateTime(DateTime.Now)) { expected++; }

            List<Booking> testDeadLine = testRepository.GetByOverDeadline();

            int actual = testDeadLine.Count;

            Assert.AreEqual(expected, actual);
        } 
    }
}
