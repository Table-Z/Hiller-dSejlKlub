using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions
{
    public class EventCreationException : Exception
    {
        public EventCreationException() { }

        public EventCreationException(string message) : base(message) { }
    }
}
