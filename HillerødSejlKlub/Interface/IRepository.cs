using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Interface
{
    public interface IRepository
    {
        void Create();
        void Update(int id);
        void Remove(int id);
    }
}
