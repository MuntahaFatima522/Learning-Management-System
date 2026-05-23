using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.Reports.BL
{
    internal class Salary
    {
      
            public string TeacherName { get; set; }
            public string PayedBy { get; set; }
            public decimal Amount { get; set; }
            public DateTime PaymentDate { get; set; }
            public string CourseName { get; set; }

    }
}
