using HSKlib.Model;

namespace HSKlib.Interface;

public interface IPostRepository
{
    void Add(Post entry);
    Post? Get(int id);
    void Update(int id, Post newEntry);
    void Delete(int id);
}
