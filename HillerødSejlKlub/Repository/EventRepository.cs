using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository;

public class EventRepository : IEventRepository
{
    List<Event> _events = new List<Event>();

    public void Add(Event entryEvent)
    {
        _events.Add(entryEvent);
    }

    public void Delete(int id)
    {
        foreach (Event entry in _events)
        {
            if (entry.Id == id)
            {
                _events.Remove(entry);
                break;
            }
        }
    }

    public void Update(int updateEvent, Event newEvent)
    {
        Event? eventToUpdate = null;
        foreach (Event entry in _events)
        {
            if (entry.Id == updateEvent)
            {
                eventToUpdate = entry;
            }
        }
        if (eventToUpdate != null)
        {
            _events.Remove(eventToUpdate);
            _events.Add(newEvent);
        }

    }
    public Event? Get(int id)
    {
        Event? eventToGet = null;
        foreach (Event entry in _events)
        {
            if (entry.Id == id)
            {
                eventToGet = entry;
            }
        }
        return eventToGet;
    }

    //Gets a post based on the title 
    public Event GetByTitle(string title)
    {
       foreach (Event entry in _events)
       {
            if (title.Equals(entry.Title))
            {
                return entry;
            }
       }
        return null;
    }
    //Gets a post based on if the description contains a specific keyword
    public Event GetByDescription(string searchDescription)
    {
        foreach (Event entry in _events)
        {
            if (entry.Description.Contains(searchDescription))
            {
                return entry;
            }
        }
        return null;
    }

    //Gets a event based on whether it is planned between two specified dates
    public List<Event> GetByBetweenDates(DateOnly fromDate, DateOnly toDate)
    {
        List<Event> tempList = new List<Event>();
        foreach (Event entry in _events)
        {
            if (DateOnly.FromDateTime(entry.EventDate) >= fromDate && DateOnly.FromDateTime(entry.EventDate) <= toDate)
            {
                tempList.Add(entry);
            }
        }
        return tempList;
    }


    //Gets all posts
    public List<Event>? GetAll()
    {
        foreach (Event entry in _events)
        {
            Console.WriteLine(entry);
        }
        return null;
    }
}
