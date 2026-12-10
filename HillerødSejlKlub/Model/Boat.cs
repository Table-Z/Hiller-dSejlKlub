using HSKlib.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.NetworkInformation;

namespace HSKlib.Model;

public abstract class Boat
{
    private static int nextId = 1;

    private readonly bool _isAvailable;
    private string _sailNo;
    private string _buildYear;
    private string _win;
    private int _size;
    private int _ageRequirement;
    private string _model;
    private string _hullMaterial;
    private string _name;
    private List<Repair> _repairLog = new List<Repair>();

    public int Id { get; }
    public bool RequireCOC { get; set; }

    //Model must have a value
    public string Model
    {
        get { return _model; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _model = value;
            }
            else throw new BoatRegistrationException("The boat must have a model!");
        }
    }
    //Hull material must have a value
    public string HullMaterial
    {
        get { return _hullMaterial; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _hullMaterial = value;
            }
            else throw new BoatRegistrationException("The boat must have a hull material!");
        }
    }
    //Name must have a value
    public string Name
    {
        get { return _name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _name = value;
            }
            else throw new BoatRegistrationException("The boat must have a name!");
        }
    }

    //Build Year must contain 4 numbers
    public string BuildYear
    {
        get { return _buildYear; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new BoatRegistrationException("The boat must have a build year!");
            if (value.Length == 4)
            {
                char[] array = value.ToCharArray();
                if (char.IsNumber(array[0]) && char.IsNumber(array[1]) && char.IsNumber(array[2]) && char.IsNumber(array[3]))
                {
                    _buildYear = value;
                }
                else throw new BoatRegistrationException("Build year must be numbers!");
            }
            else throw new BoatRegistrationException("Must be 4 characters long!");


        }
    }
    //Sailnumber must contain 3 letters followed by 4 numbers. Format: ABC1234
    public string SailNo
    {
        get { return _sailNo; }
        set
        {
            if (string.IsNullOrEmpty(value)) throw new BoatRegistrationException("The boat must have a sailnumber");
            if (value.Length == 7)
            {
                char[] array = value.ToCharArray();
                if (char.IsLetter(array[0]) && char.IsLetter(array[1]) && char.IsLetter(array[2]))
                {
                    if (char.IsNumber(array[3]) && char.IsNumber(array[4]) && char.IsNumber(array[5]) && char.IsNumber(array[6]))
                    {
                        _sailNo = value;
                    }
                    else throw new BoatRegistrationException("Last 4 characters of the sailnumber must be numbers! Format: ABC1234");
                }
                else throw new BoatRegistrationException("First 3 characters of the sailnumber must be letters! Format: ABC1234");
            }
            else throw new BoatRegistrationException("Sailnumber must be exactly 7 characters long! Format: ABC1234");
        }
    }
    //WIN(Watercraft Idententification Number), must contain 5 letters, followed by 5 numbers, followed by 1 letter followed by 3 numbers.
    //Format: ABABC12345A112
    public string WIN
    {
        get { return _win; }
        set
        {
            if (string.IsNullOrEmpty(value)) throw new BoatRegistrationException("The boat must have a WIN");
            if (value.Length == 14)
            {
                char[] array = value.ToCharArray();
                if (char.IsLetter(array[0]) && char.IsLetter(array[1]) && char.IsLetter(array[2]) && char.IsLetter(array[3]) && char.IsLetter(array[4]) &&
                    char.IsNumber(array[5]) && char.IsNumber(array[6]) && char.IsNumber(array[7]) && char.IsNumber(array[8]) && char.IsNumber(array[9]) &&
                    char.IsLetter(array[10]) && char.IsNumber(array[11]) && char.IsNumber(array[12]) && char.IsNumber(array[13]))
                {
                    _win = value;
                }
                else throw new BoatRegistrationException("Incorrect format. Format is : ABABC12345A112");
            }
            else throw new BoatRegistrationException("WIN must be exactly 14 characters long! Format: ABABC12345A112");
        }
    }
    //Size of ship must be greater than 0.
    public int Size
    {
        get { return _size; }
        set
        {
            if (int.IsNegative(value))
            {
                throw new BoatRegistrationException("Size must be greater than 0!");
            }
            else _size = value;
        }

    }
    //Age requirement must be greater than 0.
    public int AgeRequirement
    {
        get { return _ageRequirement; }
        set
        {
            if (int.IsNegative(value))
            {
                throw new BoatRegistrationException("Age must be greater than 0!");
            }
            else _ageRequirement = value;
        }
    }
    //Checks whether it is booked or there is a repair that makes it unable to sail
    public bool IsAvailable
    {
        get
        {
            foreach (Repair repair in _repairLog)
            {
                if(repair.Status == RepairStatus.NeedsRepair || repair.Status == RepairStatus.RepairOnGoing)
                {
                    return false;
                }
            }
            return true;
        }
    }
    public Boat(string model, string hullMaterial, string name, string buildYear,
                string sailNumber, string winNo, int size, bool requireCOC, int ageRequirement)
    {
        Id = nextId++;
        Model = model;
        HullMaterial = hullMaterial;
        Name = name;
        BuildYear = buildYear;
        SailNo = sailNumber;
        WIN = winNo;
        Size = size;
        RequireCOC = requireCOC;
        AgeRequirement = ageRequirement;
    }

    public abstract override string ToString();

    //Adds repair to a boat
    public void AddRepairToBoat(string reparation)
    {
        int highestId = 0;
        foreach (Repair existingRepair in _repairLog)
        {
            if (existingRepair.Id > highestId)
            {
                highestId = existingRepair.Id;
            }
        }
        int newId = highestId + 1;
        Repair repair = new Repair(newId, reparation);
        _repairLog.Add(repair);
    }

    //Gets the RepairLog for a boat
    public List<Repair> GetRepairLog()
    {
        foreach (Repair repair in _repairLog)
        {
            Console.WriteLine(repair);
        }
        return _repairLog;
    }
    
    //Changes status for the repair
    public string ChangeRepairStatus(int id)
    {
        foreach (Repair repair in _repairLog)
        {
            if (repair.Id == id)
                if (repair.Status == RepairStatus.NeedsRepair)
                {
                    repair.Status = RepairStatus.RepairOnGoing;
                    repair.ReparationDate = DateOnly.FromDateTime(DateTime.Now);
                }
                else repair.Status = RepairStatus.RepairCompleted;
                return $"Status has been changed to: {repair.Status}";
        }
        return null;
        
    }

}
