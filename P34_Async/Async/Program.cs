using System.Diagnostics;

namespace Async
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //đồng bộ: lần lượt 
            //bất đồng bộ: xong xong
            /*
             Async (asynchronous – bất đồng bộ) trong .NET là cơ chế giúp chương 
            trình không bị chặn (non-blocking) khi thực hiện các tác vụ tốn thời gian như:

            Truy vấn cơ sở dữ liệu

            Gọi API

            Đọc/ghi file

            Xử lý mạng

            Thay vì “đứng yên chờ” kết quả, chương trình có thể làm việc khác, 
            và khi có kết quả thì nó quay lại xử lý.

            👉 Giúp ứng dụng mượt hơn, phản hồi nhanh hơn, đặc biệt trong ASP.NET, WinForms, WPF.

            async dùng để đánh dấu một method bất đồng bộ.

            await dùng để tạm dừng method async cho đến khi tác vụ (Task) hoàn thành, 
            nhưng không khóa thread.


            một hàm bất đồng bộ sẽ trả về task chứa tất cả thông tin về những gì xảy ra trong hàm bất đồng bộ đó
            task có thể hoạt động lưu trử độc lập

            hàm async khôn bao giờ trả về void và chỉ ngoại lệ khi viết event handler trong window form
            mặc định trả về task

            Khi chương trình gặp một hàm async thì nó vẫn đi vào bth mà không tạo ra thread hay gì khác
            cho tới khi nó gặp lệnh await trong hàm đó mà nó sẽ tạo thread hay lấy tính hiệu IO tuỳ vào nhiều
            trường hợp hoặc nó sẽ k làm gì hết như hàm delay (chuyển thread đó sang trạng thái ngủ trong .. giây)

            khi gặp await       
            chương trình sẽ tạm dừng method async đó và trả quyền lại cho thread chính và sẽ chạy lại khi task xog
            chứ nó k dừng ctrinh ở đó
             */

            var stopwatch = new Stopwatch();

            stopwatch.Start();
            await Delay1();
            await Delay2();
            await Delay3();
            /*
             như cách giải thích trên thì khi gặp await Delay1() thì nó sẽ tạm dừng ctrinh và trả quyền cho thread 
            chính nhưng ở đây là hàm main nên k còn thread nào khác nên nó sẽ dừng ctrinh chờ cho tới khi delay 1 xog
            tương tự vs Delay 2 và Delay 3
            nên tổng cộng vẫn sẽ là 6 giâyA
             */
            stopwatch.Stop();
            Console.WriteLine($"time: {stopwatch.Elapsed}");
        }

        static async Task Delay1()
        {
            Console.WriteLine("Delay1...");
            await Task.Delay(1000);
            //await chỉ được tồn tại trong 1 hàm async, nếu k có await thì hàm sẽ chạy đồng bộ
            //một hàm async có await bên trong thì nó sẽ tạo 1 object nội bộ
            //ta gọi nó là máy trạng thái, chứa trạng thái của lời gọi await đó, có thể là lời gọi IO
            //hoặc trong trg hợp này là gọi thread sleep
        }

        static async Task Delay2()
        {
            Console.WriteLine("Delay2...");
            await Task.Delay(2000);

            //ta không return cái j nhưng nó không báo lỗi vì tash chứa toàn bộ trạng thái của hàm async 
            //nên nó không lỗi vì đây là hàm async và ta trả ra task
        }

        static async Task Delay3()
        {

            Console.WriteLine("Delay3...");
            await Task.Delay(3000);
        }
    }
}
