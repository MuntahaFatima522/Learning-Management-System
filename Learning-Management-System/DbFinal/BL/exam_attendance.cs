using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Exam_Attendance
    {
        public int Exam_Attendance_ID { get; private set; }
        public int ExamID { get; private set; }
        public int StudentID { get; private set; }
        public int StatusID { get; private set; }
        public DateTime TimeStamp { get; private set; }

        public Exam_Attendance(int StudentID,int ExamID)
        {
            this.StudentID = StudentID;
            this.ExamID = ExamID;
        }
    }
}


