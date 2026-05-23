using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Submission
    {
        public int SubmissionID { get; private set; }
        public int AssignmentID { get; private set; }
        public int StudentID { get; private set; }
        public string FilePath { get; private set; }
        public string CourseName { get; private set; }
        public DateTime SubmissionDate { get; private set; }
        public string Title { get; private set; }


        public Submission (int assignmentID, int studentID, string filePath)
        {
            AssignmentID = assignmentID;
            StudentID = studentID;
            FilePath = filePath;
        }

        public Submission(int submissionID, int assignmentID, int studentID, string filePath, DateTime submissionDate)
        {
            SubmissionID = submissionID;
            AssignmentID = assignmentID;
            StudentID = studentID;
            FilePath = filePath;
            SubmissionDate = submissionDate;
        }
    }
}
