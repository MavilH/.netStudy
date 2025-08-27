using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTutorial
{
    internal class ConsoleReadable : IReadable
        //implement cũng giống extends là dấu :
    {
        public string name => "ConsoleReadable";
        //đặt giá trị mặc định cho name đc ghi trong hợp đồng

        public int ReadInt()
        {
            return int.Parse(Console.ReadLine());
        }

        public string? ReadString()
        {
            return Console.ReadLine();
            //Console.ReadLine() có thể trả về giá trị null khi người dùng k nhập j
        }
    }
}
