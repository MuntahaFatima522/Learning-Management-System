using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.Reports.BL
{
    internal class Attendance
    {
        public int RegNo {  get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public DateTime AttendanceDate {  get; set; }
        public string Status {  get; set; }
    }
}
