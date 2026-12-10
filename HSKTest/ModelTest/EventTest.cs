using HSKlib.Exceptions;
using HSKlib.Model;
namespace HSKTest;

[TestClass]
public class EventTest
{
    [TestMethod]
    public void TestException()
    {
        Event testEvent = new Event(new DateTime(2028, 12, 16, 18, 00, 0), "Christmas lunch!", "All members are invited to the annual christmas lunch!", "/uploads/test.jpg");

        Assert.ThrowsExactly<EventCreationException>(() => testEvent.EventDate = DateTime.MinValue);
        Assert.ThrowsExactly<EventCreationException>(() => testEvent.Title = default);
        Assert.ThrowsExactly<EventCreationException>(() => testEvent.Description = default);
        Assert.ThrowsExactly<EventCreationException>(() => testEvent.Description = "We gather in quiet sorrow to honor a cherished life, sharing memories that will stay in our hearts forever. " +
                                                                                    "Each story told today reflects warmth, kindness, and strength that shaped everyone who knew them. " +
                                                                                    "Though grief feels heavy now, we find comfort in gratitude for the moments we shared and the lasting imprint left behind. " +
                                                                                    "May peace surround family and friends as we say farewell with love, dignity, and enduring remembrance, holding close the grace and spirit that will never truly fade away. " +
                                                                                    "Thank you from the bottom of my heart.11111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                    "11111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                    "11111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                    "111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                    "111111111111111111111111111111111111111111111111111111111111111");
        Assert.ThrowsExactly<EventCreationException>(() => testEvent.ImagePath = "uploads/test");
    }

    [TestMethod]
    public void TestSignUp()
    {
        List<Member> testParticipants = new List<Member>();
        Member testMember = new Member("Josefine", "Christiansen", 23, "Holbæk", "60662957", "Jose.c@pri.dk", false);
        Event testEvent = new Event(new DateTime(2028, 12, 16, 18, 00, 0), "Christmas lunch!", "All members are invited to the annual christmas lunch!", "/uploads/test.jpg");

        testEvent.SignUp(testMember);

        int expected = 1;
        int actual = testEvent.Participants.Count;

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestGetAllParticipants()
    {
        Event testEvent = new Event(new DateTime(2028, 12, 16, 18, 00, 0), "Christmas lunch!", "All members are invited to the annual christmas lunch!", "/uploads/test.jpg");
        Member testMember1 = new Member("Josefine", "Christiansen", 23, "Holbæk", "60662957", "Jose.c@pri.dk", false);
        Member testMember2 = new Member("Andreas", "Christiansen", 17, "Dianalund", "12345678", "And.c@pri.dk", true);
        testEvent.SignUp(testMember1);
        testEvent.SignUp(testMember2);

        int expected = 2;
        int actual = testEvent.GetAllParticipants().Count;

        Assert.AreEqual(expected, actual);
    }
}
