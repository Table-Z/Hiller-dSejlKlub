using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text;


namespace HSKlib.Repository;

public class MemberRepository 
{
    private Dictionary<int, Member> _memberRepo;


    public MemberRepository()
    {
       _memberRepo = new Dictionary<int, Member>();
    }

    public void Create(Member member)
    {   
        _memberRepo.Add(member.Id, member);
    }

    public void Delete(int id) 
    {
        _memberRepo.Remove(id);
    }

    public Member Update(int id, Member member)
    {
        Member memberToUpdate = GetById(id);
        if (memberToUpdate != null)
        {
            memberToUpdate.FirstName = member.FirstName;
            memberToUpdate.LastName = member.LastName;
            memberToUpdate.Age = member.Age;
            memberToUpdate.Address = member.Address;
            memberToUpdate.PhoneNo = member.PhoneNo;
            memberToUpdate.Mail = member.Mail;
            memberToUpdate.COC = member.COC;
        }
        return memberToUpdate;
    }
    
    
    public Member? GetById(int id)
    {
        if (_memberRepo.ContainsKey(id))

            return _memberRepo[id];
        
        return null;
    }

    public List<Member>? SearchByAge(string age)
    {
        List<Member>? tempList = null;
        foreach (KeyValuePair<int, Member> member in _memberRepo)
        {
            if (member.Value.Age == age)
            {
                tempList.Add(member.Value);
            }
        }
        return tempList;
    }
    public List<Member>? FilterByAge(string age)
    {
        List<Member>? tempList = null;
        foreach (KeyValuePair<int, Member> member in _memberRepo)
        {
            if (member.Value.Age != age)
            {
                tempList.Add(member.Value);
            }
        }
        return tempList;
    }

}