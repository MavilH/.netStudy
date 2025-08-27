namespace B1_Hello
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number: ");
            String n1 = Console.ReadLine();
            Console.WriteLine(n1.Reverse().ToArray());
            if(int.TryParse(n1, out int num1))
            {
                Program p = new();
                p.printBangCuuChuong(num1);
               
            }
            else
            {
                Console.WriteLine("This is not a number");
            }

           
        }
        public  int checkPrime(int n)
        {
            for(int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return 0;
            }
            return n >= 2 ? 1: 0;
        }
        public void printBangCuuChuong(int n)
        {
            for(int i = 0; i <= 10; i++)
            {
                Console.WriteLine($"{n} * {i} = {n * i}");
            }
        }
    }
}
