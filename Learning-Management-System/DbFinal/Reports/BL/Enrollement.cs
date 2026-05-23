using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;

namespace DbFinal.Reports.BL
{
    internal class Enrollement
    {
        public string CourseName { get; set; }
        public int RegNo { get; set; }
        public string StudentName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Email { get; set; }

        public string Phone { get; set; }
        public string Address {  get; set; }

    }
}
