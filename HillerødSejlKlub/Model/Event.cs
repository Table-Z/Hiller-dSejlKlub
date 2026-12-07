using HSKlib.Repository;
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

        //List of participants.
        private List<Member> _participants = new List<Member>();

        public Event (DateTime eventDate, DateOnly creationDate, string title, string description, string imagePath) : base (creationDate, title, description, imagePath)
        {
            EventDate = eventDate;
        }

        //ToString Method
        public override string ToString()
        {
            return $"Event:\n|Date of event: {EventDate}\n|Date of Creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Participants: {_participants}\n|Image: {ImagePath}\n";
        }

        //Signs up members for event.
        public void SignUp(Member member)
        {
            _participants.Add(member);
        }

        //Gets all participants in event
        public List<Member> GetAllParticipants()
        {
            foreach (Member member in _participants)
            {
                Console.WriteLine(member);
            }
            return null;
        }

      
    }
}
