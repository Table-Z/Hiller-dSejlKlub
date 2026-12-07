using HSKlib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace HSKlib.Interface
{
    public interface IRepository<T>
    {
        void Create(T entry);
        T Get(int id);
        void Update(int id, T entry);
        void Delete(int id);
    }
}
