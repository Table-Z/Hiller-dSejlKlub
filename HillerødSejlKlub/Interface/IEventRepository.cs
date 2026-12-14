using HSKlib.Model;

namespace HSKlib.Interface;

public interface IEventRepository
{
    void Add(Event entry);
    Event? Get(int id);
    Event? Update(int id, Event entry);
    void Delete(int id);
}
