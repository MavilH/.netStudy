using ClassLibrary1;
namespace Polymorphims
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //khi muốn overide lại method của lớp cha thì ta phải thêm virtual vào method trong class cha
            // và class con thì ta thêm overide
            //nếu không thì lời gọi hàm sẽ là lời gọi trực tiếp 



            //----
            //Animal là cha của Dog Bird Fish
            Animal animal = new Dog(); //khai cha new con thì khi xài hàm sẽ xài các hàm của cha
            //nếu mà có overide lại method nào ở lớp con thì sẽ chạy hàm đc override, sẽ k xài đc hàm của riêng con
            animal.Move();
            //animal.Hehe(); sẽ không xài đc
            var animal_ = new Dog(); // phải là khai con new con
            animal_.Hehe(); //như này ms đc


            var rand = new Random();
            Animal randAnima = GetAnimal (rand.Next() % 3); //đại 1 số chia 3 và lấy số dư
            //Animal randAnima = GetAnimal (rand.Next(0, 2)); cũng có thể làm như vậy
            randAnima.Move();
        }

        static Animal GetAnimal(int id)
        {
            switch (id)
            {
                case 0:
                    return new Dog();
                case 1:
                    return new Bird();
                default: return new Fish();
            }
        }
    }
}
