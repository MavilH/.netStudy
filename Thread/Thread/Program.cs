namespace Thread_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var t1 = new Thread(() => {
                Console.WriteLine("Hello 1!");
            });
            //t chỉ là một object chứa thông tin về một thread sẽ chạy chứ chưa có thread nào chạy
            var t2 = new Thread(() => {
                Console.WriteLine("Hello 2!");
            });

            t1.Start(); //như vậy ms chạy
            t2.Start();

            var t3 = new Thread(() => {
                while (true)
                {
                    Console.WriteLine("Hello 3!");
                    Thread.Sleep(1000); //tạm dừng thread 1 giây
                }
            });

            var t4 = new Thread(() => {
                while (true)
                {
                    Console.WriteLine("Hello 4!");
                    Thread.Sleep(3000);
                }
            });
            //ta đặt trong hai thread mỗi cái 1 vòng while lặp vô tận thì ta thấy nó in ra gần như
            //đồng thời hello 3 và hello4 

            t3.IsBackground = true; //nếu k set như này sẽ mặc định là foreground thread
            t4.IsBackground = true;
            t3.Start();
            t4.Start();
            Console.ReadLine(); // nếu tới đây ta k nhập gì thì main thread vẫn tồn lại, ta nhập đại 1 kí tự thì nó 
            //sẽ xog main thread và dẹp hết background thread
            


            //Khi chương trình đang chạy vào main sẽ chạy 1 thread chính, trên trường hợp trên chương trình 
            //của ta sẽ chạy hoài và không kết thúc vì trong thread chính còn có 2 thread đang chạy mà không thể dừng 
            //lại được, để kết thúc ta cần set isBackground = true nhưng nó hơi thô;

            //Background thread và Foreground thread
            /*
                Background thread dù có tồn tại 1 hay nhiều thì ctrinh vẫn có thể kết thúc
                Foreground thread chỉ cần tồn tại 1 cái thì ctrinh k thể kết thúc
             */
        }

        public void Print()
        {
            Console.WriteLine("Hello!");
        }
    }
}
