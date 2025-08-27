using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTutorial
{
    internal static class ReaderableExt
    {
        public static void Print(this IReadable readable)
        {
            Console.WriteLine(readable.name);
        }
    }
}
