using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;
using MySql.Data.MySqlClient;

namespace DbFinal.DL
{
    internal class Lookup_CRUD
    {
        public static DataTable getExamType()
        {
            string query = "SELECT lookup_id, Description FROM lookup WHERE category = 'Exam Type'";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static string getExamName(int exam_id)
        {
            string examName = "";
            string query = $"Select Description from lookup where lookup_id={exam_id}";
            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    examName = reader.GetString(0);
                }
            }
            return examName;
        }
    }
}
