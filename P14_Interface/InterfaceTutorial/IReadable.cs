using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTutorial
{
    internal interface IReadable
    {
        //string name; trong interface không được khai báo field
        //phải khai báo property
        /*
         - Field là một biến chứa dữ liệu được khai báo trực tiếp trong class/struct
        không có logic đi kèm (chỉ dùng để lưu/lấy giá trị)
         - property là một màng bọc ngoài field cho phép truy cập và dữ liệu thông qua các hàm get/set
            đảm báo encapsulation
         */
        string name { get; }
        int ReadInt();
        string? ReadString();


        //khi khai báo một hàm static trong Iterface thì bắt buộc phải khai báo cả phần thân
        public static void Print(IReadable readable)
        {
            Console.WriteLine(readable.name);
        }

    }
}
