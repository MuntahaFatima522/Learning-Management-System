using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class payments
    {
        public int StudentID { get; set; } 
        public int TeacherID { get; set; }
        public decimal PaymentAmount { get; set; } 
        public DateTime PaymentDate { get; set; } 
        public string  Status { get; set; } // Payment status (Pending or Completed)
    }
}
