namespace HSKlib.Exceptions;

public class PostCreationException : Exception
{
    public PostCreationException() { }

    public PostCreationException(string message) : base (message)
    { }
}
