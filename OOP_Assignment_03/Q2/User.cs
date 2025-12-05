using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q2
{
    enum Role
    {
        Admin,
        Student
    }
    internal class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }

    }
}
