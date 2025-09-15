using Microsoft.Extensions.Configuration;
using System.Xml.Serialization;

namespace Configuration_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Configuration là cấu hình/setting cho app
             Cho phép chúng ta đọc dữ liệu từ nhiều nguồn khác nhau, các file câu hình vd như appsetting.json...
            tránh hard code các dữ liệu quan trọng ở trong code
             */

            //Cách cấu hình
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("ConfigFiles/mysettings", optional: false)
                .AddJsonFile("ConfigFiles/mysettings1", optional: true)
                .Build();

            //cho phép chúng ta cấu hình trước khi build
            //optional, false có nghĩa là bắt buộc có, khi nó không tìm thấy sẽ báo lỗi
            //          true có nghĩ là không bắt buộc, có thì cũng đc, k có thì thôi
            //Khi mysettings1 đc tìm thấy thì nó sẽ ưu tiên ghi đè lên những cấu trình trùng của mysetting (override)


        }
    }
}
