using HSKlib.Exceptions;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKTest.ModelTest;

[TestClass]
public class BoatTest
{
    [TestMethod]
    public void TestExceptions()
    {
        SailBoat testSail = new SailBoat("Model", "Aluminium", "Gertha", "1998", "ABC1234", "ABABC12345A112", 100, true, 18, SailBoatType.OptimistJolle);

        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.Model = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.HullMaterial = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.Name = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.BuildYear = "198");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.BuildYear = "19998");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.BuildYear = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.SailNo = "A1C1234");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.SailNo = "ABC1A34");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.SailNo = "ABCD1234");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.SailNo = "ABC123");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.SailNo = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "AB1BC12345A112");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "ABABC1A345A112");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "ABABC123451112");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "ABABC12345A1A2");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "ABABC12345A1121");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = "ABABC12345A11");
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.WIN = default);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.Size = -1);
        Assert.ThrowsExactly<BoatRegistrationException>(() => testSail.AgeRequirement = -1);

    }
}
