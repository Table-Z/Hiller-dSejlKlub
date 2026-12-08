using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions
{
    public class RepairException : Exception
    {
        public RepairException() { }
        public RepairException(string message) : base(message) { }
    }
}
