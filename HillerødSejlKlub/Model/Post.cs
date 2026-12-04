using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Model
{
    public class Post
    {
        //Properties
        public DateTime CreationDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }

        //Constructor
        public Post (DateTime creationDate, string title, string description, string imagePath)
        {
            CreationDate = creationDate;
            Title = title;
            Description = description;
            ImagePath = imagePath;
        }

        //ToString Method
        public override string ToString()
        {
            return $"Post:\n|Date of creation: {CreationDate}\n|Title: {Title}\n|Description: {Description}\n|Image: {ImagePath}\n";
        }
    }
}
