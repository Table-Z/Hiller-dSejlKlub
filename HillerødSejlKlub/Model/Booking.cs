using System;
using System.Collections.Generic;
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
        private Member _bookingMember;
        private Boat _bookedBoat;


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
                if (FromTime >= ToTime)
                {
                    throw new BookingRegistrationException("Start Time has to start before end time");
                }
            }
        }

        //Checks that endtime is after starttime
        public TimeOnly ToTime
        { 
            get { return _toTime; }
            set
            {
                if (ToTime <= FromTime)
                {
                    throw new BookingRegistrationException("End time can not end before start time");
                }
            } 
        }
        public Member BookingMember { get; set; }
        public Boat BookedBoat { get; set; }

        //Constructor
        public Booking(DateOnly date, TimeOnly fromTime, TimeOnly toTime, Member member, Boat bookedBoat)
        {
            Date = date;
            FromTime = fromTime;
            ToTime = toTime;
            Member bookingMember = bookingMember;
            Boat boat = bookedBoat;

        }

        //Methods

        public bool AgeRequirementMet()
        {
            if ()
            {
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine();
            }
        }

        public bool COCRequiremenMet()
        {

        }

        public bool ConfirmBooking()
        {

        }

        //ToString method
        public override string ToString()
        {
            return $"Bookings: {Date}, {FromTime}, {ToTime}, {BookingMember}, {BookedBoat}";
        }
    }
}
