using HSKlib.Model;
using HSKlib.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKTest.RepositoriesTest;

[TestClass]
public class EventRepositoryTest
{
    public EventRepository? testRepository;
    public Event? testEvent1;
    public Event? testEvent2;
    public Event? testEvent3;
    public Event? testEvent4;
    [TestInitialize]
    public void TestEventInitialize()
    {
        testRepository = new EventRepository();
        testEvent1 = new Event(DateTime.Now.AddDays(2), "Title1", "Description1", "image.png");
        testEvent2 = new Event(DateTime.Now.AddDays(4), "Title2", "Description2", "image.png");
        testEvent3 = new Event(DateTime.Now.AddDays(6), "Title3", "Description3", "image.png");
        testEvent4 = new Event(DateTime.Now.AddDays(8), "Title4", "Description4", "image.png");

    }
        [TestMethod]
    public void TestAdd()
    {
        int expected = 1;

        testRepository.Add(testEvent1);

        int actual = testRepository.GetAll().Count();

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestDelete()
    {
        int expected = 0;

        testRepository.Add(testEvent1);
        testRepository.Delete(testEvent1.Id);

        int actual = testRepository.GetAll().Count();

        Assert.AreEqual(expected, actual);

    }

    [TestMethod]
    public void TestUpdate()
    {
        Event expected = testEvent2;

        testRepository.Add(testEvent1);
        testRepository.Update(testEvent1.Id, testEvent2);

        Event actual = testRepository.Get(testEvent2.Id);

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestGet()
    {
        Event expected = testEvent1;

        testRepository.Add(testEvent1);

        Event actual = testRepository.Get(testEvent1.Id);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestGetAll()
    {
        int expected = 4;

        testRepository.Add(testEvent1);
        testRepository.Add(testEvent2);
        testRepository.Add(testEvent3);
        testRepository.Add(testEvent4);

        int actual = testRepository.GetAll().Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void TestGetByBetweenDates()
    {
        int expected = 2;


        testRepository.Add(testEvent1);
        testRepository.Add(testEvent2);
        testRepository.Add(testEvent3);
        testRepository.Add(testEvent4);

        List<Event> tempList = testRepository.GetByBetweenDates(DateTime.Now.AddDays(3), DateTime.Now.AddDays(7));
        int actual = tempList.Count;

        Assert.AreEqual(expected, actual);

    }
    [TestMethod]
    public void GetByTitle()
    {
        Event expected = testEvent3;

        testRepository.Add(testEvent1);
        testRepository.Add(testEvent2);
        testRepository.Add(testEvent3);
        testRepository.Add(testEvent4);

        Event actual = testRepository.GetByTitle("Title3");

        Assert.AreEqual(expected, actual);
    }
    [TestMethod]
    public void GetByDescription()
    {
        Event expected = testEvent2;

        testRepository.Add(testEvent1);
        testRepository.Add(testEvent2);
        testRepository.Add(testEvent3);
        testRepository.Add(testEvent4);

        Event actual = testRepository.GetByDescription("Description2");

        Assert.AreEqual(expected, actual);

    }
}