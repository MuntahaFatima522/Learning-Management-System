using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using MySql.Data.MySqlClient;

namespace DbFinal.DL
{
    internal class Submission_CRUD : ICRUD<Submission>
    {
        public void Add(Submission sub)
        {
            string insertQuery = $"INSERT INTO assignment_submissions (AssignmentID, StudentID, FilePath) " +
                                 $"VALUES ({sub.AssignmentID}, {sub.StudentID}, '{sub.FilePath}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }
        public void Update(Submission sub)
        {
            string escapedFilePath = sub.FilePath.Replace("\\", "\\\\");

            string updateQuery = $"UPDATE assignment_submissions SET " +
                                 $"AssignmentID = {sub.AssignmentID}, " +
                                 $"StudentID = {sub.StudentID}, " +
                                 $"FilePath = '{escapedFilePath}', " +
                                 $"SubmissionDate = '{sub.SubmissionDate:yyyy-MM-dd HH:mm:ss}' " +
                                 $"WHERE SubmissionID = {sub.SubmissionID}";

            DatabaseHelper.Instance.Update(updateQuery);
        }

        public void Delete(int submissionID)
        {
            string deleteQuery = $"DELETE FROM assignment_submissions WHERE SubmissionID = {submissionID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public static DataTable GetAllSubmissions(int userID)
        {
                string query = $@"
                         SELECT  
                        assign.SubmissionID AS SubmissionID,
                        assign.StudentID,
                        assign.AssignmentID AS AssignmentID,
                        assign.SubmissionDate,
                        assign.FilePath,
                        e.Title AS Title,
                        c.CourseName AS CourseName
                    FROM 
                        assignment_submissions assign
                    JOIN 
                        exams e ON assign.AssignmentID = e.ExamID
                    JOIN 
                        courses c ON e.CourseID = c.CourseID
                    WHERE 
                        assign.StudentID = {LoggedInUser.userID}
                        AND e.ExamTypeID = 9";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static bool IsAssignmentAlreadySubmitted(int assignmentId, int studentId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM assignment_submissions WHERE AssignmentID ={assignmentId} AND StudentID = {studentId}";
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
                MessageBox.Show("Error checking assignments: " + ex.Message);
            }
            return false;
        }
        public static DataRow GetSubmissionByID(int submissionID)
        {
            string query = $"SELECT * FROM assignment_submissions WHERE SubmissionID = {submissionID}";
            DataTable dt = DatabaseHelper.Instance.GetDataTable(query);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }
        public static DataTable GetSubmissionByAssignemnt(int userID,int assignmentId)
        {
            string query = $@"call finalprojectdb.stp_GetAssignmentSubmissionsForExam({userID}, {assignmentId});";
            return DatabaseHelper.Instance.GetDataTable(query);

        }



    }
}
