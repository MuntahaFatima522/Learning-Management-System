using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class LoggedInUser
    {
        public static int userID { get; private set; }
        public static string userName { get; private set; }

        public static string email { get; private set; }

        public static void SetUserID(int id)
        {
            userID = id;
        }
        public static void SetUserName(string Name)
        {
            userName = Name;
        }

        public static void SetEmail(string Email)
        {
            email = Email;
        }
    }
}
