using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions
{
    public class MemberRegistrationException : Exception
    {
        public MemberRegistrationException() : base() { }

        public MemberRegistrationException(string message) : base(message) { }
    }
}
