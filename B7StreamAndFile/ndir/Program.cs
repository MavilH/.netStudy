namespace ndir
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var path = "C:\\";
            //lấy ra các directories ở trong đường dẫn đã cung cấp
            var directories1 = Directory.GetDirectories(path);

            var dir = new DirectoryInfo(path);
            var directories2 = dir.GetDirectories();
            //nếu lấy như vậy thì sẽ lấy dược nhiều info hơn

            foreach(var d in directories2)
            {
                //ta có thể dùng toString để ép format cho ngày tháng năm
                //hoặc có thể viết kiểu :
                //Console.WriteLine($"{d.LastWriteTime.ToString("MM/dd/yyyy")} {d.LastWriteTime.ToString("HH:mm")}      <DIR>      {d.Name}");
                Console.WriteLine($"{d.LastWriteTime:MM/dd/yyyy} {d.LastWriteTime:HH:mm}       <DIR>       {d.Name}");

                //nếu lấy từ directories2 thì d sẽ lấy được các
                //thông tin thêm như tên, ngày tạo...
            }

            var files = dir.GetFiles();
            foreach(var f in files)
            {
                Console.WriteLine($"{f.LastWriteTime:MM/dd/yyyy} {f.LastWriteTime:HH:mm}       <DIR>       {f.Length:#,###}   {f.Name}");

            }
        }
    }
}
