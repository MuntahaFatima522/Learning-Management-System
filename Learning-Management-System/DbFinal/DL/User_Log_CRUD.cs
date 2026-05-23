using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class User_Log_CRUD
    {
        public static DataTable GetAllUserLog()
        {
            string query = "Select * FROM view_user_log";
            return DatabaseHelper.Instance.GetDataTable(query);

        }
    }
}
