using HSKlib.Exceptions;
using HSKlib.Model;
using HSKlib.Repository;

namespace HSKTest.RepositoriesTest
{
    [TestClass]
    public class BoatRepositoryTest
    {
        BoatRepository? testRepository;
        MotorBoat? testMotor;
        SailBoat? testSail;

        [TestInitialize]
        public void TestInitialize()
        {

            testRepository = new BoatRepository();
            testMotor = new MotorBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, MotorBoatType.FlatBoatHull, 10);
            testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);

        }
        [TestMethod]
        public void TestAdd()
        {
            int expected = 2;

            testRepository.Add(testSail);
            testRepository.Add(testMotor);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);

        }
        [TestMethod]
        public void TestDelete()
        {
            int expected = 0;

            testRepository.Add(testSail);
            testRepository.Delete(testSail.Id);

            int actual = testRepository.GetAll().Count();

            Assert.AreEqual(expected, actual);

        }

        [TestMethod]
        public void TestUpdate()
        {
            Boat expected = testMotor;

            testRepository.Add(testSail);
            testRepository.Update(testSail.Id, testMotor);

            Boat actual = testRepository.Get(testMotor.Id);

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
