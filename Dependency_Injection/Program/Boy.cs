using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Boy : IStudyClub
    {
        public int StudyTime => 1;

        public void Study()
        {
            Console.WriteLine($"Study {StudyTime} per day after that he sucubu");
        }
    }
}
