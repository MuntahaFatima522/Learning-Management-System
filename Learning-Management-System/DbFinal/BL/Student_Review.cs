using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Student_Review
    {
        public int ReviewID { get; private set; }
        public int StudentID { get; private set; }
        public int TeacherID { get; private set; }
        public int Rating { get; private set; }
        public string ReviewText { get; private set; }
        public DateTime ReviewDate { get; private set; }
        public int ApprovalID { get; private set; }
        public string Description { get; private set; }
        public string TeacherName { get; private set; }
        public Student_Review(int studentID, int teacherID, int rating, string reviewText)
        {
            StudentID = studentID;
            TeacherID = teacherID;
            Rating = rating;
            ReviewText = reviewText;
            
        }
    }
}
