using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q2
{
    internal class BasicAuthService : IAuthenticationService
    {
        private readonly Dictionary<string, User> _userStore = new()
    {
        { "Shahd", new User { Username = "Shahd", Password = "123456", Role = Role.Admin } },
        { "Omar",  new User { Username = "Omar",  Password = "2607",  Role = Role.Student } }
    };

        public bool AuthenticateUser(string userName, string password)
        {
            if (_userStore.TryGetValue(userName, out var user))
            {
                return user.Password == password;
            }

            return false;
        }

        public bool AuthorizeUser(string userName, Role requiredRole)
        {
            return _userStore.TryGetValue(userName, out var user) &&
                   user.Role == requiredRole;
        }
    }

}
