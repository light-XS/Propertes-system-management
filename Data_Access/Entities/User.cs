using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Entities
{
    public class User : Base
    {

        public string UserName { get; private set; }
        public string Password { get; private set; }
        public Role role { get; private set; }
        internal static int counter = 0;

        public User( string userName, string password, Role role)
        {
            Id = counter++;
            UserName = userName;
            Password = password;
            this.role = role;
        }
        public User(int id,string userName, string password, Role role)
        {
            Id = id;
            UserName = userName;
            Password = password;
            this.role = role;
        }
    }
}
