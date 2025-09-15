namespace Caching
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
        /*
         Caching hiểu nôm na là ta sẽ đưa dữ liệu ta hay dùng vào một bộ nhớ tạm
        để giảm thiểu thời gian xuống DB lấy dữ liệu giúp cải thiện hiệu năng
        Ta sẽ lưu dữ liệu dưới dạng dictionary (key-value)
        bộ đệm sẽ không chia sẽ được giữa các máy chủ

        ta có thể đặt thời gian hết hạn cho cache
        - AbsoluteExpiration: đặt thời gian cố định để nó hết hạn vd 2h chiều hết hạn
        - AbsoluteExpiration relative to now: đặt một khoảng time span tính từ lúc tạo, vd hai tiếng nữa hết hạn
        - SlidingExpiration: sau bao lâu k dùng thì sẽ hết hạn ...

        Có các dạng cache
        In-memory cache: nó sẽ sử dụng chính máy tính chạy cái server để lưu cache => khi cần lấy dữ liệu ra
        thì chỉ cần tham chiếu đến đối tượng trong bộ nhớ cache, ta k cần parse nó hay j hết, cứ dùng bth thoi
        ta dùng nó khi ta chỉ có 1 server, hoặc khi có nhiều server nhưng các request cùng redirect hướng về 
        cùng 1 cái server phía sau

        Distributed cache: dữ liệu sẽ được lưu ở trên server ở xa, có thể trên sql server, redis server ...
        có thể chia sẽ cùng bộ nhớ cache cho nhiều web server, dữ liệu phải được parse sang kiểu dữ liệu nào đó
        để có thể truyền qua mạng vd như byte ..., khi lấy về thì ta phải parse lại dữ liệu cũ r ms dùng đc

        Hybrid cache: tận dụng tốc độ của In-memory cache và tính chia sẽ của distributed cache

        chúng ta nên cache ở bất cứ nơi nào có thể (Thầy Nam said)
        phải useOutputCaching sau khi userAuthorization vì muốn truy cập dữ liệu phải xác thực rõ ràng trước
        tránh trường hợp thực tế nếu người dùng chưa xác thực or đăng nhập nhma vẫn truy cập vô đc dữ liệu
        do người khác lấy và được lưu vào cache trc đó

        OuputCaching sẽ cache trực tiếp ngay trên phía server và giảm thiểu lượt truy cập các middleware phía sau
        ResponeCaching sẽ gửi về các header về cho trình duyệt hướng dẫn trình duyệt cache lại các dữ liệu trong respone
        sẽ giảm bớt lời gọi từ browzer lên web

         */
    }
}
