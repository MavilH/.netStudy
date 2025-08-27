using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticKeyWord_
{
    internal class RequireAndNull
    {
        public int n { get; set; } //giá trị mặc nhiên của int là 0 nên nếu ta không gán gì thì n = 0
        public  String name { get; set; } // giá trị mặc nhiên của String là null nhưng ở đây ta không  
                                         // thêm ? vào sau string nghĩa là không nhận null
                                         //nên nếu ở đây ta gọi biến name khi chưa init dữ liệu thì sẽ báo lỗi
                                         //có hai cách khắc phụ là thêm ? (nullable) vào sau String
                                         //String? name (lúc khai báo)
                                         //hoặc thêm rquired để khi người dùng tạo đối tượng bắt buộc phải nhập giá
                                         //trị cho name 
    }
}
