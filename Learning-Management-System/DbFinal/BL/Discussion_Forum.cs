 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Discussion_Forum
    {
        public int PostID { get; private set; }
        public int CourseID { get; private set; }
        public int PostTypeID { get; private set; }
        public int? ParentPostID { get; private set; }
        public string PostContent { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public int ReceiverID { get; private set; }
        public int SenderID { get; private set; }


        public Discussion_Forum(int courseID, int senderID, int receiverID, int postTypeID, int? parentPostID, string postContent)
        {
            CourseID = courseID;
            SenderID = senderID;
            ReceiverID = receiverID;
            PostTypeID = postTypeID;
            ParentPostID = parentPostID;
            PostContent = postContent;
        }
        public Discussion_Forum(int postID, int courseID, int senderID, int receiverID, int postTypeID, int? parentPostID, string postContent, DateTime createdAt)
        {
            PostID = postID;
            CourseID = courseID;
            SenderID= senderID;
            ReceiverID = receiverID;
            PostTypeID = postTypeID;
            ParentPostID = parentPostID;
            PostContent = postContent;
            CreatedAt = createdAt;
        }
    }
}
