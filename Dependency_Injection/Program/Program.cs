using System.Reflection;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             Dependency Injection (DI) là một kĩ thuật lập trình giúp
            giảm sự phụ thuộc giữa các lớp, giúp dễ chỉnh sửa, bảo trì code

            vd ta có một chương trình về các đối tượng trong câu lạc bộ học tập
            thì ta sẽ tạo một Interface caulacbohoctap có các method chung
            thì khi truyền vào ta sẽ khai báo interface đó và nhận đối tượng 
            được truyền vào từ bên ngoài thì sẽ giảm được sự phụ thuộc, ta có thể
            truyền anh làm biến hoặc chị mọt sách vào đều được, việc đó sẽ dễ chỉnh sửa
            code hơn là ta tạo trực tiếp một anh làm biến hoặc chị mọt sách ở trong lúc code
             */

            var boy = new Boy();
            var girl = new Girl();

            var studier1 = new Study(boy);
            var studier2 = new Study(girl);

            studier1.Print();
            studier2.Print();
        }
    }
}
