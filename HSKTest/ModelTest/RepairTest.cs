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
        Repair testRepair = new Repair(1, "New coat of paint");

        Assert.ThrowsExactly<RepairException>(() => testRepair.RegistrationDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5)));
        Assert.ThrowsExactly<RepairException>(() => testRepair.Reparation = default);
    }

    [TestMethod]
    public void TestChangeRepairStatus()
    {
        Boat testBoat = new SailBoat("model", "aluminium", "Jenny", "2020", "ABC1234", "ABABC12345A112", 15, true, 10, SailBoatType.EuropaJolle);
        testBoat.AddRepairToBoat("paint");

        testBoat.ChangeRepairStatus(1);

        var expected = RepairStatus.RepairOnGoing;
        var testRepairLog = testBoat.GetRepairLog();
        int repairId = testRepairLog[0].Id;

        Assert.IsNotNull(testRepairLog, "GetRepairLog returned null.");

        
        Repair targetRepair = null;
        foreach (Repair testRepair in testRepairLog)
        {
            if (testRepair.Id == repairId )
            {
                targetRepair = testRepair;
                break;
            }
        }

        Assert.IsNotNull(targetRepair, "Repair with Id 1 was not found in RepairLog");
        var actual = targetRepair.Status;

        Assert.AreEqual(expected, actual);
    }
}
