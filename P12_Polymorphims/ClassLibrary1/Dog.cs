using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Dog : Animal
    {
        public override void Move()
        {
            Console.WriteLine("Run");
        } 
        public void Hehe()
        {
            Console.WriteLine("Hehe");
        }
        
    }
}
