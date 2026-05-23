using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.Reports.BL;

namespace DbFinal.DL
{
    internal class Enrollment_CRUD
    {
        public static void AddEnrollment(Enrollment enrollment)
        {
            var db = DatabaseHelper.Instance;
            var (conn, transaction) = db.BeginTransaction();

            try
            {
                string query = "INSERT INTO enrollments (StudentID, CourseID) VALUES (@StudentID, @CourseID)";

                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", enrollment.StudentID },
                    { "@CourseID", enrollment.CourseID }
                };

                db.ExecuteNonQueryInTransaction(query, parameters, conn, transaction);


                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Transaction failed: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        public static void DeleteEnrollment(int studentID, int courseID)
        {
            string deleteQuery = $"DELETE FROM enrollments WHERE StudentID = {studentID} AND CourseID = {courseID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public static DataTable GetStudentCourse(int userID)
        {
            string query = $"SELECT e.EnrollmentID,e.StudentID,e.EnrollmentDate, c.CourseID,c.CourseName, c.Description FROM enrollments e JOIN courses c ON e.CourseID = c.CourseID WHERE e.StudentID = {LoggedInUser.userID} ;";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetEnrolledCourseIDs(int studentId)
        {
            string query = $@"SELECT c.CourseID,c.CourseName
                     FROM enrollments e
                     JOIN courses c ON e.CourseID = c.CourseID
                     WHERE e.StudentID = {studentId}";
            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static bool IsAlreadyEnrolled(int studentId, int courseId)
        {
            string query = $"SELECT COUNT(*) FROM enrollments WHERE StudentID = {studentId} AND CourseID = {courseId}";
            int count = Convert.ToInt32(DatabaseHelper.Instance.GetScalarValueAsInt(query));
            return count > 0;
        }
        public static DataTable GetEnrolledStudents(int teacherId)
        {
            string query = $@"call stp_GetEnrolledStudentsByTeacherID({teacherId})";
            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static DataTable GetAllEnrolledStudentsForReport()
        {
            string query = $@"Select * from view_enrollment_report";
            
            return DatabaseHelper.Instance.GetDataTable(query);

        }

    }
}
