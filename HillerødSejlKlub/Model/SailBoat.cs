using System;
using System.Collections.Generic;
using System.Text;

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

    public string PrintSailBoatType()
    {
        string result = SailBoatType switch
        {
            SailBoatType.OptimistJolle => "Optimist Jolle",
            _ => ""
        };
        return result;
    }

    public override string ToString()
    {
        return $"{Id} {Name}, {Model}, {HullMaterial}, {BuildYear}, {PrintSailBoatType}, {WINNo}, " +
               $"{Size}, {RequireCOC}, {AgeRequirement}, {SailBoatType}";
    }
}
