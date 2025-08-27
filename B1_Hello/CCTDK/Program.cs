namespace CCTDK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //cấu trúng điều khiển
            int x = 1;
            //cấu trúc rẽ nhánh
            if(x == 0)
            {
                Console.WriteLine("x == 0");
            }
            else
            {
                Console.WriteLine("x != 0");
            }

            switch (x)
            {
                case 0:
                    Console.WriteLine("x == 0");
                    break;
                default:
                    Console.WriteLine("x != 0");
                    break;
            }

            //vòng lặp
            //1.for
            for(int i = 0; i < args.Length; i++)
            {
                Console.WriteLine(args[i]);
            }

            //2.do while
            do
            {
                //thực hiện lệnh
            } while (x == 0);

            //3. while
            while(x == 0)
            {
                //thực hiện lệnh
            }
            //4. for each
            int[] arr = new int[4];
            List<string> li = new List<string>();
            foreach(var i in args)
            {
                //thực hiện lệnh, i sẽ đại điện cho từng biến
                //trong arr qua mỗi vòng lặp
                //và nó chạy cho tới hết mảng chứ không dừng
                //lại giữa chừng
                li.Add(i.ToUpper());
                
            }
            foreach(var item in li)
            {
                Console.Write(item + " ");
            }

            int age = 10;
            string name = "Duy";
            float point = 9.52143F;
            String result = String.Format("\nName: {0}; Age: {1}; Point: {2:F2}", name, age, point);
            Console.WriteLine(result);
            
            
        }
    }
}
