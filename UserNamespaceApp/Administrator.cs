using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNamespaceApp
{
    public class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass) : base(id, pass)
        {
            admin_name = name;
        }

        public override void UpdatePassword(string newPassword)
        {
            user_password = newPassword;
        }

        public void UpdateAdminName(string name)
        {
            admin_name = name;
        }
        public bool AdminNameEquals(string name)
        {
            return admin_name.Equals(name);
        }

    }

}