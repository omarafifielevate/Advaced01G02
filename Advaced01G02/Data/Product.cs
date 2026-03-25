using Advaced01G02.Zoo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Data
{
    internal class Product : BaseEntity
    {
        public Product(int id, string name, int price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public string Name { get; set; }
        public int Price { get; set; }


        public override string ToString()
        {
            return $"Id : {Id}, Name: {Name}, Price: {Price}";
        }

        public Product()
        {
            
        }
    }
}
