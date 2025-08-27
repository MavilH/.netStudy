using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal class AccessCounter
    {
        private int counter = 0;
        private static AccessCounter accessCounter = new AccessCounter();

        public static AccessCounter GetInstance()
        {
            return accessCounter;
        }

        public void Inc()
        {
            Console.WriteLine(++counter);
        }
    }
}
