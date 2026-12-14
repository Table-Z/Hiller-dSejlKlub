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
        return $"{Id} {Name}\n{Model}\n{HullMaterial}\n{BuildYear}\n{SailBoatType}\n{SailNo}\n{WIN}\n" +
               $"{Size}\n{RequireCOC}\n{AgeRequirement}\n{SailBoatType}";
    }
}
