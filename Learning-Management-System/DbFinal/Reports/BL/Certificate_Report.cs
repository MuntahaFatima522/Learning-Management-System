using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.Reports.BL
{
    internal class Certificate_Report
    {
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public string Grade { get; set; }
        public string IssuedBy { get; set; }
        public DateTime IssuedDate { get; set; }
    }
}
