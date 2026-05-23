using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.Reports.BL;
using MySql.Data.MySqlClient;

namespace DbFinal.DL
{
    internal class Exam_Result_CRUD
    {
        
        public static void UpdateExamResult(Exam_Result result)
        {
            var db = DatabaseHelper.Instance;
            var (conn, transaction) = db.BeginTransaction();

            try
            {
                string updateQuery = "UPDATE results SET " +
                                     "TotalMarks = @TotalMarks, " +
                                     "MarksObtained = @MarksObtained, " +
                                     "Grade = @Grade " +
                                     "WHERE ExamID = @ExamID AND StudentID = @StudentID";

                var parameters = new Dictionary<string, object>
                {
                    { "@TotalMarks", result.TotalMarks },
                    { "@MarksObtained", result.MarksObtained },
                    { "@Grade", result.Grade },
                    { "@ExamID", result.ExamID },
                    { "@StudentID", result.StudentID }
                };

                db.ExecuteNonQueryInTransaction(updateQuery, parameters, conn, transaction);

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

        public static DataTable GetAssignmentResults(int userID, int assignmentID)
        {
                    string query = $@"
                               SELECT  
                    e.Title,
                    COALESCE(CAST(r.MarksObtained AS CHAR), 'Not marked') AS MarksObtained,
                    COALESCE(CAST(r.TotalMarks AS CHAR), 'Not marked') AS TotalMarks,
                    COALESCE(r.Grade, 'Not marked') AS Grade,
                    e.Date AS SubmissionDate
                FROM 
                    results r
                JOIN 
                    exams e ON r.ExamID = e.ExamID
                WHERE 
                    r.StudentID = {userID}
                    AND r.ExamID = {assignmentID}
                    AND e.ExamTypeID = 9";

                    return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetAssignmentsOnly(int userID)
        {
            string query = $@"
                           SELECT 
                        e.ExamID AS AssignmentID,
                        e.Title,
                        c.CourseName
                    FROM 
                        exams e
                    JOIN 
                        enrollments en ON e.CourseID = en.CourseID
                    JOIN
                        courses c ON e.CourseID = c.CourseID
                    WHERE 
                        en.StudentID = {LoggedInUser.userID}
                        AND e.ExamTypeID = 9";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetExamsResultOnly(int userID, int courseID)
        {
            string query = $@"
                  call stp_GetExamResultsByStudentAndCourseID({userID}, {courseID});"; 

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetResults(int courseID, int examtypeid)
        {
            string query = $@"
        SELECT 
            s.FullName AS StudentName,
            er.StudentID,
            er.ExamID,
            er.Grade,
            er.MarksObtained,
            er.TotalMarks,
            er.TotalMarks,
            e.Title AS Title,
            c.CourseName
        FROM results er
        JOIN exams e ON e.ExamID = er.ExamID
        JOIN courses c ON c.CourseID = e.CourseID  
        JOIN users s ON s.UserID = er.StudentID
        WHERE c.CourseID = {courseID} AND e.ExamTypeID = {examtypeid}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetTopThreeResults(int courseID, int examtypeid)
        {
            string query = $@"
               SELECT 
            CASE pos
                WHEN 1 THEN '1st'
                WHEN 2 THEN '2nd'
                WHEN 3 THEN '3rd'
            END AS Position,
            StudentName,
            StudentID,
            ExamID,
            Grade,
            MarksObtained,
            TotalMarks,
            Title,
            CourseName
        FROM (
            SELECT 
                s.FullName AS StudentName,
                er.StudentID,
                er.ExamID,
                er.Grade,
                er.MarksObtained,
                er.TotalMarks,
                e.Title,
                c.CourseName,
                ROW_NUMBER() OVER (PARTITION BY e.Title ORDER BY er.MarksObtained DESC) AS pos
            FROM results er
            JOIN exams e ON e.ExamID = er.ExamID
            JOIN courses c ON c.CourseID = e.CourseID  
            JOIN users s ON s.UserID = er.StudentID
            WHERE c.CourseID = {courseID} AND e.ExamTypeID = {examtypeid}
        ) AS ranked
        WHERE pos <= 3";

            return DatabaseHelper.Instance.GetDataTable(query);
        }



        public static DataTable getStudentsByExamId(int examID)
        {
            string query = $@"
        SELECT 
            r.StudentID,
            u.FullName AS StudentName
        FROM 
            results r
        JOIN 
            users u ON u.UserID=r.StudentID
        WHERE 
            r.ExamID={examID}";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataRow GetResultByExamAndStudent(int examId, int studentId)
        {
            string query = $"SELECT * FROM results WHERE ExamID = {examId} AND StudentID = {studentId}";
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
        public static DataTable ResultsForReport()
        {
            string query = $@"Select * from view_results_report";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static List<Student_Result> GetStudentResults(int studentId, int courseId)
        {
            string query = $@"
        SELECT 
            c.CourseName,
            u.FullName AS StudentName,
            l.Description AS ExamType,
            COALESCE(CAST(r.TotalMarks AS CHAR), 'Not marked') AS TotalMarks,
            COALESCE(CAST(r.MarksObtained AS CHAR), 'Not marked') AS MarksObtained,
            COALESCE(r.Grade, 'Not marked') AS Grade
        FROM 
            results r
        JOIN 
            exams e ON e.ExamID = r.ExamID
        JOIN 
            courses c ON e.CourseID = c.CourseID
        JOIN 
            users u ON r.StudentID = u.UserID
        JOIN 
            lookup l ON e.ExamTypeID = l.lookup_id
        WHERE 
            r.StudentID = {studentId}
            AND e.CourseID = {courseId}";

            DataTable dt = DatabaseHelper.Instance.GetDataTable(query);

            List<Student_Result> results = new List<Student_Result>();
            foreach (DataRow row in dt.Rows)
            {
                results.Add(new Student_Result
                {
                    CourseName = row["CourseName"].ToString(),
                    StudentName = row["StudentName"].ToString(),
                    ExamType = row["ExamType"].ToString(),
                    TotalMarks = row["TotalMarks"].ToString(),     
                    ObtainedMarks = row["MarksObtained"].ToString(), 
                    Grade = row["Grade"].ToString()
                });
            }

            return results;
        }


    }
}