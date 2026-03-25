using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Classes
{
    internal class SafeList<T>
    {
        private readonly List<T> _list = [];

        public void Add(T item) { _list.Add(item); }

        public T? GetItem(int index)
        {
            if(index < _list.Count)
                return _list[index];
            return default(T);
        }
    }
}
