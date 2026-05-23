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
    internal class Exam_Attendance_CRUD
    {
        public static void AddExamAttendance(Exam_Attendance attendance)
        {
            string insertQuery = $"INSERT INTO exam_attendance (ExamID,StudentID) " +
                                 $"VALUES ({attendance.ExamID}, {attendance.StudentID})";
            DatabaseHelper.Instance.Update(insertQuery);
        }
        public static DataTable GetMyExam(int userID)
        {
            string query = $@"
                          SELECT 
                ea.ExamID,
                ea.StudentID,
                l.Description as Status,
                e.Title AS Title,
                ea.Timestamp AS Date,
                c.CourseName
            FROM exam_attendance ea
            JOIN exams e ON e.ExamID = ea.ExamID
            JOIN courses c ON c.CourseID = e.CourseID 
            JOIN lookup l ON l.lookup_id=ea.StatusID
            WHERE e.ExamTypeID <> 9 AND ea.StudentID = {LoggedInUser.userID} AND ea.StatusID=1;

                ";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static bool HasStudentAlreadyAttended(Exam_Attendance ea)
        {
            string query = $@"
        SELECT COUNT(*) 
        FROM exam_attendance 
        WHERE StudentID = {ea.StudentID} AND ExamID = {ea.ExamID}";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                {
                    return true;
                }
                return false;
            }
        }

        public static void MarkAttendanceAsPresent(int examAttendanceId)
        {
            string updateQuery = $"UPDATE exam_attendance SET StatusID = 1 " +
                                 $"WHERE ExamAttendanceID = {examAttendanceId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static DataTable GetAllAttendance(int teacher_id,int courseId,int examId)
        {
            string query = $@"
                        SELECT 
                            a.ExamAttendanceID,
                            e.Title AS Title,
                            u.FullName AS StudentName,
                            c.CourseName,
                            a.TimeStamp,
                            l.Description AS Status
                        FROM exam_attendance a
                        INNER JOIN exams e ON a.ExamID = e.ExamID
                        INNER JOIN courses c ON e.CourseID = c.CourseID
                        INNER JOIN course_teachers ct ON c.CourseID = ct.CourseID
                        INNER JOIN users u ON a.StudentID = u.UserID
                        INNER JOIN lookup l ON a.StatusID = l.lookup_id
                        WHERE ct.TeacherID = {teacher_id} AND c.CourseID={courseId} AND a.ExamId={examId};
                         ";

            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static DataTable GetAbsentAttendance(int teacher_id,int courseID,int examID)
        {
            string query = $@"
                        SELECT 
                        a.ExamAttendanceID,
                        e.ExamID,
                        a.StudentID,
                        u.FullName AS StudentName,
                        c.CourseName,
                        a.TimeStamp,
                        l.Description AS Status
                    FROM exam_attendance a
                    INNER JOIN exams e ON a.ExamID = e.ExamID
                    INNER JOIN courses c ON e.CourseID = c.CourseID
                    INNER JOIN course_teachers ct ON c.CourseID = ct.CourseID
                    INNER JOIN users u ON a.StudentID = u.UserID
                    INNER JOIN lookup l ON a.StatusID = l.lookup_id
                    WHERE ct.TeacherID = {teacher_id} AND c.CourseID={courseID} AND a.ExamID={examID} AND a.StatusID = 2;
    ";
            return DatabaseHelper.Instance.GetDataTable(query);

        }

    }
}
