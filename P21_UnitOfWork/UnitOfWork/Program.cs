namespace UnitOfWork
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
             Unit of Work (UoW) là một design pattern dùng trong 
            tầng truy cập dữ liệu (DAL – Data Access Layer).

                Nó gom nhóm nhiều thao tác dữ liệu lại thành một “đơn vị công việc”.

                Khi xong hết thì commit (lưu vào DB), nếu có lỗi thì rollback (hủy bỏ tất cả).
            VD như hành động mua hàng và quản lí kho, khi có đơn hàng đc tạo thì sản phẩm trong kho
            phải bị trừ đi. Nếu không sẽ back lại tạo đơn hàng thất bại.

            Mục đích
            Đảm bảo tính nhất quán của dữ liệu.

            Giảm số lần mở/đóng kết nối DB.

            Tách biệt logic nghiệp vụ và truy cập dữ liệu.

            Dễ quản lý transaction (giao dịch).
             */
        }
    }
}
