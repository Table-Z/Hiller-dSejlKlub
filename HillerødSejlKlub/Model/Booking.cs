using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using HSKlib.Exceptions;

namespace HSKlib.Model
{
    public class Booking
    {
        //Instance fields
        
        private DateOnly _date;
        private TimeOnly _fromTime;
        private TimeOnly _toTime;
        private static int nextId = 1;


        //Properties

        //Checks that the date is today
        public DateOnly Date 
        { 
            get { return _date; }
            set
               {
                if (value != DateOnly.FromDateTime(DateTime.Now))
                {
                    throw new BookingRegistrationException($"Date was {value}, which is not today.");
                }
                _date = value;
               } 
        }
        //Check that the starttime is before endtime
        public TimeOnly FromTime
        {
            get { return _fromTime; }
            set
            {
                if (value >= ToTime)
                {
                    throw new BookingRegistrationException($"{value} has to start before end time");
                }
                _fromTime = value;
            }
        }

        //Checks that endtime is after starttime
        public TimeOnly ToTime
        { 
            get { return _toTime; }
            set
            { 
                if (value <= FromTime)
                {
                    throw new BookingRegistrationException($"{value} can not end before start time");
                }
                _toTime = value;
            } 
        }
        
        public Member BookingMember { get; set; }
        public Boat BookedBoat { get; set; }
        public int Id { get; }

        //Constructor
        public Booking(DateOnly date, TimeOnly toTime, TimeOnly fromTime, Member bookingMember, Boat bookedBoat)
        {
            Id = nextId++;
            Date = date;
            ToTime = toTime;
            FromTime = fromTime;
            BookingMember = bookingMember; 
            BookedBoat = bookedBoat;

        }

        //Methods

        public bool AgeRequirementMet()
        {
            return BookingMember.Age >= BookedBoat.AgeRequirement;
        }

        public bool COCRequiremenMet()
        {
            if (BookedBoat.RequireCOC)
            {
                return BookingMember.COC;
            }
            return true;

        }

        //Checks if the booking lives up to the requirements
        public bool ConfirmBooking()
        {
            if (!AgeRequirementMet() && !COCRequiremenMet())
            {
                throw new BookingRegistrationException("Member does not meet the age requirement nor does member have a COC.");
            }
            return true;
           
        }

        //ToString method
        public override string ToString()
        {
            return $"Bookings: {Id}, {Date}, {ToTime}, {FromTime}, {BookingMember}, {BookedBoat}";
        }
    }
}
