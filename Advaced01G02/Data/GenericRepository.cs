using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Data
{
    internal class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly List<T> items = [];
        public void Add(T entity) => items.Add(entity);

        public void Delete(int id) => items.Remove(GetById(id));

        public List<T> GetAll() => items;

        public T GetById(int id) => items.Find(i => i.Id == id)!;
    }
}
