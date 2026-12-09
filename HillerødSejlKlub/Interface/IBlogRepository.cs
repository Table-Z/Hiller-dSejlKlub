using HSKlib.Model;

namespace HSKlib.Interface;

public interface IBlogRepository
{
    void Add(Post entry);
    Post Get(Post entry);
    void Update(Post updateEntry, Post newEntry);
    void Delete(Post entry);
}
