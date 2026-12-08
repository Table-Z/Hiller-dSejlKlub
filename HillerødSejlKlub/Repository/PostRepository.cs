using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository
{
    public class PostRepository
    {
        List<Post> _posts = new List<Post>();

        public void Create(Post post)
        {
            _posts.Add(post);
        }

        public void Delete(Post post)
        {
            _posts.Remove(post);
        }

        public void Update(Post post)
        {
            _posts.Remove(post);
            _posts.Add(post);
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
        public List<Post> GetPosts()
        {
            foreach (Post post in _posts)
            {
                Console.WriteLine(post);
            }
            return null;
        }
    }
}
