using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method
{
    internal class Test
    {

        static void Main(string[] args)
        {
            MyClass mc = new MyClass() { m = 1000 };
            update(mc);
            Console.WriteLine(mc.m);
            update(ref mc.m);
            Console.WriteLine(mc.m);
        }
        private static void update(MyClass mc)
        {
            mc = new MyClass() { m = 2000 };
            mc.m = 4000;
        }
        private static void update(ref int a) => a += 200;
       
    }

    
}
