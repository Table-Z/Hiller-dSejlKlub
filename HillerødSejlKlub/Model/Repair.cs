using HSKlib.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Model
{
    public enum RepairStatus
    {
        NeedsRepair,
        RepairOnGoing,
        RepairCompleted,
    }
    public class Repair
    {
        //Instance fields
        private string _reparation;
        private DateOnly _registrationDate;
        private static int nextId = 1;
        public int Id;
        //RegistrationDate must be today
        public DateOnly RegistrationDate 
        { get { return _registrationDate; } 
            set
            {
                if (value != DateOnly.FromDateTime(DateTime.Now))
                {
                    throw new RepairException($"The registration date was: {value}, it should be today.");
                }
                _registrationDate = value;
            }
        }
        //Reperation must have a value 
        public string Reparation 
        { get { return _reparation; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new RepairException($"Description of reparation was not found");
                }
                _reparation = value;
            } 
        }
        public DateOnly ReparationDate { get; set; }
        public RepairStatus Status { get; set; }
        public Boat Boat { get; set; }

        public Repair (DateOnly registrationDate, string reparation, Boat boat)
        {
            DateOnly standard = new DateOnly(1111, 11, 11);
            RegistrationDate = registrationDate;
            Reparation = reparation;
            Status = RepairStatus.NeedsRepair;
            ReparationDate = standard; 
            Boat = boat;
            Id = nextId++;
        }

        public override string ToString()
        {
            return $"Repair ID: {Id}\n|Boat ID: {Boat.Id}\n|Registration date: {RegistrationDate}\n|Reparation: {Reparation}\n|Reparation date: {ReparationDate}\n|Repair status: {Status}\n";
        }

        public string ChangeRepairStatus(int id)
        {
            if (Status == RepairStatus.NeedsRepair)
            {
                Status = RepairStatus.RepairOnGoing;
                ReparationDate = DateOnly.FromDateTime(DateTime.Now);
            }
            else Status = RepairStatus.RepairCompleted;
            
            return $"Status has been changed to: {Status}";
        }
    }
}
