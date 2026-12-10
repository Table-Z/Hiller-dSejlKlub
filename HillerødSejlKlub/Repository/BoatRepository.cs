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

    public List<Boat>? Search(bool? requireCOC = null, int? ageRequirement = null, SailBoatType? sailBoatType = null, 
                              MotorBoatType? motorBoatType = null)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is SailBoat sailBoat)
            {
                if ((requireCOC == null || sailBoat.RequireCOC == requireCOC) &&
                    (ageRequirement == null || sailBoat.AgeRequirement == ageRequirement) &&
                    (sailBoatType == null || sailBoat.SailBoatType == sailBoatType))
                {
                    searchList.Add(sailBoat);
                }

            }
            if (boat is MotorBoat motorBoat)
            {
                if ((requireCOC == null || motorBoat.RequireCOC == requireCOC) &&
                    (ageRequirement == null || motorBoat.AgeRequirement == ageRequirement) &&
                    (sailBoatType == null || motorBoat.MotorBoatType == motorBoatType))
                {
                    searchList.Add(motorBoat);
                }

            }
        }
        return searchList;
    }
    public List<Boat>? Filter(bool? requireCOC = null, int? ageRequirement = null, SailBoatType? sailBoatType = null,
                            MotorBoatType? motorBoatType = null)
    {
        List<Boat>? tempList = IsAvailable(true);
        List<Boat>? searchList = new List<Boat>();

        foreach (Boat boat in tempList)
        {
            if (boat is SailBoat sailBoat)
            {
                if ((requireCOC != null && sailBoat.RequireCOC != requireCOC) ||
                    (ageRequirement != null && sailBoat.AgeRequirement != ageRequirement) ||
                    (sailBoatType != null && sailBoat.SailBoatType != sailBoatType))
                {
                    searchList.Add(sailBoat);
                }

            }
            if (boat is MotorBoat motorBoat)
            {
                if ((requireCOC != null && motorBoat.RequireCOC != requireCOC) &&
                    (ageRequirement != null || motorBoat.AgeRequirement != ageRequirement) &&
                    (sailBoatType != null || motorBoat.MotorBoatType != motorBoatType))
                {
                    searchList.Add(motorBoat);
                }

            }
        }
        return searchList;
    }
}
