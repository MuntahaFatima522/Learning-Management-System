using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.Reports.BL;
using static DbFinal.Reports.BL.FeeChallan;

namespace DbFinal.DL
{
    internal class Payment_CRUD
    {
        
        public static DataTable GetAllUnapprovedPayments()
        {
            string query = "SELECT * FROM view_unaccepted_payments";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static void ApprovePayment(int paymentID)
        {
            string updateQuery = $"UPDATE payments SET PaymentStatusID = 17 WHERE PaymentID = {paymentID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static void PayFee(int paymentID)
        {
            string updateQuery = $"UPDATE payments SET PaymentStatusID = 18,PaymentDate='{DateTime.Now: yyyy-MM-dd}' " +
                         $"WHERE PaymentID = {paymentID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static DataTable GetPaymentsByCourseID(int courseID)
        {
            string query = $@"SELECT 
                    p.PaymentID AS PaymentID,
                    u.FullName AS StudentName,
                    c.CourseName AS CourseName,
                    p.Amount AS Amount,
                    p.PaymentDate AS PaymentDate,
                    l.Description AS Status
                 FROM payments p
                 JOIN Users u ON u.UserID = p.StudentID
                 JOIN courses c ON c.CourseID = p.CourseID
                 JOIN lookup l ON l.lookup_id = p.PaymentStatusID
                 WHERE c.CourseID = {courseID} AND PaymentStatusID=17";
            return DatabaseHelper.Instance.GetDataTable(query);

        }

        public static decimal GetTotalFeeOfCourse(int courseID)
        {
            string query = $"SELECT COALESCE(SUM(Amount), 0) FROM payments WHERE CourseID = {courseID} and PaymentStatusID=17";
            object result = DatabaseHelper.Instance.GetScalarValue(query);
            return Convert.ToDecimal(result);
        }
        public static decimal GetTotalCollectedFee()
        {
            string query = $"SELECT COALESCE(SUM(Amount), 0) FROM payments WHERE PaymentStatusID=17";
            object result = DatabaseHelper.Instance.GetScalarValue(query);
            return Convert.ToDecimal(result);
        }
        public static DataTable GetPendingPayment(int studentID)
        {
                    string query = $@"
                        SELECT 
                            p.PaymentID,
                            p.StudentID,
                            p.CourseID,
                            p.Amount AS PaymentAmount,
                            p.PaymentDate,
                            l.Description AS PaymentStatusID
                        FROM 
                            payments p
                        INNER JOIN 
                            lookup l ON p.PaymentStatusID = l.lookup_id
                        WHERE 
                            p.StudentID = {studentID} 
                            AND p.PaymentStatusID = 16";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable getAllFee(int studentID)
        {
            string query = $"call stp_GetPaymentsByStudentID({studentID})";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable FeeForReport()
        {
            string query = @"Select * from view_payment_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DateTime GetDueDateForPayment(int payment_id)
        {
            string query = $"SELECT DueDate FROM payments WHERE PaymentStatusID = 16 AND PaymentID = {payment_id}";
            object result = DatabaseHelper.Instance.GetScalarValue(query);

            if (result != null && result != DBNull.Value)
            {
                try
                {
                    return Convert.ToDateTime(result);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid date format retrieved from the database.");
                    return DateTime.MinValue;
                }
            }
            else
            {
                MessageBox.Show("payment not found or due date missing.");
                return DateTime.MinValue;
            }
        }
        public static List<FeeChallan> GetChallanReportRows(int studentId, int paymentId)
        {
            string query = $@"
        SELECT 
            p.PaymentID AS ChallanNumber,
            u.UserID AS RegNumber,
            u.FullName AS StudentName,
            p.DueDate,
            c.CourseName,
            p.Amount,
            p.Amount AS TotalAmount
        FROM payments p
        JOIN courses c ON p.CourseID = c.CourseID
        JOIN users u ON p.StudentID = u.UserID
        WHERE p.PaymentStatusID = 16
          AND p.StudentID = {studentId} AND p.PaymentID = {paymentId}";

            DataTable dt = DatabaseHelper.Instance.GetDataTable(query);

            List<FeeChallan> list = new List<FeeChallan>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new FeeChallan
                {
                    ChallanNumber = Convert.ToInt32(row["ChallanNumber"]),
                    RegNumber = Convert.ToInt32(row["RegNumber"]),
                    StudentName = row["StudentName"].ToString(),
                    DueDate = Convert.ToDateTime(row["DueDate"]),
                    CourseName = row["CourseName"].ToString(),
                    Amount = Convert.ToDecimal(row["Amount"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"])
                });
            }

            return list;
        }

        


        public static DataTable GetIncomeData()
        {
            string query = @"Select * from view_income_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetProfitLossData()
        {
            string query = @"Select * from view_profit_loss_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }


    }


}
