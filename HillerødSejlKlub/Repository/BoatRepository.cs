using HSKlib.Interface;
using HSKlib.Model;

namespace HSKlib.Repository;

public class BoatRepository : IBoatRepository
{
    private Dictionary<int, Boat> _boatRepo = new Dictionary<int, Boat>();

    public BoatRepository() { }

    public void Add(Boat boat)
    {
        _boatRepo.TryAdd(boat.Id, boat);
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

    //Returns a list of either all available or all unavailable boats.
    public List<Boat>? IsAvailable(bool availability)
    {
        List<Boat> tempList = new List<Boat>();
        foreach(Boat boat in GetAll())
        {
            if (availability == true)
            {
                if (boat.IsAvailable == true)
                {
                    tempList.Add(boat);
                }
            }
            else
            {
                if (boat.IsAvailable == false)
                {
                    tempList.Add(boat);
                }
            }
        }
        return tempList;
    }
}
