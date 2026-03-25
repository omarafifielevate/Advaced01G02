using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Classes
{
    internal class MyStack<T>
    {
        private T[] values;
        private readonly int capacity;
        private int top = 0;
        public int Count => top;

        public MyStack(int capacity)
        {
            this.capacity = capacity;
            values = new T[capacity];
        }

        //Push
        public void Push(T item)
        {
            if(capacity > top + 1)
                values[top++] = item;
        }
        //Pop

        public void Pop()
        {
            if(Count > 0)
                top--;
        }

        //Top
        public T Top()
        {
            return values[top-1];
        }





    }
}
