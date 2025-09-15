using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Girl : IStudyClub
    {
        public int StudyTime => 10;

        public void Study()
        {
            Console.WriteLine($"Study {StudyTime} per day after that she sleep");
        }
    }
}
