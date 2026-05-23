using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class enrollements_CRUD
    {
        public static void AddEnrollment(enrollment enrollment)
        {
            string insertQuery = $"INSERT INTO student_enrollment (StudentID, CourseID, EnrollmentDate, GPA) " +
                                 $"VALUES ({enrollment.StudentID}, {enrollment.CourseID}, '{enrollment.EnrollmentDate:yyyy-MM-dd}', {enrollment.GPA})";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public static void DeleteEnrollment(int studentID, int courseID)
        {
            string deleteQuery = $"DELETE FROM student_enrollment WHERE StudentID = {studentID} AND CourseID = {courseID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

     
        public static void UpdateEnrollment(enrollment enrollment)
        {
            string updateQuery = $"UPDATE student_enrollment SET " +
                                 $"EnrollmentDate = '{enrollment.EnrollmentDate:yyyy-MM-dd}', " +
                                 $"GPA = {enrollment.GPA} " +
                                 $"WHERE StudentID = {enrollment.StudentID} AND CourseID = {enrollment.CourseID}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        
        public static DataTable GetAllEnrollments()
        {
            string query = "SELECT * FROM student_enrollment";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetEnrollmentsByStudent(int studentID)
        {
            string query = $"SELECT * FROM student_enrollment WHERE StudentID = {studentID}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetEnrollmentsByCourse(int courseID)
        {
            string query = $"SELECT * FROM student_enrollment WHERE CourseID = {courseID}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
    }
}
