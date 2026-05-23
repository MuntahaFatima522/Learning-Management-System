using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.UI;

namespace DbFinal.BL
{
    internal class Admin : User
    {
        public Admin(string fullName, string email, string passwordHash, int role, string phone, string address)
           : base(fullName, email, passwordHash, role, phone, address)
        {
        }

        public Admin(int userID, string fullName, string email, string phone, string address)
          : base(userID, fullName, email, phone, address)
        {
        }
        public Admin() { }
        public override void ShowMenu()
        {
            new AdminMenu().Show();
        }
    }
}
