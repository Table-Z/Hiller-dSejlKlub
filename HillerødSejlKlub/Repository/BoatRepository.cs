using HSKlib.Interface;
using HSKlib.Model;

namespace HSKlib.Repository;

public class BoatRepository
{
    private Dictionary<int, Boat> _boatRepo = new Dictionary<int, Boat>();

    public Dictionary<int, Boat> BoatRepo
    {
        get { return _boatRepo; }
    }

    public BoatRepository() { }

    public void Create(Boat boat)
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

    //Needs implementation of Booking and Repair
    public List<Boat>? SearchByIsAvailable()
    {
        List<Boat>? tempList = default;

        return tempList;
    }
    public List<Boat>? FilterByIsAvailable()
    {
        List<Boat>? tempList = default;

        return tempList;
    }
}
