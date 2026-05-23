using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using MySql.Data.MySqlClient;
using DbFinal.Reports.BL;

namespace DbFinal.DL
{
    internal class Teacher_Payment_CRUD
    {
       
        public static DataTable GetAllPendingPayments()  
        {
            string query = "SELECT * FROM teacher_payments where PaymentStatusID=16";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetTeacherPayments()
        {
            string query = @"SELECT * FROM view_teacher_payments";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetPaymentsForStatus(int userID)
        {
            string query = $@"
        SELECT
            tp.PaymentID,
            tp.TeacherID, 
            c.CourseName AS CourseName, 
            tp.PaymentAmount, 
            tp.PaymentDate,
            l.Description AS PaymentStatus
        FROM 
            teacher_payments tp
        JOIN 
            courses c ON c.CourseID=tp.CourseID
        JOIN 
            lookup l ON l.lookup_id = tp.PaymentStatusID
        WHERE 
            tp.TeacherID = {LoggedInUser.userID};
    ";
            return DatabaseHelper.Instance.GetDataTable(query);
        }


        public static void PaySalary(int paymentID)
        {
            string updateQuery = $"UPDATE teacher_payments SET PaymentStatusID = 18,PaymentDate='{DateTime.Now : yyyy-MM-dd}'" +
                         $"WHERE PaymentID = {paymentID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static DataTable GetExpenseData()
        {
            string query = @"Select * from view_expense_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static List<Salary> GetSalarySlipRows(int teacherId, int paymentId)
        {
            string query = $@"
        SELECT 
            u.FullName AS TeacherName,
            a.FullName AS PayedBy,
            p.PaymentAmount,
            p.PaymentDate,
            c.CourseName
        FROM teacher_payments p
        JOIN users u ON p.TeacherID = u.UserID
        JOIN users a ON a.UserID=1
        JOIN courses c ON p.CourseID = c.CourseID
        WHERE p.PaymentStatusID = 18
          AND p.TeacherID = {teacherId}
          AND p.PaymentID = {paymentId}";

            DataTable dt = DatabaseHelper.Instance.GetDataTable(query);

            List<Salary> list = new List<Salary>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Salary
                {
                    TeacherName = row["TeacherName"].ToString(),
                    PayedBy = row["PayedBy"].ToString(),
                    Amount = Convert.ToDecimal(row["PaymentAmount"]),
                    PaymentDate = Convert.ToDateTime(row["PaymentDate"]),
                    CourseName = row["CourseName"].ToString()
                });
            }

            return list;
        }

        public static DataTable GetPaidPayments(int teacher_id)
        {
            string query = $"SELECT * FROM teacher_payments where PaymentStatusID=18 And TeacherID={teacher_id}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

    }
}
