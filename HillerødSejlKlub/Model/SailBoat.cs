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
        return $"{Id} {Name}\t{Model}\t{HullMaterial}\t{BuildYear}\t{SailBoatType}\t{SailNo}\t{WIN}\t" +
               $"{Size}\t{RequireCOC}\t{AgeRequirement}\t{SailBoatType}";
    }
}
