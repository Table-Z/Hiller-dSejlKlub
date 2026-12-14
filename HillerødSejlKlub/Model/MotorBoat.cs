namespace HSKlib.Model;

public enum MotorBoatType
{
    PlanningHull,
    FlatBoatHull
}

public class MotorBoat : Boat
{
    public MotorBoatType MotorBoatType { get; set; }
    public int MotorInformation { get; set; }

    public MotorBoat(string model, string hullMaterial, string name, string buildYear,
                     string sailNumber, string winNo, int size, bool requireCOC,
                     int ageRequirement, MotorBoatType motorBoatType, int motorInformation)
                     : base(model, hullMaterial, name, buildYear , sailNumber, winNo, size, 
                            requireCOC, ageRequirement)
    {
        MotorBoatType = motorBoatType;
        MotorInformation = motorInformation;
    }
    public override string ToString()
    {
        return $"{Id} {Name}\t{Model}\t{HullMaterial}\t{BuildYear}\t{SailNo}\t{WIN}, " +
               $"{Size}\t{RequireCOC}\t{AgeRequirement}\t{MotorBoatType}\t{MotorInformation}";
    }
}
