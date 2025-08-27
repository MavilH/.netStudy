using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal static class PersonExt
    {
        public static void Print(this Person person)
        {
            //phải có từ khoá this ở parameter
            Console.WriteLine(person.Name);
            Console.WriteLine(person.Age);
            //đây là một kiểu đưa hàm của class ra bên ngoài
            //hàm này hoàn toàn không tồn tại  trong class person nhưng 
            //khi ta Person.Print vẫn có thể in ra
            //Đây gọi là một hàm mở rộng
        }
    }
}
