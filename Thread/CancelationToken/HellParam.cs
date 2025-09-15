using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CancelationToken_
{
    internal class HellParam
    {
        public required string Name { get; set; }
        public int Delay { get; set; } = 1000;
        public CancellationToken cancellationToken { get; set; }
    }
}
