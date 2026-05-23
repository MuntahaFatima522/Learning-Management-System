using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using MySql.Data.MySqlClient;

namespace DbFinal.DL
{
    internal class Course_Teacher_CRUD
    {
        public static void AddCourseTeacher(Course_Teacher ct)
        {
            var db = DatabaseHelper.Instance;
            var (conn, transaction) = db.BeginTransaction();

            try
            {
                string insertQuery = "INSERT INTO course_teachers (CourseID, TeacherID) VALUES (@CourseID, @TeacherID)";

                var parameters = new Dictionary<string, object>
                {
                    { "@CourseID", ct.CourseID },
                    { "@TeacherID", ct.TeacherID }
                };

                db.ExecuteNonQueryInTransaction(insertQuery, parameters, conn, transaction);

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

        public static void DeleteCourseTeacher(int courseID, int teacherID)
        {
            string deleteQuery = $"DELETE FROM course_teachers WHERE CourseID = {courseID} AND TeacherID = {teacherID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

       

        public static DataTable GetCourseTeachers(int courseID)
        {
            string query = $@"SELECT 
                    ct.TeacherID,
                    u.FullName AS TeacherName
                FROM 
                    course_teachers ct
                JOIN 
                    users u ON ct.TeacherID = u.UserID
                WHERE 
                    ct.CourseID = '{courseID}'";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetCoursesWithTeachers()
        {
            string query = "SELECT ct.CourseID,c.CourseName,ct.TeacherID,u.FullName AS TeacherName FROM  course_teachers ct JOIN courses c ON ct.CourseID = c.CourseID JOIN users u ON ct.TeacherID = u.UserID;";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetDistinctCoursesWithTeachers()
        {
            string query = $"SELECT Distinct ct.CourseID,c.CourseName FROM  course_teachers ct JOIN courses c ON ct.CourseID = c.CourseID JOIN users u ON ct.TeacherID = u.UserID where ct.TeacherID={LoggedInUser.userID};";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetCoursesTeachers()
        {
            string query = "SELECT * FROM view_course_teachers";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetCoursesID()
        {
            string query = @"
            SELECT DISTINCT
                ct.CourseID,
                c.CourseName
            FROM 
                course_teachers ct
            JOIN 
                courses c ON ct.CourseID = c.CourseID
            ";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        
        public static DataTable GetTeachersForLoggedInStudent(int userId)
        {
          string query = $@"SELECT DISTINCT ct.TeacherID, u.FullName AS teacher_name
                                 FROM course_teachers ct
                                 JOIN enrollments e ON e.CourseID = ct.CourseID
                                 JOIN users u ON u.UserID = ct.TeacherID
                                 WHERE e.StudentID = {userId};";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static bool IsCourseAssignedToTeacher(int courseId, int teacherId)
        {
            string query = $"SELECT COUNT(*) FROM course_teachers WHERE CourseID = {courseId} AND TeacherID = {teacherId}";

            int count = Convert.ToInt32(DatabaseHelper.Instance.GetScalarValueAsInt(query));
            return count > 0; 
        }
        public static DataTable GetAssignedCoursesForTeacher(int teacherId)
        {
            string query = $@"
        SELECT c.CourseID, c.CourseName
        FROM course_teachers ct
        JOIN courses c ON ct.CourseID = c.CourseID
        WHERE ct.TeacherID = {teacherId}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetMyCourses(int userID)
        {
            string query = $@"
              SELECT ct.CourseID, c.CourseName, c.Credits, c.Fee*4 AS CoursePay
        FROM course_teachers ct
        JOIN courses c on c.CourseID= ct.CourseID
        WHERE ct.TeacherID ={LoggedInUser.userID}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

    }
}
