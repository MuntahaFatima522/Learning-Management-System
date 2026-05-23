using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal abstract class User
    {
        public int UserID { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public int Role_id { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }

        public User() { }
        public User(int userID, string fullName, string email,string phone, string address)
        {
            UserID = userID;
            FullName = fullName;
            Email = email;
            Phone = phone;
            Address = address;
        }

        public User(string fullName, string email, string passwordHash, int role, string phone, string address)
        {
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role_id = role;
            Phone = phone;
            Address = address;
        }

        public abstract void ShowMenu();
    }
}
