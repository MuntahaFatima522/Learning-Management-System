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
    internal class Student_Review_CRUD
    {
        public static void AddReview(Student_Review rev)
        {
            string insertQuery = $"INSERT INTO student_reviews (StudentID, TeacherID, Rating, ReviewText) " +
                                 $"VALUES ({rev.StudentID}, {rev.TeacherID}, {rev.Rating}, '{rev.ReviewText}')";
            DatabaseHelper.Instance.Update(insertQuery);
        }

        public static void DeleteReview(int reviewID)
        {
            string deleteQuery = $"DELETE FROM reviews WHERE ReviewID = {reviewID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public static DataTable GetUnapprovedReviews()
        {
            string query = "SELECT * FROM view_unapproved_studentreviews";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetAllReviewsForTeacher(int userID)
        {
            string query = $@"call stp_GetStudentReviewsByTeacherID({userID});";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static void UpdateReviewtoApproved(int reviewId)
        {
            string updateQuery = $"UPDATE student_reviews SET ApprovalID = 20 " +
                               $"WHERE ReviewID = {reviewId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static void UpdateReviewtoDisApproved(int reviewId)
        {
            string updateQuery = $"UPDATE student_reviews SET ApprovalID = 21 " +
                               $"WHERE ReviewID = {reviewId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static bool HasAlreadyReviewed(int studentId, int teacherId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM student_reviews WHERE StudentID = {studentId} AND TeacherID = {teacherId}";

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
                MessageBox.Show("Error checking existing review: " + ex.Message);
            }

            return false;
        }
        public static DataTable GetAllStudentReviews(int userID)
        {
            string query = $@"SELECT  
            r.ApprovalID,
            r.ReviewID,
            u.FullName as TeacherName,
            r.Rating,
            r.ReviewText,
            r.ReviewDate,
            l.Description
            FROM student_reviews r
            JOIN lookup l ON l.lookup_id=r.ApprovalID
            JOIN users u ON u.UserID = r.TeacherID
            WHERE studentID= {LoggedInUser.userID} ";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
    }
}
