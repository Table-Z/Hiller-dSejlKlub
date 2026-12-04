using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Model
{
    public class Member
    {
        //Properties
        private static int nextId = 1;
        public int Id { get; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Age { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string Mail { get; set; }
        public bool COC { get; set; }


        //Constructor

        public Member (string firstName, string lastName, string age, string address, string phoneNo, string mail, bool coc)
        {
            Id = nextId++;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Address = address;
            PhoneNo = phoneNo;
            Mail = mail;
            COC = coc;
        }

        //ToString Method

        public override string ToString()
        {
            return $"{Id}, {FirstName}, {LastName}, {Age}, {Address}, {PhoneNo}, {Mail}, {COC}";
        }



        



    }
}
