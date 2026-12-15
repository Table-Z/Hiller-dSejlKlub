namespace HSKlib.Model;

public enum MotorBoatType
{
    PlanningHull,
    FlatBoatHull
}

public class MotorBoat : Boat
{
    public MotorBoatType MotorBoatType { get; set; }
    public int HorsePower { get; set; }

    public MotorBoat(string model, string hullMaterial, string name, string buildYear,
                     string sailNumber, string winNo, int size, bool requireCOC,
                     int ageRequirement, MotorBoatType motorBoatType, int horsePower)
                     : base(model, hullMaterial, name, buildYear , sailNumber, winNo, size, 
                            requireCOC, ageRequirement)
    {
        MotorBoatType = motorBoatType;
        HorsePower = horsePower;
    }
    public override string ToString()
    {
        return $"|Boat ID: {Id}\n|Name: {Name}\n|Model: {Model}\n|Hull: {HullMaterial}\n|Build Year: {BuildYear}\n|Sail No: {SailNo}\n|WIN: {WIN}, " +
               $"|Size:{Size}\n|Requires COC: {RequireCOC}\n|Required Age: {AgeRequirement}\n|Type: {MotorBoatType}\n|Horse Power: {HorsePower}\n";
    }
}
