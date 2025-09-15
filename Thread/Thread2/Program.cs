namespace Thread2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //cách dừng thread thường dùng
            bool b = false;
            var t1 = new Thread(() =>
            {
                while (!b)
                {
                    Console.WriteLine("Hello 1");
                    Thread.Sleep(5000);
                    //vì là foreground thread nên trong lúc t1 ngủ 5 giây mà ctrinh dừng thì nó cũng sẽ
                    //k bị xoá ngay mà sau khi ngủ dậy sau 5 giây nó check b xog ms dừng
                    //làm vậy nêu sleep càng lâu thì ctrinh phản hồi càng chậm, ta sẽ khắc phục bên dưới t2
                }
            });
            var t2 = new Thread(() =>
            {
                int n = 5;
                while (!b)
                {
                    if(n == 5)
                    {
                        Console.WriteLine("Hello 2");
                    }

                    Thread.Sleep(1000);
                    n--;
                    if (n == 0) n = 5;
                    //cũng sẽ 5 giây ms in 1 lần những chỉ sleep 1 giây, vì thế ctrinh sẽ phản hồi nhanh hơn
                }
            });

            t1.Start();
            t2.Start();
            
            Console.ReadLine();
            b = true;
        }
    }
}
