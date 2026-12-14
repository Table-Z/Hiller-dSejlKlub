using HSKlib.Model;

namespace HSKlib.Interface;

public interface IMemberRepository
{
    void Add(Member entry);
    Member? Get(int id);
    Member? Update(int id, Member entry);
    void Delete(int id);
}
