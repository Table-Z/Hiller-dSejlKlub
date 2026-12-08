using HSKlib.Model;

namespace HSKlib.Interface;

public interface IBoatRepository
{
    void Add(Boat entry);
    Boat Get(int id);
    void Update(int id, Boat entry);
    void Delete(int id);
    List<Boat> GetAll();
    List<Boat>? IsAvailable(bool availability);
}