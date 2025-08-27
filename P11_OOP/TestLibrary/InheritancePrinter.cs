using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLibrary
{
    public class InheritancePrinter : Printer
    {
        //a : b là a kế thừa b
        //để kế thừa được thì phải cùng namespace
        public int resolution { get; set; }
        public InheritancePrinter()
        {
        }

        public InheritancePrinter(string name, int test, int resolution) : base(name, test) //gọi là constructer ở lớp cha có truyền vào name và test
        {
            this.resolution = resolution;

        }
    }
}
