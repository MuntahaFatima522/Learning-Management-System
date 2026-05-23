using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.Reports.BL
{
    internal class Fee
    {
        public int RegNo { get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public Decimal Amount { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime PaymentDate{ get; set; }
        public string PaymentStatus { get; set; }


    }
}
