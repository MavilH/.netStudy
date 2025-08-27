namespace InterfaceTutorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Interface để hiện thực hoá một contract, 1 giao kèo, 1 bản các đầu mục cần làm
            //tên của 1 interface nên bắt đầu bằng chữ "I"
            //Interface có thể implement lẫn nhau
            var reader = new DatabaseReadable();
            Run(reader);
            
            
        }

        static void Run(IReadable reader)
        {
            reader.Print();
            int n = reader.ReadInt();

            string s = reader.ReadString();

            Console.WriteLine(n);
            Console.WriteLine(s);
        }
    }
}
