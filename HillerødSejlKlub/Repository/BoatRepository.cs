using HSKlib.Interface;
using HSKlib.Model;

namespace HSKlib.Repository;

public class BoatRepository : IBoatRepository
{
    private Dictionary<int, Boat> _boatRepo = new Dictionary<int, Boat>();

    public BoatRepository() { }

    public void Add(Boat boat)
    {
        _boatRepo.Add(boat.Id, boat);
    }
    public void Delete(int id)
    {
        _boatRepo.Remove(id);
    }
    public void Update(int id, Boat boat)
    {
        _boatRepo.Remove(id);
        _boatRepo.Add(id, boat);
    }
    public Boat Get(int id)
    {
        return _boatRepo[id];
    }
    public List<Boat> GetAll()
    {
        return _boatRepo.Values.ToList();
    }

    //Needs implementation of Booking and Repair
    List<Boat>? IsAvailable(bool availability)
    {
        return null;
    }
}
