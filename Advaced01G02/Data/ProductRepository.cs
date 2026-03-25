using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Data
{
    internal class ProductRepository : IRepository<Product>
    {
        private readonly List<Product> _products = [];
        public void Add(Product entity) => _products.Add(entity);

        public void Delete(int id) => _products.Remove(GetById(id));

        public List<Product> GetAll() => _products;

        public Product GetById(int id) => _products.Find(p => p.Id == id)!;
    }
}
