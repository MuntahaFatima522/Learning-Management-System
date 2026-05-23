using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.UI;

namespace DbFinal.BL
{
    internal class Teacher : User
    {
        public Teacher(string fullName, string email, string passwordHash, int role, string phone, string address)
           : base(fullName, email, passwordHash, role, phone, address)
        {
        }

        public Teacher(int userID, string fullName, string email,string phone, string address)
          : base(userID,fullName, email, phone, address)
        {
        }

        public Teacher() { }
        public override void ShowMenu()
        {
            new TeacherMenu().Show();
        }
    }
}
