using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Zoo
{
    internal interface IShelter<in T> where T : Animal
    {
        //T GetAnimal();

        void Heal(T animal);
    }
}
