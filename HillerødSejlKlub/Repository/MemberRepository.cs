using HSKlib.Interface;
using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;


namespace HSKlib.Repository
{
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

        public void Update(int id, Member member)
        {
            _memberRepo.Remove(id);
            _memberRepo.Add(member.Id, member);
        }
        
        
        public Member Get(int id)
        {
            if (_memberRepo.ContainsKey(id))
            {
                return _memberRepo[id];
            }
            return null;
        }
        
    }
}
