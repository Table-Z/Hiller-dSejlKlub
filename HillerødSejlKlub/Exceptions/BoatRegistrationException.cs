using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions;

public class BoatRegistrationException : Exception
{

    public BoatRegistrationException() : base() { }

    public BoatRegistrationException(string message) : base(message) { }

}
