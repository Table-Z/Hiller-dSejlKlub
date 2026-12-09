using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository
{
    public class PostRepository : IBlogRepository
    {
        List<Post> _posts = new List<Post>();

        public void Add(Post post)
        {
            _posts.Add(post);
        }

        public void Delete(Post post)
        {
            _posts.Remove(post);
        }

        public void Update(Post updateEntry, Post newEntry)
        {
            _posts.Remove(updateEntry);
            _posts.Add(newEntry);
        }
        public Post? Get(Post post)
        {
            return null;
        }

        //Gets a post based on the title 
        public Post GetByTitle(string title)
        {
           foreach (var post in _posts)
           {
                if (title.Equals(post.Title))
                {
                    return post;
                }
           }
            return null;
        }
        //Gets a post based on if the description contains a specific keyword
        public Post GetByDescription(string searchDescription)
        {
            foreach (var post in _posts)
            {
                if (post.Description.Contains(searchDescription))
                {
                    return post;
                }
            }
            return null;
        }

        //Gets all posts
        public List<Post> GetAll()
        {
            foreach (Post post in _posts)
            {
                Console.WriteLine(post);
            }
            return null;
        }
    }
}
