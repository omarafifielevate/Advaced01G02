using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Advaced01G02.Classes
{
    internal static class Utility
    {
        //Swap, PrintArr, FindMax
        public static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);

        public static void PrintArr<T>(T[] arr)
        {
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
        }

        public static T? FindMax<T>(T[] values) where T : IComparable<T> //where T : INumber<T>
        {
            T max = default(T);
            foreach (var item in values)
            {
                max = item.CompareTo(max) > 0 ? item : max!;
            }
            return max;
        }

        
    }
}
