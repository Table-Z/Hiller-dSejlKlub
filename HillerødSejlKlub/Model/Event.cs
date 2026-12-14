using HSKlib.Exceptions;

namespace HSKlib.Model;

public class Event
{
    //Instance Fields
    private string _title;
    private string _description;
    private string _imagePath;
    private DateTime _eventDate;
    private static int nextId  = 1;

    //Properties
    //Checks if the date is in the past
    public DateTime EventDate 
    { get { return _eventDate; }
        set
        {
            if (value < DateTime.Now)
            {
                throw new EventCreationException($"Date of event was set to {value} which is in the past.");
            }
            _eventDate = value;
        } 
    }
    //Checks that the string contains text
    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new EventCreationException($"Title could not be found. Please write a title.");
            }
            _title = value;
        }
    }

    //Checks that the string contains text
    public string Description
    {
        get { return _description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 1000)
            {
                throw new EventCreationException($"Description could not be found or it was too long.");
            }
            _description = value;
        }

    }

    public DateOnly CreationDate { get; }

    //Checks if the image has a file type
    public string ImagePath
    {
        get { return _imagePath; }
        set
        {
            if (!value.Contains(".jpg") && !value.Contains(".png"))
            {
                throw new EventCreationException($"ImagePath was {value}, it should be a .png or a .jpg");
            }
            _imagePath = value;
        }
    }

    public int Id { get; }

    //List of participants.
    public List<Member> Participants = new List<Member>();

    //Constructor
    public Event (DateTime eventDate, string title, string description, string imagePath)
    {
        CreationDate = DateOnly.FromDateTime(DateTime.Now);
        EventDate = eventDate;
        Title = title;
        Description = description;
        ImagePath = imagePath;
        Id = nextId++;
    }

    //ToString Method
    public override string ToString()
    {
        return $"Event Id: {Id}\n|Date of event: {EventDate}\n|Date of Creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Image: {ImagePath}\n";
    }

    //Signs up members for event.
    public void SignUp(Member member)
    {
        Participants.Add(member);
    }

    //Gets all participants in event
    public List<Member> GetAllParticipants()
    {
        foreach (Member member in Participants)
        {
            Console.WriteLine(member);
        }
        return Participants;
    }
}
