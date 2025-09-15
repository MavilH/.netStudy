namespace Thread3
{
    internal class Program
    {
        static bool b = false;
        static void Main(string[] args)
        {
            
            //viết như thread 2 vẫn được nhưng lỡ ta có nhiều thread giống nhau mà mỗi cái mấy trăm dòng thì sao
            var t1 = new Thread(new ThreadStart(Print));
            var t2 = new Thread(new ThreadStart(Print));
            //như này ta sẽ tạo được 1 thread chạy hàm Print
            t1.Start();
            t2.Start();

            //còn nếu muốn tạo thread chạy hàm có truyền tham số thì sao
            var t3 = new Thread(new ParameterizedThreadStart(Print1));
            var t4 = new Thread(new ParameterizedThreadStart(Print1));
            /*
            t3.Start("t3");//truyền tham số lúc chạy, mỗi thread chỉ nhận được 1 tham số đc truyền từ start, nên nếu
                            //muốn truyền nhiều tham số thì ta phải tạo object
            t4.Start("t4");
            //nếu mỗi các thread chạy cùng 1 hàm nhưng sleep khác time nhau thì ta tạo 1 object chứa thông tin của mỗi
            //thằng và thêm 1 biến chứa số giây muốn delay rồi quăng biến đó vô sleep trong hàm nhận là đc
            */

            t3.Start(new HellParam() { Name = "t3" });
            t4.Start(new HellParam() { Name = "t4", Delay = 2000 });
            Console.ReadLine();
            b = true;




        }

        public static void Print1(object? t) //nullable để khi k truyền thì vẫn k có lỗi
        {

            //phải ép kiểu thì ở dưới ms xài đc
            //var hp = (HellParam)t;  nếu ép kiểu này thì nếu k phải nó quăng lỗi ngay
            var hp = t as HellParam; //nên ép như vậy nè nếu k phải thì nó ra null
            while (!b) // để tránh null pointer exception
            {
                Console.WriteLine($"Hello {hp?.Name}"); //nếu hp là null thì nó trả null,
                                                        //còn không thì nó trả ra name
                Console.WriteLine($"Hello {hp?.Name ?? "Name"}"); //nếu khác null thì trả name còn nếu là null thì trả ra chữ Name
                Thread.Sleep(hp?.Delay ?? 1000); //?? nghĩa là hỏi coi nó = null không, nếu hp là null thì trả ra 1000
            }
        }
        public static void Print()
        {
            while (true)
            {
                Console.WriteLine($"Hello");
                Thread.Sleep(3000);
            }
        }
    }
}
