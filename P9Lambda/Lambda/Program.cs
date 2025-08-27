namespace Lambda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             lambda : =>
             Expression lambda: (input-parameter) => expression code chỉ một dòng không cần dùng return
             Statement lambda: (input-parameter) => {<sequence-of-statement>} bên trong lamda là một khối lệnh, có thể dùng return trả kq
             */
            /*
             Khái niệm delegate
            Delegate là kiểu dữ liệu tham chiếu (reference type) trong C#.

            Nó đại diện cho một phương thức hoặc nhiều phương thức có cùng “chữ ký” (signature).

            Bạn có thể coi delegate giống như con trỏ hàm (function pointer) trong C/C++, nhưng an toàn kiểu (type-safe).

            👉 Nói đơn giản: Delegate là "biến chứa hàm".
            - Khi truyền một hàm cho một hàm khác, thì phải xử dụng delegate
             */
            //expression lambda
            //khai báo như một biến trong hàm, lúc xài thì chỉ cần gọi thoi
            //----Func
            var sumV1 = (int a, int b) => a + b;
            Func<int, int, int > sumV2 = (a, b) => a + b;
            /*
             Func ở đây là một delegate được C# định nghĩa sẳn
            Func<int, int, int > sumV = (int a, int b) => a + b;
            Có thể được hiểu như là
                        static delegate int Func(int a, int b);
                        xog nó sẽ lấy đoạn phía sau mình làm đoạn code bên trong của nó
            tương tự với các delegate mà C# định nghĩa sẳn khác
             */
            //sumV là một delegate (biến chứa hàm)
            //Func<int, int, int> là định nghĩa tham số truyền vào và tham số trả về
            //Cái kiểu dữ liệu cuối cùng đại diện cho kiểu trả về
            Console.WriteLine(sumV2(3, 5));
            Console.WriteLine(sumF(3, 6));

            //----Action
            //là một khối lệnh không có dữ liệu trả về
            var lower_ = (string s) => Console.WriteLine(s);
            Action<string> lower = (s) => Console.WriteLine(s.ToLower());
            //ta không cần khai báo kiểu cho s vì khi khai báo
            //Action<string> thì nó đã biết tí biến nó nhận vào sẽ là string
            lower("HAHAHA");


            int a_ = 1000;
            int b_ = 2000;
            Call((int a, int b) => a - b, a_, b_);
            Call(sumF, a_, b_);
            //hàm truyền vào phải tương ứng với số lượng tham số được khai báo ở hàm nhận

            int[] arr = new int[10] { 11, 2000, 31, 4000, 50, 60, 70, 80, 90, 100 };
            Print((int a) => CheckPrime(a), arr);

            //biến sum là một biến chứa hàm tính tổng các chữ số trong array
            Func<int[], int> sum = arr =>
            {
                int sum = 0;
                foreach (var a in arr)
                {
                    sum += a;
                }
                return sum;
            };
            
            /*
              Func: có thể định nghĩa kiểu truyền vào và kiểu trả về
              Action: nhận vào chứ không trả về
              Predicate: nhận vào các tham số và kiểu trả về mặc định là bool
            
              */
        }

        private static int sumF(int a, int b) => b + a; 

        private static void Call(Func<int, int, int> f, int a, int b)
        {
            Console.WriteLine(f(a, b));
        }

        private static void Print(Predicate<int> f, int[] a)
        {
            foreach(int i in a)
            {
                if (f(i))
                {
                    Console.WriteLine(i); ;
                }
            }
        }

        private static bool CheckPrime(int a)
        {
            for(int i = 2; i < Math.Sqrt(a); i++)
            {
                if (a % i == 0) return false;
            }
            return a >= 2;
        }
    }
}
