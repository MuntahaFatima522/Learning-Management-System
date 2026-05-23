using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Exam
    {
        public int ExamID { get; private set; }
        public int CourseID { get; private set; }
        public int ExamTypeID { get; private set; }
        public DateTime Date { get; private set; }
        public string Description { get; private set; }
        public string Title { get; private set; }
        public int? DurationMinutes { get; private set; }

        public Exam(int examID,int courseID, int examTypeID, string title, string description, DateTime date, int? durationMinutes)
        {
            ExamID = examID;
            CourseID = courseID;
            ExamTypeID = examTypeID;
            Date = date;
            Description = description;
            Title = title;
            DurationMinutes = durationMinutes;
        }

        public Exam(int courseID, int examTypeID, string title, string description, DateTime date, int? duration)
        {
            CourseID = courseID;
            ExamTypeID = examTypeID;
            Title = title;
            Description = description;
            Date = date;
            DurationMinutes = duration; 
        }

    }
}
