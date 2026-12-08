using HSKlib.Exceptions;
using HSKlib.Model;
namespace HSKTest;

[TestClass]
public class RepairTest
{
    [TestMethod]
    public void TestExceptions()
    {
        DateOnly testDateOnly = DateOnly.FromDateTime(DateTime.Now);
        Boat testBoat = new SailBoat("model", "aluminium", "Jenny", "2020", "ABC1234", "ABABC12345A112", 15, true, 10, SailBoatType.EuropaJolle);
        Repair testRepair = new Repair(testDateOnly, "New coat of paint", testBoat);

        Assert.ThrowsExactly<RepairException>(() => testRepair.RegistrationDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5)));
        Assert.ThrowsExactly<RepairException>(() => testRepair.Reparation = default);
    }

    [TestMethod]
    public void TestChangeRepairStatus()
    {
        DateOnly testDateOnly = DateOnly.FromDateTime(DateTime.Now);
        Boat testBoat = new SailBoat("model", "aluminium", "Jenny", "2020", "ABC1234", "ABABC12345A112", 15, true, 10, SailBoatType.EuropaJolle);
        Repair testRepair = new Repair(testDateOnly, "New coat of paint", testBoat);

        testRepair.ChangeRepairStatus(1);
        var expected = RepairStatus.RepairOnGoing;
        var actual = testRepair.Status;

        Assert.AreEqual(expected, actual);
    }
}
