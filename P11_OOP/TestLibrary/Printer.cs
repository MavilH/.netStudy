using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLibrary
{
    public class Printer
    {
        //mỗi class sẽ có một contructer ngầm định k làm gì hết cũng k nhận gì hết
        public string? name { get; set; } //? sau string là cho phép nhận null
        public required int test { get; set; }
        //thêm required sẽ bắt người dùng init giá trị cho biến này khi gọi consturcter
        public Printer(string name, int test)
        {
            this.name = name;
            this.test = test;
            Test();
            //nếu không có this ở đó thì nó sẽ không gán giá trị vào name của class mà gán lại ngược vào biến name truyền vào
        }
        public Printer(string name)
        {
            this.name = name;
            Test();
            //nếu không có this ở đó thì nó sẽ không gán giá trị vào name của class mà gán lại ngược vào biến name truyền vào
        }
        public Printer()
        {
            
            

            //nếu không có this ở đó thì nó sẽ không gán giá trị vào name của class mà gán lại ngược vào biến name truyền vào
        }

        public void Test()
        {
            Console.WriteLine(name);
            Console.WriteLine(test);
        }

        public static void Print(String s)
        {
            
            Console.WriteLine(s);
        }
    }
}
