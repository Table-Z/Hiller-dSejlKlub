using HSKlib.Exceptions;
using HSKlib.Model;
namespace HSKTest;

[TestClass]
public class EventTest
{
    [TestMethod]
    public void TestException()
    {
        DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
        Event testEvent = new Event(new DateTime(2028, 12, 16, 18, 00, 0), dateOnly, "Christmas lunch!", "All members are invited to the annual christmas lunch!", "/uploads/test.jpg");

        Assert.ThrowsExactly<EventCreationException>(() => testEvent.EventDate = DateTime.MinValue);
    }

    [TestMethod]
    public void TestSignUp()
    {
        List<Member> testParticipants = new List<Member>();
        DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
        Member testMember = new Member("Josefine", "Christiansen", "23", "Holbæk", "60662957", "Jose.c@pri.dk", false);
        Event testEvent = new Event(new DateTime(2028, 12, 16, 18, 00, 0), dateOnly, "Christmas lunch!", "All members are invited to the annual christmas lunch!", "/uploads/test.jpg");

        testEvent.SignUp(testMember);

        int expected = 1;
        int actual = testEvent.GetAllParticipants().Count;

        Assert.AreEqual(expected, actual);
    }
}
