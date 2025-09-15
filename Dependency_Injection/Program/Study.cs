using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Study
    {
        private readonly IStudyClub _studier;

        public Study(IStudyClub studier)
        {
            _studier = studier;
        }

        public void Print()
        {
            _studier.Study();
        }
    }
}
