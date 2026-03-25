using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Zoo
{
    internal class CatShelter : IShelter<Cat>
    {
        public Cat GetAnimal()
        {
            return new Cat("Meshmesh");
        }

        public void Heal(Cat animal)
        {
            Console.WriteLine("Healing");
        }
    }
}
