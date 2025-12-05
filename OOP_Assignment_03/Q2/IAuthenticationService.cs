using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q2
{
    class IAuthenticationService
    {
        bool AuthenticateUser(string username, string pass);
        bool AuthorizeUser(string username, Role role);
    }
}
