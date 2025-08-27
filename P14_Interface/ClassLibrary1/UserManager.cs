using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class UserManager : IUserStore
    {
        public bool DeleteUser(string username)
        {
            throw new NotImplementedException();
        }

        public User? GetUser(string name)
        {
            throw new NotImplementedException();
        }

        public bool UpdateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}
