using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Data
{
    internal interface IRepository<T>
    {
        //Add
        void Add(T entity);
        //Delete
        void Delete(int id);
        //GetById
        T GetById(int id);
        //GetAll
        List<T> GetAll();

    }
}
