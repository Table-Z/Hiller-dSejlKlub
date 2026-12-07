using HSKlib.Exceptions;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace HSKlib.Model
{
    public class Event : Post
    {
        private DateTime _eventDate;

        //Checks if the date is in the past
        public DateTime EventDate 
        { get { return _eventDate; }
            set
            {
                if (value < DateTime.Now)
                {
                    throw new EventCreationException($"Date of event was set to {value} which is in the past.");
                }
                _eventDate = value;
            } 
        }

        //Not sure if its right
        public Dictionary<int, Member> Participants { get; set; }

        
        public Event (DateTime eventDate, DateOnly creationDate, string title, string description, string imagePath) : base (creationDate, title, description, imagePath)
        {
            EventDate = eventDate;
        }

        //ToString Method
        public override string ToString()
        {
            return $"Event:\n|Date of event: {EventDate}\n|Date of Creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Participants: {Participants}\n|Image: {ImagePath}\n";
        }
    }
}
