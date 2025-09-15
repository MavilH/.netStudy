using System.Threading;

namespace CancelationToken_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CancelationToken để đánh dấu xem một thread có được chạy tiếp hay không
            //dưới đây là demo dùng CancellationToken chứ không dùng biến bool để ngừng thread

            CancellationTokenSource cts = new CancellationTokenSource();
            var t3 = new Thread(new ParameterizedThreadStart(Print1));
            var t4 = new Thread(new ParameterizedThreadStart(Print1));
            t3.Start(new HellParam() { Name = "t3" , cancellationToken = cts.Token}); //chạy liên tục trong main thread, mỗi lần chạy sẽ truyền vào một object
                                                                                      //có name là t3 và một cancellationToken = cts.Token sẽ mang
                                                                                      //thông tin dừng hay không chứa trong biến IsCancellationRequested 
            t4.Start(new HellParam() { Name = "t4", Delay = 2000 , cancellationToken = cts.Token });

            //viết như vậy ctrinh sẽ dừng sau khi ta bấm enter
            //Console.ReadLine();
            //cts.Cancel();

            cts.CancelAfter(10000); //viết như vậy ctrinh sẽ dừng sau 10 giây
        }

        public static void Print1(object? t) 
        {

            
            var hp = t as HellParam;
            if (hp != null)
            {
                while (!hp.cancellationToken.IsCancellationRequested) //là khi cts có tính hiệu cancel thì nó isCancellationRequested sẽ trả về true
                {
                    Console.WriteLine($"Hello {hp.Name}");


                    Thread.Sleep(hp.Delay);
                }
            }
        }
    }


}
