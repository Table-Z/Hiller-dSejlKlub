using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository;

public class PostRepository : IPostRepository
{
    List<Post> _posts = new List<Post>();

    public void Add(Post post)
    {
        _posts.Add(post);
    }

    public void Delete(int id)
    {
        foreach (Post entry in _posts)
        {
            if (entry.Id == id)
            {
                _posts.Remove(entry);
                break;
            }
        }
    }

    public void Update(int updatePost, Post newPost)
    {
        Post? postToUpdate = null;
        foreach (Post entry in _posts)
        {
            if (entry.Id == updatePost)
            {
                postToUpdate = entry;
            }
        }
        if (postToUpdate != null)
        {
            _posts.Remove(postToUpdate);
            _posts.Add(newPost);
        }

    }
    public Post? Get(int id)
    {
        Post? postToGet = null;
        foreach (Post entry in _posts)
        {
            if (entry.Id == id)
            {
                postToGet = entry;
            }
        }
        return postToGet;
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
    public List<Post>? GetAll()
    {
        List<Post>? allPost = null;
        if (_posts != null)
        {
            allPost = _posts;
        }
        return allPost;
    }
}
