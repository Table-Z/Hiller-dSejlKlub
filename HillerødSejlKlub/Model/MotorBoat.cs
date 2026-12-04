using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Model;

public enum MotorBoatType
{
    PlanningHull,
    FlatBoatHull
}

public class MotorBoat : Boat
{
    public MotorBoatType MotorBoatType { get; set; }
    public string MotorInformation { get; set; }

    public MotorBoat(string model, string hullMaterial, string name, string buildYear,
                     string sailNumber, string winNo, int size, bool requireCOC,
                     int ageRequirement, MotorBoatType motorBoatType, string motorInformation)
                     : base(model, hullMaterial, name, buildYear , sailNumber, winNo, size, 
                            requireCOC, ageRequirement)
    {
        MotorBoatType = motorBoatType;
        MotorInformation = motorInformation;
    }
    public override string ToString()
    {
        return $"{Id} {Name}, {Model}, {HullMaterial}, {BuildYear}, {SailNumber}, {WINNo}, " +
               $"{Size}, {RequireCOC}, {AgeRequirement}, {MotorBoatType}, {MotorInformation}";
    }
}
