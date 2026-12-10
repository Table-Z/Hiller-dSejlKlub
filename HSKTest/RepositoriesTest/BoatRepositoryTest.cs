using HSKlib.Exceptions;
using HSKlib.Model;
using HSKlib.Repository;

namespace HSKTest.RepositoriesTest
{
    [TestClass]
    public class BoatRepositoryTest
    {
        BoatRepository? testRepository;
        MotorBoat? testMotor1;
        MotorBoat? testMotor2;

        MotorBoat? testMotor3;
        SailBoat? testSail1;
        SailBoat? testSail2;
        SailBoat? testSail3;

        [TestInitialize]
        public void TestInitialize()
        {

            testRepository = new BoatRepository();
            testMotor1 = new MotorBoat("M1", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.FlatBoatHull, 10);
            testMotor2 = new MotorBoat("M2", "Aluminium", "Susanne", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.PlanningHull, 10);
            testMotor3 = new MotorBoat("M3", "Aluminium", "Liv", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.PlanningHull, 10);
            testSail1 = new SailBoat("S1", "Aluminium", "Lykke", "1998", "ABC1234", "ABABC12345A112", 100, false, 18, SailBoatType.OptimistJolle);
            testSail2 = new SailBoat("S2", "Aluminium", "Andrea", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.Sniper);
            testSail3 = new SailBoat("S3", "Aluminium", "Fie", "1998", "ABC1234", "ABABC12345A112", 100, false, 18, SailBoatType.OptimistJolle);

        }
        [TestMethod]
        public void TestAdd()
        {
            int expected = 2;

            testRepository.Add(testSail1);
            testRepository.Add(testMotor1);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);

        }
        [TestMethod]
        public void TestDelete()
        {
            int expected = 0;

            testRepository.Add(testSail1);
            testRepository.Delete(testSail1.Id);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);

        }

        [TestMethod]
        public void TestUpdate()
        {
            Boat expected = testMotor1;

            testRepository.Add(testSail1);
            testRepository.Update(testSail1.Id, testMotor1);

            Boat actual = testRepository.Get(testMotor1.Id);

            Assert.AreEqual(expected, actual);

        }
        [TestMethod]
        public void TestGet()
        {
            Boat expected = testSail;

            testRepository.Add(testSail);

            Boat actual = testRepository.Get(testSail.Id);

            Assert.AreEqual(expected, actual);
        }
        [TestMethod]
        public void TestGetAll()
        {

        }
        [TestMethod]
        public void TestIsAvailable()
        {

        }
        [TestMethod]
        public void TestSearch()
        {

        }
        [TestMethod]
        public void TestFilter()
        {

        }
    }
}
