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
        if (_boatRepo.ContainsKey(id))
        {
            _boatRepo.Remove(id);
        }
    }
    public void Update(int id, Boat boat)
    {
        if (_boatRepo.ContainsKey(id))
        {
            _boatRepo.Remove(id);
            _boatRepo.Add(boat.Id, boat);
        }
    }
    public Boat? Get(int id)
    {
        Boat? boat = null;
        if (_boatRepo.ContainsKey(id))
        {
            boat = _boatRepo[id];
        }    
        return boat;
    }
    public List<Boat>? GetAll()
    {
        List<Boat>? allBoats = null;
        if (_boatRepo != null)
        {
            allBoats = _boatRepo.Values.ToList();
        }
        return allBoats;
    }

    //Returns a list of either all available or all unavailable boats.
    public List<Boat>? IsAvailable(bool availability)
    {
        List<Boat> tempList = new List<Boat>();
        List<Boat>? allBoats = GetAll();

        if (allBoats != null)
        {
            foreach(Boat boat in allBoats)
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
        }
        return tempList;
    }

    public List<Boat>? Search(SailBoatType sailBoatType)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is SailBoat sailBoat)
            {
                if (sailBoat.SailBoatType == sailBoatType)
                {
                    searchList.Add(sailBoat);
                }
            }
        }
        return searchList;
    }
    public List<Boat>? Search(MotorBoatType motorBoatType)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is MotorBoat motorBoat)
            {
                if (motorBoat.MotorBoatType == motorBoatType)
                {
                    searchList.Add(motorBoat);
                }
            }
        }
        return searchList;
    }
    public List<Boat>? Filter(SailBoatType sailBoatType)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is SailBoat sailBoat)
            {
                if (sailBoat.SailBoatType != sailBoatType)
                {
                    searchList.Add(sailBoat);
                }
            }
            if (boat is MotorBoat motorBoat)
            {
                searchList.Add(motorBoat);
            }
        }
        return searchList;
    }
    public List<Boat>? Filter(MotorBoatType motorBoatType)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is MotorBoat motorBoat)
            {
                if (motorBoat.MotorBoatType != motorBoatType)
                {
                    searchList.Add(motorBoat);
                }
            }
            if (boat is SailBoat sailBoat)
            {
                searchList.Add(sailBoat);
            }
        }
        return searchList;
    }
}
