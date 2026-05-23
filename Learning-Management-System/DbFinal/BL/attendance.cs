using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Attendance
    {
        public int AttendanceID { get; private set; }
        public int StudentID { get; private set; }
        public int CourseID { get; private set; }
        public DateTime Date { get; private set; }
        public int StatusID { get; private set; }
        public int CourseName { get; private set; }

        public Attendance( int studentID, int courseID)
        {
            StudentID = studentID;
            CourseID = courseID;
        }
    }
}
