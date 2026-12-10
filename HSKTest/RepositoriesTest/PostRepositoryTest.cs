using HSKlib.Model;
using HSKlib.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKTest.RepositoriesTest;

[TestClass]
public class PostRepositoryTest
{
    PostRepository? testRepository;
    Post? testPost;
    Event? testEvent;

    [TestInitialize]
    public void TestInitialize()
    {
        testRepository = new PostRepository();
        testPost = new Post(new DateOnly(2026, 12, 9), "Title1", "Description1", "img.png");
        testEvent = new Event(DateTime.Now.AddDays(10), new DateOnly(2026, 12, 9), "Title2", "Description2", "img.png");
    }
    [TestMethod]
    public void TestAdd()
    {
        int expected = 2;

        testRepository.Add(testPost);
        testRepository.Add(testPost);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestDelete()
    {
        int expected = 0;

        testRepository.Add(testPost);
        testRepository.Delete(testPost);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }

    [TestMethod]
    public void TestUpdate()
    {
        Post expected = testPost;
        Post testUpdated = testPost;

        testRepository.Add(testPost);
        testRepository.Update(testPost, testPost);

        Post actual = testRepository.Get(testPost);

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestGet()
    {
        Post expected = testPost;

        testRepository.Add(testPost);

        Post actual = testRepository.Get(testPost);

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void GetAll()
    {

    }
    [TestMethod]
    public void GetByTitle()
    {

    }
    [TestMethod]
    public void GetByDescription()
    {

    }
}
