namespace ExceptionEducation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                try
                {
                    int n = int.Parse(Console.ReadLine());
                    int x = 10;
                    int c = (int)(x / n);
                    throw new Exception("ABC");
            }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Lỗi chia cho 0");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Vui lòng nhập một số");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    //throw ex;
                    //quăng lỗi ra ngoài, và lỗi không còn 
                    //phải là lỗi ở dòng ban đầu nữa mà là dòng quăng lỗi (mất stack trace)
                    //còn nếu muốn throw mà giữ nguyên stack trace thì chỉ cần viết throw thoi
                    throw; //như vậy nè
                }
                finally
                {
                    Console.WriteLine("Luôn luôn in ra dòng này dù có lỗi hay không");
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            /*
                Trong một số trường hợp nếu chúng ta không bắt lỗi
                exception thì có thể dotnet sẽ dừng chương trình luôn
                mà không chạy finally 
             */
        }
    }
}
