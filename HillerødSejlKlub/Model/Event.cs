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
        public DateTime EventDate 
        { get; 
            set
            {
                if (value < DateTime.Now)
                {
                    throw new EventCreationException($"Date of event was set tp {value} which is in the past.");
                }
                _eventDate = value;
            } 
        }

        //Can't add link with Dictionary<Member> yet
        //public Dictionary<Member> Participants { get; set; }

        
        public Event (DateTime eventDate, DateTime creationDate, string title, string description, string imagePath) : base (creationDate, title, description, imagePath)
        {
            EventDate = eventDate;
            //Can't add link with Dictionary<Member> yet
            //Participants = participants;

        }

        //ToString Method
        public override string ToString()
        {
            return $"Event:\n|Date of event: {EventDate}\n|Date of Creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Image: {ImagePath}\n";
        }
    }
}
