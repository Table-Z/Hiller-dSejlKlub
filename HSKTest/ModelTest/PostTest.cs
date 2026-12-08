namespace HSKTest;

using HSKlib.Exceptions;
using HSKlib.Model;

[TestClass]
public class PostTest
{
    [TestMethod]
    public void TestExceptions()
    {
        DateOnly testDateOnly = DateOnly.FromDateTime(DateTime.Now);
        Post testPost = new Post(testDateOnly, "Funeral", "We all gather here today", "/uploads/test.png");

        Assert.ThrowsExactly<PostCreationException>(() => testPost.CreationDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5)));
        Assert.ThrowsExactly<PostCreationException>(() => testPost.Title = default);
        Assert.ThrowsExactly<PostCreationException>(() => testPost.Description = default);
        Assert.ThrowsExactly<PostCreationException>(() => testPost.Description = "We gather in quiet sorrow to honor a cherished life, sharing memories that will stay in our hearts forever. " +
                                                                                    "Each story told today reflects warmth, kindness, and strength that shaped everyone who knew them." +
                                                                                        "Though grief feels heavy now, we find comfort in gratitude for the moments we shared and the lasting imprint left behind. " +
                                                                                            "May peace surround family and friends as we say farewell with love, dignity, and enduring remembrance, holding close the grace and spirit that will never truly fade away. " +
                                                                                                   "Thank you from the bottom of my heart.1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                                            "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                                              "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111" +
                                                                                                                   "111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111");
        Assert.ThrowsExactly<PostCreationException>(() => testPost.ImagePath = "/uploads/test");


    }
}
