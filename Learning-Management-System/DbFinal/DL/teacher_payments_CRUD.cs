using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class teacher_payments_CRUD
    {
        public static void AddPayment(teacher_payments pay)
        {
            string insertQuery = $"INSERT INTO payments (TeacherID, PaymentAmount, PaymentDate, PaymentStatus) " +
                                 $"VALUES ({pay.TeacherID}, {pay.PaymentAmount}, '{pay.PaymentDate:yyyy-MM-dd HH:mm:ss}', '{pay.PaymentStatus}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public static void UpdatePayment(teacher_payments pay)
        {
            string updateQuery = $"UPDATE payments SET " +
                                 $"TeacherID = {pay.TeacherID}, " +
                                 $"PaymentAmount = {pay.PaymentAmount}, " +
                                 $"PaymentDate = '{pay.PaymentDate:yyyy-MM-dd HH:mm:ss}', " +
                                 $"PaymentStatus = '{pay.PaymentStatus}' " +
                                 $"WHERE PaymentID = {pay.PaymentID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static void DeletePayment(int paymentID)
        {
            string deleteQuery = $"DELETE FROM payments WHERE PaymentID = {paymentID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public static DataTable GetAllPayments()
        {
            string query = "SELECT * FROM payments";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetPaymentsByTeacher(int teacherID)
        {
            string query = $"SELECT * FROM payments WHERE TeacherID = {teacherID}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetPendingPayments()
        {
            string query = "SELECT * FROM payments WHERE PaymentStatus = 'Pending'";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
    }
}
