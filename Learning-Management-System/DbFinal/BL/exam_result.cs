using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Exam_Result
    {
        public int ResultID { get; private set; }
        public int ExamID { get; private set; }
        public int StudentID { get; private set; }
        public int MarksObtained { get; private set; }
        public int TotalMarks { get; private set; }
        public string Grade { get; private set; }

        public Exam_Result(int examID,int studentID, int totalMarks, int marksObtained, string grade)
        {
            ExamID = examID;
            StudentID = studentID;
            MarksObtained = marksObtained;
            TotalMarks = totalMarks;
            Grade = grade;
        }
    }
}
