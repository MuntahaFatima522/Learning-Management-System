using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Enrollment
    {
        public int EnrollmentID { get; private set; }
        public int StudentID { get; private set; }
        public int CourseID { get; private set; }
        public DateTime EnrollmentDate { get; private set; }
        public string CourseName { get; private set; }
        public string Description { get; private set; }
        public string StudentName { get; private set; }


        public Enrollment(int StudentID,int CourseID)
        {
            this.StudentID = StudentID;
            this.CourseID = CourseID;
        }
    }
}

