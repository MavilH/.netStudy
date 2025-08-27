namespace StaticKeyWord_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Từ khoá static có thể dùng để khai báo nhiều loại dữ liệu trong C#
             vd khi class A có biến static int x;
            thì khi tạo đối tượng từ class A thì tất cả các đối tượng xài chung 1 biến X duy nhất
             */

            //var c1 = new C() { x = 1 }; vì x là static nên k tạo đc khi tạo đối tượng

            var c1 = new C();
            var c2 = new C();
            //hai biến này sẽ xử dụng cùng một x của C
            Console.WriteLine(C.x);
            //ta sẽ không thể lấy x thông qua c1 và c2 (c1.x và c2.x là không thể) ta phải truy cập X
            //thông qua class C.x


            //ngoài ra người ta có thể quản lí các biến static thông qua 1 class đặt biệt
            //gọi là singleturn parten (ta sẽ private biến static đó)
            //
            for (int i = 0; i <= 5; i++)
            {
                AccessCounter.GetInstance().Inc();
                // mỗi lần lặp sẽ truy cập vào cùng một đối tượng accessCounter có một biến x, và tăng biến x
                //đó lên chứ không tạo nhiều đối tượng
                //đây là kĩ thuật Single Turn (không truy cập vào trực tiếp một biến x static)
            }
        }


    }
}
