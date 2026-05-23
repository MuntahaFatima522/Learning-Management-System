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
    internal class Exam_CRUD : ICRUD<Exam>
    {

        public void Add(Exam exam)
        {
            string durationValue = exam.DurationMinutes.HasValue ? exam.DurationMinutes.Value.ToString() : "NULL";

            string insertQuery = $"INSERT INTO exams (CourseID, ExamTypeID, Title, Description, Date, DurationMinutes) " +
                                 $"VALUES ({exam.CourseID}, {exam.ExamTypeID}, '{exam.Title}', '{exam.Description}', '{exam.Date:yyyy-MM-dd}', {durationValue})";

            DatabaseHelper.Instance.Update(insertQuery);
        }

        public void Delete(int ExamID)
        {
            string deleteQuery = $"DELETE FROM exams WHERE ExamID = {ExamID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }
        public void Update(Exam exam)
        {
            string durationValue = exam.DurationMinutes.HasValue ? exam.DurationMinutes.Value.ToString() : "NULL";

            string updateQuery = $"UPDATE exams SET " +
                                 $"CourseID = {exam.CourseID}, " +
                                 $"ExamTypeID = {exam.ExamTypeID}, " +
                                 $"Title = '{exam.Title}', " +
                                 $"Description = '{exam.Description}', " +
                                 $"Date = '{exam.Date:yyyy-MM-dd}', " +
                                 $"DurationMinutes = {durationValue} " +
                                 $"WHERE ExamID = {exam.ExamID}";

            DatabaseHelper.Instance.Update(updateQuery);

        }

        public static DataTable GetExamsByTeacher(int teacherId)
        {
            string query = $@"
        SELECT e.* 
        FROM exams e
        JOIN course_teachers ct ON e.CourseID = ct.CourseID
        WHERE ct.TeacherID = {teacherId}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetAllAssignments(int userID)
        {
            string query = $@"
                    SELECT 
                        e.ExamID,
                        e.Title,
                        e.Date,
                        e.ExamTypeID,
                        e.Description,
                        e.CourseID,
                        c.CourseName
                    FROM 
                        exams e
                    JOIN 
                        enrollments en ON e.CourseID = en.CourseID
                    JOIN 
                        courses c ON e.CourseID = c.CourseID
                    WHERE 
                        e.ExamTypeID = 9
                        AND en.StudentID = {LoggedInUser.userID}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetAllAssignmentsForTeacher(int userID)
        {
            string query = $@"
                    SELECT Distinct
                 e.ExamID,
                 e.Title,
                 e.Date AS Deadline,
                 e.Description,
                 e.CourseID,
                 c.CourseName
             FROM 
                 exams e
             JOIN 
                 enrollments en ON e.CourseID = en.CourseID
             JOIN 
                 courses c ON e.CourseID = c.CourseID
            JOIN 
                 course_teachers ct ON ct.CourseID = c.CourseID
             WHERE 
                 e.ExamTypeID = 9
                 AND ct.TeacherID = {LoggedInUser.userID}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetAllExam(int userID)
        {
                            string query = $@"SELECT distinct
                    e.ExamID,
                    e.Title,
                    e.Date,
                    e.DurationMinutes,
                    l.Description AS ExamTypeID,
                    c.CourseName
                FROM exams e
                JOIN courses c ON e.CourseID = c.CourseID
                JOIN enrollments en ON e.CourseID = en.CourseID
                JOIN lookup l ON e.ExamTypeID = l.lookup_id
                WHERE en.StudentID = {LoggedInUser.userID}
                    AND e.ExamTypeID <>9";
            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static DataTable GetExamsOfEnrolledCourses(int studentId)
        {
            string query = $@"
                        SELECT 
                            e.ExamID,
                            CONCAT(c.CourseName, ' - ', e.Title) AS DisplayExam
                        FROM exams e
                        INNER JOIN enrollments en ON e.CourseID = en.CourseID
                        INNER JOIN courses c ON c.CourseID=e.CourseID
                        WHERE en.StudentID = {studentId} AND ExamTypeID<>9";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
       

        public static DateTime GetDueDateForAssignment(int assignment_id)
        {
            string query = $"SELECT Date FROM exams WHERE ExamTypeID = 9 AND ExamID = {assignment_id}";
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
                MessageBox.Show("Assignment not found or due date missing.");
                return DateTime.MinValue;
            }
        }

        public static bool IsExamScheduledOnDate(DateTime date)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM exams WHERE Date = '{date:yyyy-MM-dd}'";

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
                MessageBox.Show("Error checking exam date: " + ex.Message);
            }
            return false;
        }
        public static bool IsExamScheduledOnDate(DateTime date,int exam_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM exams WHERE Date = '{date:yyyy-MM-dd}' and ExamID<>{exam_id}";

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
                MessageBox.Show("Error checking exam date: " + ex.Message);
            }
            return false;
        }
        public static DataRow GetExamByID(int examID)
        {
            string query = $"SELECT * FROM exams WHERE ExamID = {examID}";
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

        public static DataTable GetExamsByCourseAndType(int courseId, int examTypeId)
        {
            string query = $"SELECT ExamID, Title FROM exams WHERE CourseID = {courseId} AND ExamTypeID = {examTypeId}";
            return DatabaseHelper.Instance.GetDataTable(query);

        }

        public static DataTable LoadExamsTitles(int courseID)
        {
            string query = $"SELECT ExamID, Title FROM exams WHERE CourseID = {courseID} AND ExamTypeID <>9 ";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

    }
}
