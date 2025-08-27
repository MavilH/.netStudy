using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Fish : Animal
        //hai đối tượng nếu khác name space khi muốn kế thừa phải using namespace có class muốn kế thừa
    {
        public override void Move()
        {
            Console.WriteLine("Swim");
        }
    }
}
