namespace StreamAndFile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //khi đọc ghi file thì các dữ liệu được
            //ghi vào sẽ ở dưới dạng byte
            /*
                Sau khi làm việc xog với file thì phải cần đóng lại
                Nó sẽ xóa dự liệu đệm đi
                Khái niệm con trỏ file: nó như một mục để đánh
                dấu tiến trình làm việc của người dùng, mỗi lần đọc
                ghi vào file thì con trỏ sẽ dịch chuyển tới chổ 
                vừa đọc hoặc ghi xog
                - Khi đọc hoặc ghi 1 file thì file đó sẽ được đưa
                vào bộ nhớ đệm giúp tương tác với file nhanh hơn
                - File có cung cấp một số static method để hổ trợ
                việc tương tác với file.
             */
            /*
                STREAM
                - Chức năng của stream: là một class trừu tượng 
                trong System.IO dùng để đọc/ghi dữ liệu
                tuần tự (sequential data) từ nhiều nguồn khác nhau
                - Các stream có thể nối được với nhau: vd BufferStream 
                dùng để lưu lại dữ liệu khi đọc để sau này có đọc nữa
                thì có thể nối với dữ liệu đã đươc lưu trong BufferStream
             */

        }
    }
}
