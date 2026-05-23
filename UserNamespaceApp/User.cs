using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNamespaceApp
{
    public abstract class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string pass)
        {
            user_id = id;
            user_password = pass;
        }

        public bool VerifyLogin(string id, string pass)
        {
            return (user_id.Equals(id) || (this is Administrator a && a.AdminNameEquals(id)))
                   && user_password.Equals(pass);
        }


        public abstract void UpdatePassword(string newPassword);
    }
}
