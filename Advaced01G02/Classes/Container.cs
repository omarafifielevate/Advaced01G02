using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02
{
    internal class Container<T> where T : class, new()
    {
        public Container(T value)
        {
            Value = value;
        }

        public T Value { get; set; }



        public override string ToString()
        {
            return $"{Value}";
        }

        public T GenerateInstance()
        {
            return new T();
        }
    }
}
