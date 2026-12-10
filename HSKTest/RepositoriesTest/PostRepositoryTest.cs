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
    Post? testPost1;
    Post? testPost2;
    Post? testPost3;
    Post? testPost4;

    [TestInitialize]
    public void TestInitialize()
    {
        testRepository = new PostRepository();
        testPost1 = new Post("Title1", "Description1", "img.png");
        testPost2 = new Post("Title2", "Description2", "img.png");
        testPost3 = new Post("Title3", "Description3", "img.png");
        testPost4 = new Post("Title4", "Description4", "img.png");
    }
    [TestMethod]
    public void TestAdd()
    {
        int expected = 1;

        testRepository.Add(testPost1);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestDelete()
    {
        int expected = 0;

        testRepository.Add(testPost1);
        testRepository.Delete(testPost1.Id);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }

    [TestMethod]
    public void TestUpdate()
    {
        Post expected = testPost2;

        testRepository.Add(testPost1);
        testRepository.Update(testPost1.Id, testPost2);

        Post actual = testRepository.Get(testPost2.Id);

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestGet()
    {
        Post expected = testPost1;

        testRepository.Add(testPost1);

        Post actual = testRepository.Get(testPost1.Id);

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void TestGetAll()
    {
        int expected = 4;

        testRepository.Add(testPost1);
        testRepository.Add(testPost2);
        testRepository.Add(testPost3);
        testRepository.Add(testPost4);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void GetByTitle()
    {
        Post expected = testPost3;

        testRepository.Add(testPost1);
        testRepository.Add(testPost2);
        testRepository.Add(testPost3);
        testRepository.Add(testPost4);

        Post actual = testRepository.GetByTitle("Title3");

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void GetByDescription()
    {
        Post expected = testPost2;

        testRepository.Add(testPost1);
        testRepository.Add(testPost2);
        testRepository.Add(testPost3);
        testRepository.Add(testPost4);

        Post actual = testRepository.GetByDescription("Description2");

        Assert.AreEqual(expected, actual);

    }
}
