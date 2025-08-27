namespace ncopy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var source = @"D:\FunnyCode\test\p.txt";
            var dest = @"D:\FunnyCode\test\p_copy.txt";

            var buffer = new byte[100];
            //tạo vùng nhớ buffer để đọc file
            //tạo đối tượng đại diện để đọc/ghi file
            using var instream = File.OpenRead(source);
            using var outstream = File.OpenWrite(dest);
            //xử dụng using để nếu chúng ta quên đóng file thì nó sẽ tự đóng
            
            int n = instream.Read(buffer, 0, buffer.Length);
            //buffer là mảng byte chứa giá trị đọc được, 0 là vị
            //trí bắt đầu trong buffer để lưu dữ liệu, lenght là số
            //lượng, kích thước tối đa cần đọc
            while(n > 0)
            {
                Console.WriteLine(n.ToString());
                outstream.Write(buffer, 0, n);
               //buffer là mảng để lấy dữ liệu để ghi vào file
               //0 là vị trí bắt đầu lấy dữ liệu
               //n chính là số lượng cần ghi, chính là số byte đã lấy từ 
               //file gốc, nếu đọc được thì n != 0
                n = instream.Read(buffer, 0, buffer.Length);
            }
            instream.Close();
            outstream.Close();
            //phải đóng lại thì dữ liệu mới được ghi từ 
            //bộ nhớ đệm vào file còn nếu làm biến thì xài using lúc tạo đối 
            //tượng đọc ghi file thì k cần dùng lệnh đóng nữa
        }
    }
}
