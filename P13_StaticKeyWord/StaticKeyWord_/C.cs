using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal class C
    {
        public static int? x { get; set; }
        public int y;
        public void Print(int x)
        {
            //Console.WriteLine(this.x); không xài đc từ khoá this vì đây là x chung chứ k phải của riêng 
            //đối tượng đó
            Console.WriteLine(C.x);
        }

        /*
         --static method--
        y = 20;  sẽ không truy cập vào được biến y vì trong hàm static chỉ truy cập đc các biến static thoi
        Nếu không phải 1 static method thì sẽ truy cập đc cả hai loại static và không có static
        Một hàm static có thể gọi mà không cần tạo instance
         */
        public static void F()
        {
            x = 10;

        }
        /*
         static contructer sẽ được gọi tự động, nạp dữ liệu khi dữ liệu đó đc xài lần đầu
        Vì được gọi tự động nên không có cách truyền tham số nên nó không có tham số nào cả
         */
        static C()
        {
            int x = 10;
            Console.WriteLine(x);
            C.x = 1000;
            Console.WriteLine(C.x);
            //đây là 2 biến khác nhau
        }

    }
}
