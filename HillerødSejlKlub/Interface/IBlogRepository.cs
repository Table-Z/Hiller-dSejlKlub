using HSKlib.Model;

namespace HSKlib.Interface;

public interface IBlogRepository
{
    void Add(Post entry);
    Post Get(int id);
    void Update(int id, Post entry);
    void Delete(int id);
    List<Post> GetAll();
    List<Post>? GetByTitle();
    List<Post>? GetByDescription();
}
