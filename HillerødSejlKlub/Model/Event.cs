using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace HSKlib.Model
{
    public class Event : Post
    {
        
        public DateTime EventDate { get; set; }

        //Can't add link with List<Member> yet
        //public Dictionary<Member> Participants { get; set; }

        
        public Event (DateTime eventDate, DateTime creationDate, string title, string description, string imagePath) : base (creationDate, title, description, imagePath)
        {
            EventDate = eventDate;
            //Can't add link with List<Member> yet
            //Participants = participants;

        }

        //ToString Method
        public override string ToString()
        {
            return $"Event:\n|Date of event: {EventDate}\n|Date of Creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Image: {ImagePath}\n";
        }
    }
}
