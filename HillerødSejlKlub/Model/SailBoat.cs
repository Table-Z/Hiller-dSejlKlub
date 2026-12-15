namespace HSKlib.Model;

public enum SailBoatType
{
    OptimistJolle,
    FEVAJolle,
    LaserJolle,
    TeraJolle,
    Sniper,
    Wayfarer,
    Zoom,
    EuropaJolle
}

public class SailBoat : Boat
{
    public SailBoatType SailBoatType { get; set; }
    public SailBoat(string model, string hullMaterial, string name, string buildYear,
                 string sailNumber, string winNo, int size, bool requireCOC,
                 int ageRequirement, SailBoatType sailBoatType)
                 : base(model, hullMaterial, name, buildYear, sailNumber, winNo, size,
                        requireCOC, ageRequirement)
    {
        SailBoatType = SailBoatType;
    }

    public override string ToString()
    {
        return $"|Boat ID: {Id}\n|Name: {Name}\n|Model: {Model}\n|Hull: {HullMaterial}\n|Build Year: {BuildYear}\n|Sail No: {SailNo}\n|WIN: {WIN}, " +
               $"|Size:{Size}\n|Requires COC: {RequireCOC}\n|Required Age: {AgeRequirement}\n|Type: {SailBoatType}\n";
    }
}
