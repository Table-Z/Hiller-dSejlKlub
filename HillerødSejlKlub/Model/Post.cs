using HSKlib.Exceptions;

namespace HSKlib.Model;

public class Post
{
    //Instance fields
    private static int nextId = 1;
    private string _title;
    private string _description;
    private string _imagePath;

    //Properties
    //Checks that the date is today
    public DateOnly CreationDate { get; }

    //Title must contain a value
    public string Title 
    { 
        get { return _title; } 
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new PostCreationException($"Title could not be found. Please write a title.");
            }
            _title = value;
        }
    }
    //Description must contain a value and be less than 1000 characters
    public string Description 
    { 
        get { return _description; } 
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 1000)
            {
                throw new PostCreationException($"Description could not be found or it was too long.");
            }
            _description = value;
        }
    }
    //ImagePath must contain .png or .jpg
    public string ImagePath 
    { 
        get { return _imagePath; } 
        set
        {
            if (!value.Contains(".jpg") && !value.Contains(".png"))
            {
                throw new PostCreationException($"ImagePath was {value}, it should be a .png or a .jpg");
            }
            _imagePath = value;
        }
    }
    public int Id { get; }

    //Constructor
    public Post (string title, string description, string imagePath)
    {
        CreationDate = DateOnly.FromDateTime(DateTime.Now);
        Title = title;
        Description = description;
        ImagePath = imagePath;
        Id = nextId++;
    }

    //ToString Method
    public override string ToString()
    {
        return $"Post Id: {Id}\t|Date of creation: {CreationDate}\t|Title: {Title}\t|Description: {Description}\t|Image: {ImagePath}\t";
    }
}
