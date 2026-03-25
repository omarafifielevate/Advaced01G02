using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Zoo
{
    internal class Animal
    {
        public Animal(string name)
        {
            Name = name;
        }

        public string Name { get; set; }


        public virtual void Speak()
        {
            Console.WriteLine("Generic Sound");
        }

    }
}
