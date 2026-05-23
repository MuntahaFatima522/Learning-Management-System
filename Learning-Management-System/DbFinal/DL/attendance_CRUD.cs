using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.DL
{
    internal class Attendance_CRUD
    {
        public static void AddAttendance(Attendance a)
        {
            string insertQuery = $"INSERT INTO attendance (StudentID, CourseID) " +
                                 $"VALUES ({a.StudentID}, {a.CourseID})";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public static DataTable GetAllAbsentAttendance(int teacherId,int courseId,DateTime date)
        {
            string query = $@"
              SELECT 
                    a.AttendanceID,
                    a.StudentID,
                    u.FullName AS StudentName,
                    a.CourseID,
                    c.CourseName AS CourseName,
                    a.Date,
                    l.Description AS Status
                FROM 
                    attendance a
                JOIN 
                    users u ON a.StudentID = u.UserID
                JOIN 
                    courses c ON a.CourseID = c.CourseID
                LEFT JOIN 
                    lookup l ON a.StatusID = l.lookup_id
            WHERE 
                l.category = 'Attendance Status'
                AND a.StatusID = 2
                AND a.CourseID IN (
                    SELECT CourseID
                    FROM course_teachers
                    WHERE TeacherID = {teacherId} AND c.CourseID={courseId} AND a.Date='{date: yy-MM-dd}'
                );
            ";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetAllAttendance(int teacherId,int courseId,DateTime date)
        {
            string query = $@"
                SELECT 
                    a.AttendanceID,
                    a.StudentID,
                    u.FullName AS StudentName,
                    a.CourseID,
                    c.CourseName AS CourseName,
                    a.Date,
                    l.Description AS Status
                FROM 
                    attendance a
                JOIN 
                    users u ON a.StudentID = u.UserID
                JOIN 
                    courses c ON a.CourseID = c.CourseID
                LEFT JOIN 
                    lookup l ON a.StatusID = l.lookup_id
                WHERE 
                    l.category = 'Attendance Status'
                    AND a.CourseID IN (
                        SELECT CourseID
                        FROM course_teachers
                        WHERE TeacherID = {teacherId} AND a.CourseId={courseId} AND a.Date='{date:yy-MM-dd}'
                Order by a.CourseID,a.Date
                    )";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static void MarkAttendanceAsPresent(int attendanceId)
        {
            string updateQuery = $"UPDATE attendance SET StatusID = 1 " +
                                 $"WHERE AttendanceID = {attendanceId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static DataTable GetAttendanceByDate(int userID, DateTime date)
        {
            string query = $@"
  
                SELECT 
            c.CourseName AS CourseName,
            a.Date,
            l.Description AS Status
        FROM 
            attendance a
        LEFT JOIN 
            lookup l ON a.StatusID = l.lookup_id
        JOIN 
            courses c ON c.CourseID = a.CourseID 
        WHERE 
            l.category = 'Attendance Status'
            AND a.Date = '{date:yyyy-MM-dd}'
            AND StudentID = {LoggedInUser.userID}
        ORDER BY 
            a.StudentID";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetDatesOnly(int userID)
        {
            string query = $@"
  
            SELECT   distinct(Date)
         FROM attendance a
         WHERE a.studentID= {LoggedInUser.userID}
         ORDER BY a.date DESC";
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetDatesForCourse(int userID,int courseId)
        {
            string query = $@"
  
            SELECT distinct(Date)
         FROM attendance a
         WHERE a.CourseID={courseId}
         ORDER BY a.date DESC";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetCourseAttendanceOnly(int userID, int courseID)
        {
            string query = $"call stp_GetAttendanceByStudentAndCourseID({userID}, {courseID})";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetAttendanceForTeacher(int userID, int courseID)
        {
            string query = $@"
  
                  SELECT 
                c.CourseID,
                a.StudentID,
                u.FullName AS StudentName,
                c.CourseName,
                a.Date,
                l.Description AS Status
            FROM 
                attendance a
            JOIN 
                users u ON a.StudentID = u.UserID
            LEFT JOIN 
                lookup l ON a.StatusID = l.lookup_id
            JOIN 
                courses c ON c.CourseID = a.CourseID 
            JOIN 
                course_teachers ct ON ct.CourseID = a.CourseID 
            WHERE 
                l.category = 'Attendance Status'
                AND ct.TeacherID = {LoggedInUser.userID}
                AND a.CourseID = {courseID} Order by a.Date";

                            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable AttendanceForReport()
        {
            string query = @"Select * from view_attendance_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static bool IsAlreadyAttended(int studentId, int courseId,DateTime date)
        {
            string query = $"SELECT COUNT(*) FROM attendance WHERE StudentID = {studentId} AND CourseID = {courseId} AND Date='{date:yy-MM-dd}'";
            int count = Convert.ToInt32(DatabaseHelper.Instance.GetScalarValueAsInt(query));
            return count > 0;
        }

    }
}
