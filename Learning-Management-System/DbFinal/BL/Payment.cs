using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Payment
    {
        public int PaymentID { get; private set; }
        public int StudentID { get; private set; }
        public int CourseID { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PaymentDate { get; private set; }
        public int PaymentStatusID { get; private set; }

    }
}
