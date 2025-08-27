namespace SearchInArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rand = new Random();
            var arr = new int[10];
            for(int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next() % 1000;
                //lấy phần dư cho tới khi chia hết cho 1000
                // nghĩa là lấy từ 0 tới 999
            }
            Console.Write("Arr:");
            foreach(int i in arr)
            {
                Console.Write($"{i}\t");
            }

            Console.WriteLine("\nEnter number u want to find(enter out to out this program)): ");
            string n = Console.ReadLine();
            while(n.CompareTo("out") != 0)
            {
                if (int.TryParse(n, out int num)){
                    if (arr.Contains(num)){
                        Console.WriteLine($"arr have {num} at index {Array.IndexOf(arr, num)}");
                        //hàm IndexOf là của class Array
                        //nhận vào 2 tham số (<mảng cần tìm>, <vị trí cần tìm>)
                    }
                    else
                    {
                        Console.WriteLine($"arr don't have {num}");
                    }
                }
                else
                {
                    Console.WriteLine("pls input a number");
                }
                Console.WriteLine("Enter number u want to find(enter out to out this program)): ");
                n = Console.ReadLine();
            }

        }
    }
}
