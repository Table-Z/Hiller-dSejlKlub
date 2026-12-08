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

    //Filter
    //If a parameter is null, then accept the member.
    //A property must match the given criteria. Must meet all criteria.
    //All parameters are optional.
    public List<Member>? Search(string? firstName = null, string? lastName = null, string? age = null, string? address = null, 
                                string? phoneNo = null, string? mail = null, bool? coc = null)
    {
        List<Member>? tempList = _memberRepo.Values.ToList();
        List<Member>? searchList = new List<Member>();

        foreach (Member member in tempList)
        {
            if ((firstName == null || member.FirstName == firstName) && 
                (lastName == null || member.LastName == lastName) &&
                (age == null || member.Age == age) &&
                (address == null || member.Address == address) &&
                (phoneNo == null || member.PhoneNo == phoneNo) &&
                (mail == null || member.Mail == mail) &&
                (coc == null || member.COC == coc))
            {
                searchList.Add(member);
            }
        }

        return searchList;
    }


    //Filter
    //A parameter must be provided and a property must not match the given criteria, then accept the member. Must meet all criteria.
    //All parameters are optional.
    public List<Member>? Filter(string? firstName = null, string? lastName = null, string? age = null, string? address = null,
                                string? phoneNo = null, string? mail = null, bool? coc = null)
    {
        List<Member>? tempList = _memberRepo.Values.ToList();
        List<Member>? filterList = new List<Member>();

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
                filterList.Add(member);
            }
        }

        return filterList ;
    }

}