using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Course
    {
        public int CourseID { get; private set; }
        public string CourseName { get; private set; }
        public string Description { get; private set; }
        public int Credits { get; private set; }
        public decimal Fee { get; private set; }
        public Course() { } 

        public Course(int courseID, string courseName, string description, int credits, decimal fee)
        {
            CourseID = courseID;
            CourseName = courseName;
            Description = description;
            Credits = credits;
            Fee = fee;
        }

        public Course(string courseName, string description, int credits, decimal fee)
        {
            CourseName = courseName;
            Description = description;
            Credits = credits;
            Fee = fee;
        }
    }
}
