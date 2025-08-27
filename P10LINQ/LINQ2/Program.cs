namespace LINQ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var students = GetStudents();
            var nstudents = students.Where(s => s.Yob > 1000).OrderByDescending(s => s.Yob);
            //OrderBy sẽ sắp xếp theo Ascending
            //còn nếu muốn Descending thì dùng OrderByDescending
            Print(nstudents);

            var nstudents_ = students.Select(s => s.Name);
            //sau khi chạy xog dòng này thì mảng nstudent_ sẽ là một mảng chứa tên của các thằng student
            foreach(var student in nstudents_)
            {
                Console.WriteLine(student);
            }

            nstudents_ = students.Where(s => s.Yob > 2010).OrderByDescending(s => s.Yob).Select(s => s.Name);
            foreach (var student in nstudents_)
            {
                Console.WriteLine(student);
            }

            var s = students.Select(s => s.Name).First();
            //lấy thằng đầu tiên nhưng nếu rỗng thì sẽ bị lỗi
            s = students.Select(s => s.Name).FirstOrDefault();
            //nếu rỗng thì k lỗi, nó không tìm thấy nó trả về 
            //giá trị mặc định của kiểu truyền vào
            //vd giá trị mặc định của int là 0, của bool là 0.0

            Console.WriteLine(s);


            var s1 = students.Select(s => s.Name).Skip(1).Take(2);
            //bỏ thằng đầu tiên xog lấy hai thằng tiếp theo
            foreach (var student in s1)
            {
                Console.WriteLine(student);
            }
        }

        static void Print(IEnumerable<Student> students)
        {
            foreach(var student in students)
            {
                Print(student);
            }
        }
        static void Print(Student student)
        {
            Console.WriteLine($"Name:{student.Name}, City:{student.City}, Yob:{student.Yob}");
        }
        static IEnumerable<Student> GetStudents()
        {
            return new Student[]
            {
                new Student()
                {
                    Name = "Test1",
                    City = "HCM",
                    Yob = 1999
                },
                new Student()
                {
                    Name = "Test2",
                    City = "HCM",
                    Yob = 2000
                },
                new Student()
                {
                    Name = "Test3",
                    City = "HCM",
                    Yob = 2012
                },
                new Student()
                {
                    Name = "Test4",
                    City = "HCM",
                    Yob = 2020
                },
            };
        }
    }
}

