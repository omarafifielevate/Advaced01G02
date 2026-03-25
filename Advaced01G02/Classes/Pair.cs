using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Classes
{
    internal class Pair<TKey, TValue>
    {
        public Pair(TKey first, TValue second)
        {
            First = first;
            Second = second;
        }

        public TKey First { get; set; }
        public TValue Second { get; set; }

        public override string ToString()
        {
            return $"{First} : {Second}";
        }

    }
}
