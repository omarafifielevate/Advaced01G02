using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Data
{
    internal class Employee : BaseEntity
    {
        public Employee(int id, string name, int price)
        {
            Id = id;
            Name = name;
            Salary = price;
        }

        public string Name { get; set; }
        public int Salary { get; set; }


        public override string ToString()
        {
            return $"Id : {Id}, Name: {Name}, Price: {Salary}";
        }

        public Employee()
        {

        }
    }
}
