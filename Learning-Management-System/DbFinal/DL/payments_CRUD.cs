using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class payments_CRUD
    {
        public static void AddPayment(payments payment)
        {
            string insertQuery = $"INSERT INTO student_teacher_payments (StudentID, TeacherID, PaymentAmount, PaymentDate, Status) " +
                                 $"VALUES ({payment.StudentID}, {payment.TeacherID}, {payment.PaymentAmount}, '{payment.PaymentDate:yyyy-MM-dd}', '{payment.Status}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public static void DeletePayment(int studentID, int teacherID)
        {
            string deleteQuery = $"DELETE FROM student_teacher_payments WHERE StudentID = {studentID} AND TeacherID = {teacherID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public static void UpdatePayment(payments payment)

        {
            string updateQuery = $"UPDATE student_teacher_payments SET " +
                                 $"PaymentAmount = {payment.PaymentAmount}, " +
                                 $"PaymentDate = '{payment.PaymentDate:yyyy-MM-dd}', " +
                                 $"Status = '{payment.Status}' " +
                                 $"WHERE StudentID = {payment.StudentID} AND TeacherID = {payment.TeacherID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static DataTable GetAllPayments()
        {
            string query = "SELECT * FROM student_teacher_payments";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
    }
}
