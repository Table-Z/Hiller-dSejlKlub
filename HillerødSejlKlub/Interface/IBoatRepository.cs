using HSKlib.Model;

namespace HSKlib.Interface;

public interface IBoatRepository
{
    void Add(Boat entry);
    Boat? Get(int id);
    Boat? Update(int id, Boat entry);
    void Delete(int id);
}