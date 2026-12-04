using HSKlib.Interface;
using HSKlib.Model;

namespace HSKlib.Repository;

public class BoatRepository
{
    public Dictionary<int, Boat> BoatRepo { get; }

    public BoatRepository()
    {
        BoatRepo = new Dictionary<int, Boat>();
    }

    public void Create(Boat boat)
    {
        BoatRepo.Add(boat.Id, boat);
    }
    public void Delete(int id)
    {
        BoatRepo.Remove(id);
    }
    public void Update(int id, Boat boat)
    {
        BoatRepo.Remove(id);
        BoatRepo.Add(boat.Id, boat);
    }
    public Boat Get(int id)
    {
        return BoatRepo[id];
    }
}
