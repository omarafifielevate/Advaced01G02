using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Zoo
{
    internal class AnimalShelter : IShelter<Animal>
    {
        public Animal GetAnimal()
        {
            return new Animal("Animal");
        }

        public void Heal(Animal animal)
        {
            Console.WriteLine("Healing");
        }
    }
}
