using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HSKlib.Model;

public abstract class Boat
{
    private int _isAvailable;
    private string _sailNo;
    private string _buildYear;
    private string _winNo;
    private static int nextId = 1;
    public int Id { get; }
    public string Model { get; set; }
    public string HullMaterial { get; set; }
    public string Name { get; set; }
    public string BuildYear
    {
        get { return _buildYear; }
        set { }
    }
    public string SailNo
    {
        get { return _sailNo; }
        set { }

    }
    public string WINNo
    {
        get { return _winNo; }

    }
    public int Size { get; set; }
    public bool RequireCOC { get; set; }
    public int AgeRequirement { get; set; }
    public int IsAvailable
    {
        get { return _isAvailable; }
    }
    //public List<Maintenance> MaintenanceLog { get; set; }


    public Boat(string model, string hullMaterial, string name, string buildYear,
                string sailNumber, string winNo, int size, bool requireCOC, int ageRequirement)
    {
        Id = nextId++;
        Model = model;
        HullMaterial = hullMaterial;
        Name = name;
        BuildYear = buildYear;
        SailNo = sailNumber;
        WINNo = winNo;
        Size = size;
        RequireCOC = requireCOC;
        AgeRequirement = ageRequirement;
    }

    public abstract override string ToString();

}
