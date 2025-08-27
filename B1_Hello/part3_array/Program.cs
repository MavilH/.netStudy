namespace Part3Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            F1();
        }

        static void Array()
        {
            int[] mang = { 1, 2, 3 };
            int[] mang1 = new int[4] { 2, 4, 6, 8 };
            //hai cách tạo mảng
            //C1 tạo xog gán giá trị luôn, kích thước của mảng 
            //sẽ được tính dựa trên số giá trị gán vào
            //C2 tạo dùng kèm từ khóa new phải cho biết kích thước bao nhiêu
            // và phải gán đúng số lượng giá trị dựa trên kích thước đã khai báo
            int[,] mang2chieu =
            {
                {1,2},
                {3,4}
            };
            int[,,] mang3chieu =
            {
                {
                    {1,2},
                    {3,4}
                },
                {
                    {1, 2},
                    {3, 4}
                }
            };
            Console.WriteLine(mang2chieu[1, 1]);
            
        }
        static void F1()
        {
            int[][] mm = new int[4][];
            //tạo mảng đa chiều, mảng trong mảng, mm sẽ lưu 4 array
            //và mỗi array có thể có kích thước khác nhau
            mm[0] = new int[4];
            //chúng ta phải tạo kích thước cho từng mảng con trước khi gán giá trị
            mm[0][0] = 1;
        }
    }
}
