using System.Threading.Channels;

namespace Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Collection được sinh ra hổ trợ lưu trữ các đối tương,
            //Dữ liệu và cung cấp các phương thức hổ trợ để tương tác
            //với các đối tượng ở trong Collection
            //Khác với array thì kích thước của Collection có thể thay đổi

            var list = new List<string>(); //List là collection

            int choice = 1;
            //khi tạo một biến cục bộ(local variable) trong
            //C#, ta phải gán giá trị cho nó trước nếu không sẽ
            //báo lỗi vì C# không mong muốn các biến không có giá trị
            //gây ra lỗi khó tìm.
            do
            {
                PrintMenu();
                GetChoice(ref choice);
                switch (choice)
                {
                    case 1:
                        {
                            ReadStrings(list);
                            break;
                        }
                    case 2:
                        {
                            Print(list);
                            break;
                        }
                    case 3:
                        {
                            Sort(list);
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Bye");
                            break;
                        }
                }
            } while (choice != 0);
        }

        private static void ReadStrings(List<string> list)
        {
            Console.WriteLine("Enter String for list(enter exit to end this function)");
            String s;
            do
            {
                s = Console.ReadLine();
                list.Add(s);
                Console.Write("Nhập tiếp đi đại ca(nhập exit để out nhe): ");
            } while (!s.Equals("exit", StringComparison.OrdinalIgnoreCase));
            list.RemoveAt(list.Count - 1);
            //có 3 kiểu so sánh chuỗi là
            /*
            == : so sánh nội dung bên trong, phân biệt hoa thường, trả về bool
            Equals: so sánh nội dung, có thể cung cấp tính chất so sánh thông qua StringComparision
            String.Compare: so sánh hai chuỗi trả về kiểu int (như đã biết)
             */
        }

        private static void Print(List<string> list)
        {
            //xài any thay vì empty, nghĩa trên mặt chữ
            if (!list.Any())
            {
                Console.WriteLine("This list is Empty");
            }
            else
            {
                foreach (var s in list)
                {
                    Console.Write($"\t{s}");
                }
            }
        }

        private static void Sort(List<string> list)
        {
            if (!list.Any())
            {
                Console.WriteLine("This list is Empty");
            }
            else
            {
                list.Sort((a,b) => b.CompareTo(a));
                Console.WriteLine("Sorting Successfully");
            }
        }

        private static void GetChoice(ref int choice)
        {
            bool isContineuous = true;
            do
            {
                Console.Write("Enter your choice: ");
                String num = Console.ReadLine();
                if (int.TryParse(num, out choice)){
                    isContineuous = false;
                }
                
            } while (isContineuous);
        }

        private static void PrintMenu()
        {
            Console.WriteLine("\nWelcome to my system!");
            Console.WriteLine("---Menu---");
            Console.WriteLine("0. Exit");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Print");
            Console.WriteLine("3. Sort");
        }
    }
}
