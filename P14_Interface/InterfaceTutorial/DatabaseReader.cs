using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceTutorial
{
    internal class DatabaseReadable : IReadable
    {
        public string name => "DatabaseReadable";

        public int ReadInt()
        {
            return 100;
        }

        public string? ReadString()
        {
            return "abcde";
        }
    }
}
