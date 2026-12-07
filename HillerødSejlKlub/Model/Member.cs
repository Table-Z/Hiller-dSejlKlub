using HSKlib.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Model
{
    public class Member
    {
        //Instans felts
        private static int nextId = 1;
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _age;
        private string _address;
        private string _phoneNo;
        private string _mail;
        private bool _coc;

        //Properties
       
        public int Id { get; }
       
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //{
                //    _firstName = value;
                //}
                //else throw new MemberRegistrationException("A member must have a firstname");
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //{
                //    _lastName = value;
                //}
                //else throw new MemberRegistrationException("A member must have a lastname");

            }

        }

        public string Age
        {
            get { return _age; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //{
                //    _age = value;
                //}
                //else throw new MemberRegistrationException("A member must have an age");
            }
        }

        public string Address 
        { 
            get { return _address; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //{
                //    _address = value;
                //}
                //else throw new MemberRegistrationException("A member must have an address");
            }
        }

        public string PhoneNo
        {
            get { return _phoneNo; }
            set
            {
                //if (value == null)
                //    throw new MemberRegistrationException("Phonenumber is null");
                //if (value.Length < 8 || value.Length > 11)
                //    throw new MemberRegistrationException("Phonenumber must be between 8 and 12 characters");
                _phoneNo = value;

            }
        }

        public string Mail
        {
            get { return _mail; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //{
                //    _mail = value;
                //}
                //else throw new MemberRegistrationException("A member must have an age");
            }
        }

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
            return $"Member: {Id}, {FirstName}, {LastName}, {Age}, {Address}, {PhoneNo}, {Mail}, {COC}";
        }



        



    }
}
