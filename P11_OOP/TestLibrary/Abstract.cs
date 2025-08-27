using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLibrary
{
    public abstract class Abstract
    {

        //để tạo được các method abstract thì ta phải có khai báo abstract trên class
        public abstract void print_();
        //khi một class kế thừa 1 class abstract thì phải implement lại hết các abstract method, không thì class
        //kế thừa phải thành class abstract lun
    } 
}
