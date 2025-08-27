using System.Runtime.CompilerServices;
using TestLibrary;

namespace OOP_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
            /*
             để xài đc class ở essambly khác thì chúng ta phải reference (add project reference) tới essambly đó (xog dựa trên access modifier của class đó rồi xử dụng)
             */
            Printer printer = new Printer("haha") { 
                
                test = 1 }; //sau khi chạy xog contructer thì test ms có giá trị là 1, nếu trong constructer có hàm Test() thì nó vẫn tính
                            //là hàm constructer vẫn chưa chạy xog

            printer.Test();// lúc này ms in ra là 1

            InheritancePrinter i = new InheritancePrinter("aaa", 1, 2) { test = 10};

            Console.WriteLine($"{i.name} | {i.test} | {i.resolution}");
            //var a = new TestLibrary.Abstract();
            //ta không thể tạo một đối tượng từ classAbstract


            var a = new A();
            a.B();
            a.A_();
            //a có cả method B và A_
        }
    }
   
}
