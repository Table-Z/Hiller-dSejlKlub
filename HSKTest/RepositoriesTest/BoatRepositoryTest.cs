using HSKlib.Exceptions;
using HSKlib.Model;
using HSKlib.Repository;

namespace HSKTest.RepositoriesTest
{
    [TestClass]
    public sealed class BoatRepositoryTest
    {
        [TestMethod]
        public void TestAdd()
        {
            BoatRepository testRepository = new BoatRepository();
            MotorBoat testMotor = new MotorBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.FlatBoatHull, "motorinformation");
            SailBoat testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);

            testRepository.Create(testSail);
            testRepository.Create(testMotor);
            int expected = 2;
            int actual = testRepository.BoatRepo.Count();

            Assert.AreEqual(expected, actual);

        }
        [TestMethod]
        public void TestRemove()
        {
            BoatRepository testRepository = new BoatRepository();
            SailBoat testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);

            testRepository.Create(testSail);
            testRepository.Delete(testSail.Id);
            int expected = 0;
            int actual = testRepository.BoatRepo.Count();

            Assert.AreEqual(expected, actual);

        }

        [TestMethod]
        public void TestUpdate()
        {
            BoatRepository testRepository = new BoatRepository();
            SailBoat testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);
            MotorBoat testMotor = new MotorBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.FlatBoatHull, "motorinformation");

            testRepository.Create(testSail);
            testRepository.Update(testSail.Id, testMotor);

            Boat expected = testMotor;
            Boat actual = testRepository.Get(testMotor.Id);

            Assert.AreEqual(expected, actual);

        }
        [TestMethod]
        public void TestGet()
        {
            BoatRepository testRepository = new BoatRepository();
            SailBoat testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);

            testRepository.Create(testSail);
            Boat expected = testSail;
            Boat actual = testRepository.Get(testSail.Id);

            Assert.AreEqual(expected, actual);

        }
    }
}
