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
                    throw new BookingRegistrationException($"Date was {value}, which was not today.");
                }
                _date = value;
               } 
        }
        public TimeOnly FromTime { get; set; }
        public TimeOnly ToTime { get; set; }
        public Member BookingMember { get; set; }
        public Boat BookedBoat { get; set; }

        //Constructor
        public Booking(DateOnly date, TimeOnly fromTime, TimeOnly toTime, Member bookingMember, Boat bookedBoat)
        {
            Date = date;
            FromTime = fromTime;
            ToTime = toTime;
            BookingMember = bookingMember;
            BookedBoat = bookedBoat;

        }

        //Methods

        //ToString method
        public override string ToString()
        {
            return $"Bookings: {Date}, {FromTime}, {ToTime}, {BookingMember}, {BookedBoat}";
        }
    }
}
