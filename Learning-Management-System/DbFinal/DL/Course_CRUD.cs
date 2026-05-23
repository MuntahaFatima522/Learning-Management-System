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
    internal class Course_CRUD : ICRUD<Course>
    {
        public void Add(Course c)
        {
            string insertQuery = $"CALL stp_AddCourse('{c.CourseName}', '{c.Description}', {c.Credits}, {c.Fee})";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public void Delete(int courseID)
        {
            string deleteQuery = $"CALL stp_DeleteCourse({courseID})";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public void Update(Course c)
        {
            string updateQuery = $"CALL stp_UpdateCourse({c.CourseID},'{c.CourseName}','{c.Description}',{c.Credits},{c.Fee})";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static DataTable GetCourses()
        {
            string query = "SELECT * FROM view_all_courses";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataRow GetCourseByID(int courseID)
        {
            string query = $"SELECT * FROM courses where CourseID={courseID}";
            try
            {
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count > 0)
                        return dt.Rows[0];

                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static DataTable GetCoursesID()
        {
            string query = "SELECT * from courses";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static bool IsCourseNameExists(string courseName)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM courses WHERE CourseName = '{courseName}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking course name: " + ex.Message);
            }
            return false;
        }
        public static bool IsCourseAlreadyEntered(Course course)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM courses WHERE CourseName = '{course.CourseName}' AND Description = '{course.Description}' AND Credits = {course.Credits}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking existing course: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

      
        public static DataTable GetCoursesForResults(int userID)
        {
            string query = $@"
                        SELECT 
                            c.CourseID,
                            c.CourseName    
                        FROM courses c
                        JOIN enrollments e ON e.CourseID = c.CourseID
                        WHERE e.StudentID = {LoggedInUser.userID}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }


    }
}
