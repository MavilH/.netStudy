namespace Method
{
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    int x = 10;
        //    int y = 20;
        //    DemoParameterPassByValue(x, y);
        //    Console.WriteLine($"x và y sau khi qua hàm pass by value x = {x} y = {y}");
        //    DemoParameterPassByReferences(ref x, ref y);
        //    Console.WriteLine($"x và y sau khi qua hàm pass by references x = {x} y = {y}");

        //    var mc = new MyClass() {m = 100};
        //    test(mc);
        //    Console.WriteLine(mc.m);
        //}

        //public private protected internal
        /*
         - public:
            + Xử dụng ở đâu cũng được,
            trong cùng essembly hoặc khác assembly đều được
         - private:
            + Chỉ được dùng trong class chứa nó
         - protected:
            + Dùng được ở trong class chính và các class kế thừa
         - internal:
            + Chỉ dùng được ở trong cùng một essambly(project)
         - protected internal:
            + Dùng được ở trong cùng cùng một essambly và class kế thừa ở essambly khác
         - private protected:
            + Dùng được ở cùng trong một class hoặc các class kế thừa 
             nhưng phải cùng essamlby
         */

        /*
         -Nếu tạo mà không khai báo access modifier thì sao
            + Local variable(biến trong method) : sẽ k có modifier và chỉ tồn tại trong method
            + Field, method trong class: mặc định là private
            + class, struct trong namespace mặc định là internal
            + Class trong class thì mặc định là private
         */

        //Tên method phải bắt đầu bằng chữ in hoa, k đc gạch dưới (UpperCammelCase)
        //Method là 1 động từ
        //Có một số quy ước ở một sô nơi thì hàm private sẽ đặt tên theo kiễu CammelCase hoặc có _ trước tên method
        public static void DemoParameterPassByValue(int x, int y)
        {
            //Truyền trong C# mặc định là pass by value
            //nên khi trong hàm nhận biến của bên ngoài và làm gì đó thì biến 
            //đó ở bên ngoài sẽ k có gì thay đổi trừ khi gán ngược trở lại cho biến ở ngoài
            x++;
            y++;
        }

        //nếu muốn truyền theo kiểu pass by references thì thêm ref trước biến trong hàm truyền và trong hàm nhận
        public static void DemoParameterPassByReferences(ref int x, ref int y)
        {
            x++;
            y++;
        }

        private static void test(MyClass mc)
        {
            mc = new MyClass() { m = 2000 };
            mc.m = 10000;
        }
    }
}
