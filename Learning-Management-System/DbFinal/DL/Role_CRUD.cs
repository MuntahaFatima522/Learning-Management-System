using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class Role_CRUD
    {
        public static DataTable GetRoles()
        {
            string query = "SELECT role_id, role_name FROM roles WHERE role_id BETWEEN 2 AND 3";
            return DatabaseHelper.Instance.GetDataTable(query); 
        }

        public static DataTable GetRolesForTeachers()
        {
            string query = "SELECT role_id, role_name FROM roles WHERE role_id=1 OR role_id=3";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
    }
}
