using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Animal
    {
        public virtual void Move()
        //phải thêm virtual thì ms overide ở lớp con được
        //nếu không có virtual ở đây thì nếu ở class con ta viết hàm Move thì hai hàm Move này sẽ không
        //liên quan tới nhau và hàm Move ở class con sẽ là hàm của riêng con, khai cha new con sẽ k xài đc hàm move đó
        //để tránh warning thì ta phải thêm từ khoá new lúc tạo method Move ở lớp con
        //
        /*
            Ta có class ông nội, cha, cháu
            - Ông nội có hàm virtual BanTraSua() được kế thừa
            - Cha thừa kế ông nội sẽ dùng override để kế thừa hàm BanTraSua() và không muốn con kế thừa thì sẽ phải thêm
                từ khoá sealed
            - Con thừa kế từ cha không thể kế thừa hàm BanTraSua() của ông nội vì cha nó chặn rồi
            - Nhưng nếu Con thừa kế từ ông nội thì sẽ xài đc hàm BanTraSua()
         */
        {
            Console.WriteLine("Move");
        }
    }
}
