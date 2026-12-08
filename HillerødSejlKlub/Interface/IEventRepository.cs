using HSKlib.Model;

namespace HSKlib.Interface;

public interface IEventRepository
{
    void Add(Event entry);
    Event Get(int id);
    void Update(int id, Event entry);
    void Delete(int id);
    List<Event> GetAll();
    List<Event>? GetPastEvents();
    List<Event>? GetFutureEvents();
}
