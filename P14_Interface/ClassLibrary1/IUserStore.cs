using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace ClassLibrary1
{
    internal interface IUserStore
    {
        //một interface chỉ nên bao gồm các chức năng liên quan tới nhau thôi
        User? GetUser(string name);
        bool UpdateUser(User user);
        
        bool DeleteUser(String username);
    }
}
