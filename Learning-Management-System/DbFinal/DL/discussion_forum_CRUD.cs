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
    internal class Discussion_Forum_CRUD : ICRUD<Discussion_Forum>
    {
        public void Add(Discussion_Forum p)
        {
            string parentPostValue = p.ParentPostID.HasValue ? p.ParentPostID.Value.ToString() : "NULL";
            string safeContent = p.PostContent.Replace("'", "''"); 

            string insertQuery = $@"
            INSERT INTO discussion_forum (CourseID,SenderID, ReceiverID,  PostTypeID, ParentPostID, PostContent) 
            VALUES ({p.CourseID}, {p.SenderID}, {p.ReceiverID}, {p.PostTypeID}, {parentPostValue}, '{safeContent}')";

            DatabaseHelper.Instance.Update(insertQuery);
        }


        public void Delete(int postID)
        {
            string deleteQuery = $"DELETE FROM discussion_forum WHERE PostID = {postID}";
            DatabaseHelper.Instance.Update(deleteQuery);
        }

        public void Update(Discussion_Forum p)
        {
            string parentPostValue = p.ParentPostID.HasValue ? p.ParentPostID.Value.ToString() : "NULL";

            string safeContent = p.PostContent.Replace("'", "''");
            string createdAtValue = p.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            string updateQuery = $@"
                        UPDATE discussion_forum 
                        SET 
                            CourseID = {p.CourseID}, 
                            SenderID = {p.SenderID}, 
                            ReceiverID = {p.ReceiverID}, 
                            ParentPostID = {parentPostValue}, 
                            PostContent = '{safeContent}',
                            CreatedAt='{createdAtValue}'
                        WHERE PostID = {p.PostID}";

            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static DataRow GetPostByID(int postID)
        {
            string query = $"SELECT * FROM discussion_forum WHERE PostID = {postID}";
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

        public static DataTable GetPostsByStudent(int userId)
        {
            string query = $@"
                   SELECT  d.PostID,l.Description,c.CourseName AS CourseID,d.PostContent,d.CreatedAt
                     FROM discussion_forum d
                     JOIN lookup l ON l.lookup_id = d.PostTypeID 
                     JOIN courses c ON c.CourseID= d.CourseID 
                     WHERE SenderID = {userId}";
            return DatabaseHelper.Instance.GetDataTable(query);

        }

        public static DataTable GetParentPostsByStudent(int userId,int courseID)
        {
            string query = $@"
                   SELECT  d.PostID,l.Description,c.CourseName AS CourseID,d.PostContent,d.CreatedAt
                     FROM discussion_forum d
                     JOIN lookup l ON l.lookup_id = d.PostTypeID 
                     JOIN courses c ON c.CourseID= d.CourseID 
                     WHERE ReceiverID = {userId} and PostTypeID=8 AND c.CourseID={courseID}";
            return DatabaseHelper.Instance.GetDataTable(query);

        }
        public static DataTable GetPostsByTeacher(int teacherId)
        {
            string query = $@"
            SELECT PostID, PostContent
            FROM discussion_forum
            WHERE SenderID = {teacherId}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static DataTable GetParentPostsByTeacher(int teacherId,int courseID)
        {
            string query = $@"
            SELECT PostID, PostContent
            FROM discussion_forum
            WHERE ReceiverID = {teacherId} AND PostTypeID=7 AND CourseID={courseID}";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetQuestionsForTeacher(int teacherId)
        {
            string query = $@"call stp_GetDiscussionForumPostsByReceiverAndPostType({teacherId}, 7)";

            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetRepliesByTeacher(int teacherId)
        {
            string query = $@"call stp_GetDiscussionForumPostsBySenderAndPostType({teacherId},8)";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetQuestionsByStudent(int studentId)
        {
            string query = $@"call stp_GetDiscussionForumPostsBySenderAndPostType({studentId},7)";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetRepliesForStudent(int studentId)
        {
            string query = $@"call stp_GetDiscussionForumPostsByReceiverAndPostType({studentId}, 8)";
            return DatabaseHelper.Instance.GetDataTable(query);
        }


    }
}
