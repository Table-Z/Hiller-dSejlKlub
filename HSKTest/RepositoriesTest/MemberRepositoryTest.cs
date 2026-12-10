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
    Member? testMember3;
    Member? testMember4;
    Member? testMember5;
    Member? testMember6;

    [TestInitialize]
    public void TestInitialize()
    {
        testRepository = new MemberRepository();
        testMember1 = new Member("Andreas", "Hansen", 28, "Sjællandsgade 28", "20202020", "mail1@mail.dk", true);
        testMember2 = new Member("Josefine", "Jensen", 24, "Lollandsgade 21", "21212121", "mail2@mail.dk", false);
        testMember3 = new Member("Louise", "Hansen", 28, "Sjællandsgade 28", "22222222", "mail3@mail.dk", true);
        testMember4 = new Member("Andreas", "Mortensen", 24, "Lollandsgade 21", "23232323", "mail4@mail.dk", false);
        testMember5 = new Member("Morten", "Hansen", 28, "Sjællandsgade 28", "24242424", "mail5@mail.dk", true);
        testMember6 = new Member("Andreas", "Jensen", 24, "Lollandsgade 21", "25252525", "mail6@mail.dk", true);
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
        Member expected = testMember1;

        testRepository.Add(testMember1);
        testRepository.Update(testMember1.Id, testMember2);

        Member actual = testRepository.Get(testMember1.Id);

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
        int expected = 6;

        testRepository.Add(testMember1);
        testRepository.Add(testMember2);
        testRepository.Add(testMember3);
        testRepository.Add(testMember4);
        testRepository.Add(testMember5);
        testRepository.Add(testMember6);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestSearch()
    {
        int expected = 2;

        testRepository.Add(testMember1);
        testRepository.Add(testMember2);
        testRepository.Add(testMember3);
        testRepository.Add(testMember4);
        testRepository.Add(testMember5);
        testRepository.Add(testMember6);

        List<Member> tempList = testRepository.Search("Andreas",null, null, null, null, null, true);
        int actual = tempList.Count;

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void TestFilter()
    {

        int expected = 4;

        testRepository.Add(testMember1);
        testRepository.Add(testMember2);
        testRepository.Add(testMember3);
        testRepository.Add(testMember4);
        testRepository.Add(testMember5);
        testRepository.Add(testMember6);

        List<Member> tempList = testRepository.Filter("Andreas", null, null, null, null, null, true);
        int actual = tempList.Count;

        Assert.AreEqual(expected, actual);

    }
}
