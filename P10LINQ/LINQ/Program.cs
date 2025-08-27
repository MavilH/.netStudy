namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Language Integrated Query(LINQ)
            /*
             LINQ = Language Integrated Query

            Là cú pháp truy vấn tích hợp sẵn trong C# để thao tác dữ liệu (giống như SQL, nhưng viết trong code C#).

            Dùng được với: mảng, List, Dictionary, XML, database (Entity Framework)…

            Nó giúp code ngắn gọn, dễ đọc, dễ filter/sắp xếp/tìm kiếm.
            */

            var dataSource = GetIntNumber();
            Print(dataSource);
            //Query Syntax
            var ns = from n in dataSource
                     where GreaterThan0(n) && n % 2 == 0 //đây là một nơi nhận giá trị bool, ta có thể dùng 1 hàm trả về bool ở where đều oke
                     select n;
            //Trong đống này, cái nào thỏa điều kiện...., lấy cho tôi: câu LINQ này nghĩa là vậy
            //khi khai báo một câu lệnh LINQ thì khi nào ta lấy dữ liệu từ câu lệnh LINQ đó
            //thì nó ms chạy câu lệnh đó, nó sẽ được lưu trong bộ nhớ cho tới khi ta tương tác vs nó (in, xóa, sửa)
            //VD khi ta dùng hàm Print(ns) thì nó ms chạy câu lệnh LINQ để lấy giá trị cho ns (vì vậy khi nào chạy tới hàm Print thì
            //mấy câu lệnh trong lúc lấy giá trị cho ns ms chạy vd như GreaterThan0)
            Console.ReadLine();
            Print(ns);
            Console.WriteLine(ns.Sum());
            Console.WriteLine(ns.Count());

            //Cách viết khác
            //Method Syntax
            ns = dataSource.Where(n => GreaterThan0(n) && n % 2 == 0);
            Print(ns);
            //where ở đây là một hàm nhận vào một hàm khác và vì ở đây dataSource là IEnumerable<int>
            //mêm where sẽ trả về IEnumberable<int> chứa các biến thỏa điều kiện

        }

        static bool GreaterThan0(int n)
        {
            Console.WriteLine($"{n} > 0 : {n > 0}");
            return (n > 0);
        }
        static IEnumerable<int> GetIntNumber()
        {
            //khai báo kiểu trả về là IEnumerable
            //để tăng tính cơ động khi xử dụng vs Linq
            var ns = new int[] { 1, 26, 36363, 5252, 622, 6664, 0, -222, 42249, 3466, 113156, -2525 };
          
            return ns;
            //vì mảng ns là mảng int, cũng implement từ IEnumerable
            //nên trả về hợp lệ
        }

        static void Print(IEnumerable<int> values)
        {
            Console.WriteLine("------------------------");
            foreach(var value in values){
                Console.WriteLine($"\t{value}");
            }
        }
    }
}
