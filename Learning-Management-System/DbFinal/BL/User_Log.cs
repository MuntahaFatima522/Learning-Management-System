using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class User_Log
    {
        public int LogID { get; private set; }
        public string ActionType { get; private set; }
        public string ActionDescription { get; private set; }
        public DateTime ActionDate { get; private set; }
        public int UserId { get; private set; }
    }
}
