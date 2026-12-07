using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions
{
    public class BookingRegistrationException : Exception
    {
        public BookingRegistrationException() : base() { }

        public BookingRegistrationException(string message) : base(message) { }
    }
}
