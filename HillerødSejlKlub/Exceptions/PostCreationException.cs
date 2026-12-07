using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Exceptions
{
    public class PostCreationException : Exception
    {
        public PostCreationException() { }

        public PostCreationException(string message) : base (message)
        { }
    }
}
