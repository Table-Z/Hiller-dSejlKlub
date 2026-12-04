using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Repository;

public class BoatRepository : IRepository
{
    public Dictionary<int, Boat> BoatRepo { get; set; }

    public BoatRepository()
    {
        BoatRepo = new Dictionary<int, Boat>();
    }

    public void Create(Boat boat)
    {
        BoatRepo.Add(boat.Id, boat);
    }
    public void Remove(int id)
    {
        BoatRepo.Remove(id);
    }

    public void Create()
    {
        throw new NotImplementedException();
    }

    public void Update(int id)
    {
        throw new NotImplementedException();
    }
}
