using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.Reports.BL
{
    internal class FeeChallan
    {
        public int ChallanNumber { get; set; }
        public int RegNumber { get; set; }
        public string StudentName { get; set; }
        public DateTime DueDate { get; set; }
        public string CourseName { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalAmount { get; set; }

        public FeeChallan(int challanNumber, int regNumber, string studentName, DateTime dueDate, string courseName, decimal amount, decimal totalAmount)
        {
            ChallanNumber = challanNumber;
            RegNumber = regNumber;
            StudentName = studentName;
            DueDate = dueDate;
            CourseName = courseName;
            Amount = amount;
            TotalAmount = totalAmount;
        }
        public FeeChallan() { }
    }
}
