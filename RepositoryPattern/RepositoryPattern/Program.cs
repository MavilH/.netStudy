namespace RepositoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             Repository Pattern tạo cho ta lớp trung gian giữa lớp Do main và lớp cơ sở dữ liệu
            1 cái client sẽ dùng repository như một kho dữ liệu riêng của nó
             Repository Pattern (Mẫu thiết kế Repository) 
            là một lớp trung gian giữa tầng Business Logic và tầng Data Access.
            Nó đóng gói toàn bộ logic truy xuất dữ liệu (CRUD – Create, Read, Update, Delete) để các tầng khác không 
            cần biết dữ liệu đến từ đâu (SQL Server, MySQL, MongoDB, Web API, file...).
            Repository giống như một "kho chứa" dữ liệu ảo

            Lợi ích
            Tách biệt logic truy xuất dữ liệu khỏi business logic → code dễ bảo trì.

            Dễ thay đổi nguồn dữ liệu (ví dụ từ SQL Server sang MongoDB) mà không ảnh 
            hưởng đến code ở tầng trên.

            Hỗ trợ Unit Test dễ dàng hơn (mock Repository thay vì kết nối DB thật).

            Giảm trùng lặp code (CRUD được gom trong Repository).
             */
        }
    }
}
