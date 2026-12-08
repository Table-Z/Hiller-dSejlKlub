using HSKlib.Model;

namespace HSKlib.Interface;

public interface IMemberRepository
{
    void Add(Member entry);
    Member Get(int id);
    Member Update(int id, Member entry);
    void Delete(int id);
    List<Member> GetAll();
    List<Member>? Search(string? firstName = null, string? lastName = null, string? age = null, string? address = null,
                         string? phoneNo = null, string? mail = null, bool? coc = null);
    List<Member>? Filter(string? firstName = null, string? lastName = null, string? age = null, string? address = null,
                         string? phoneNo = null, string? mail = null, bool? coc = null);
}
