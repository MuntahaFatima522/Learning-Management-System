using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Course_Teacher
    {
        public int CourseID { get; private set; }
        public int TeacherID { get; private set; }

        public string TeacherName { get; private set; }
        public string CourseName { get; private set; }
        public int Credits { get; private set; }
        public decimal Fee { get; private set; }

        public Course_Teacher(int courseID, int teacherID)
        {
            CourseID = courseID;
            TeacherID = teacherID;
        }
    }
}
