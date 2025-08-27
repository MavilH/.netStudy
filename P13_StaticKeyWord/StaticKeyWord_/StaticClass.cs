using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal static class StaticClass
    {
        //một static Class thì chỉ chứa được các thành phần static thoi
        //còn nếu trong đó chứa 1 cái j đó k static thì class đó không thể khai báo là static
        static int a = 10;
        //int b = 100; không đc
        static void F() { }//bth
        //void F1(int a) { } không đc
        
    }
}
