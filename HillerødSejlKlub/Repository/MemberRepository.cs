using HSKlib.Model;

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
            memberToUpdate.AgeRequirementMet = member.AgeRequirementMet;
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
            if (member.Value.AgeRequirementMet == age)
            {
                tempList.Add(member.Value);
            }
        }
        return tempList;
    }

    public List<Member>? Search(string? firstName = null, string? lastName = null, string? age = null, string? address = null, 
                                string? phoneNo = null, string? mail = null, bool? coc = null)
    {
        List<Member>? tempList = _memberRepo.Values.ToList();

        foreach (Member member in tempList)
        {
            if ((firstName != null && member.FirstName != firstName) || 
                (lastName != null && member.LastName != lastName) ||
                (age != null && member.AgeRequirementMet != age) ||
                (address != null && member.Address != address) ||
                (phoneNo != null && member.PhoneNo != phoneNo) ||
                (mail != null && member.Mail != mail) ||
                (coc != null && member.COC != coc))
            {
                tempList.Remove(member);
            }
        }

        return tempList;
    }


    public List<Member>? FilterByAge(string age)
    {
        List<Member>? tempList = null;
        foreach (KeyValuePair<int, Member> member in _memberRepo)
        {
            if (member.Value.AgeRequirementMet != age)
            {
                tempList.Add(member.Value);
            }
        }
        return tempList;
    }

}