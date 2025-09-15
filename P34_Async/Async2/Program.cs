using System.Diagnostics;

namespace Async2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            

            var stopwatch = new Stopwatch();

            stopwatch.Start();
            var t1 =  Delay1();
            var t2 = Delay2();
            var t3 =  Delay3();
            /*
             trong trường hợp này thì không có cái await trong main nên khi gặp delay1() vẫn sẽ chạy vào bth
            xog trong đó gặp await nên sẽ dừng method ở điểm đó cho tới khi task hoàn thành và trả lại quyền cho
            thread chính là main và chạy tiếp nên ctrinh này chỉ tốn 1. mấy giây chứ k phải 6 giây nữa
             */

            //nếu chỉ tới vậy thôi thì ctrinh sẽ dừng trc cả khi Delay1 2 3 hoàn thành, nếu muốn chờ thì
            //await t1;
            //await t2;
            //await t3;
            //hoặc ta có thể viết như này
            //Task.WaitAll(t1, t2, t3);
            /*
            waitAll sẽ đợi tất cả hoàn thành
            waitAny sẽ chỉ đợi 1 cái hoàn thành rồi nó next luôn
             */
            var tr = Task.Run(RunMethod); //hàm run sẽ giúp một hàm không phải async có thể chạy cùng lúc với các hàm async khác
            //hoặc cũng có thể viết như này
            var t123 = Task.WhenAll(t1, t2, t3, tr);
            //task này sẽ kết thúc khi cả 4 cùng xog
            await t123;
            /*
             WhenAll sẽ đợi tất cả hoàn thành
             WhenAny sẽ chỉ đợi 1 cái hoàn thành rồi nó next luôn
             */

            //còn nếu muốn ctrinh kết thúc khi t1 t2 t3 cùng xog hoặc tr xog thì ta viết như sau
            var t_ = Task.WhenAll(t1, t2, t3);
            var tr_ = Task.Run(RunMethod);
            await Task.WhenAny(t123, tr_);

            

            stopwatch.Stop();
            Console.WriteLine($"time: {stopwatch.Elapsed}");
            //thì lúc này ba hàm đã chạy bất đồng bộ cùng nhau và tổng time là thời gian chạy của hàm delay lâu nhất
        }

        static async Task Delay1()
        {
            Console.WriteLine("Delay1...");
            await Task.Delay(1000);
            Console.WriteLine("Delay1...");
        }

        static async Task Delay2()
        {
            Console.WriteLine("Delay2...");
            await Task.Delay(2000);
            Console.WriteLine("Delay2...");
        }

        static async Task Delay3()
        {

            Console.WriteLine("Delay3...");
            await Task.Delay(3000);
            Console.WriteLine("Delay3...");
        }


        static void RunMethod()
        {
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }
        }
        
    }
}
