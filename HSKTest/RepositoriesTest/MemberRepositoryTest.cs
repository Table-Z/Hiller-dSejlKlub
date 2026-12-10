using HSKlib.Model;
using HSKlib.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKTest.RepositoriesTest;

[TestClass]
public class MemberRepositoryTest
{
    MemberRepository? testRepository;
    Member? testMember1;
    Member? testMember2;

    [TestInitialize]
    public void TestInitialize()
    {
        testRepository = new MemberRepository();
        testMember1 = new Member("Andreas", "Hansen", 28, "Sjællandsgade 28", "20202020", "mail1@mail.dk", true);
        testMember2 = new Member("Josefine", "Jensen", 24, "Lollandsgade 21", "21212121", "mail2@mail.dk", false);
    }
    [TestMethod]
    public void TestAdd()
    {
        int expected = 2;

        testRepository.Add(testMember1);
        testRepository.Add(testMember2);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestDelete()
    {
        int expected = 0;

        testRepository.Add(testMember1);
        testRepository.Delete(testMember1.Id);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }

    [TestMethod]
    public void TestUpdate()
    {
        Member expected = testMember2;

        testRepository.Add(testMember1);
        testRepository.Update(testMember1.Id, testMember2);

        Member actual = testRepository.Get(testMember2.Id);

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestGet()
    {
        Member expected = testMember1;

        testRepository.Add(testMember1);

        Member actual = testRepository.Get(testMember1.Id);

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void TestGetAll()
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
