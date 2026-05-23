using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Teacher_Payment
    {
        public int PaymentID { get; private set; }
        public int TeacherID { get; private set; }
        public int CourseID { get; private set; }
        public decimal PaymentAmount { get; private set; }
        public DateTime PaymentDate { get; private set; }
        public int PaymentStatusID { get; private set; }
        public string PaymentStatus { get; private set; }
        public Teacher_Payment() { }    
        public Teacher_Payment(int teacherID, decimal paymentAmount, DateTime paymentDate, int paymentStatus)
        {
          
            TeacherID = teacherID;
            PaymentAmount = paymentAmount;
            PaymentDate = paymentDate;
            PaymentStatusID = paymentStatus;
        }
        public Teacher_Payment(int paymentID,int teacherID, decimal paymentAmount, DateTime paymentDate, int paymentStatus)
        {
            PaymentID = paymentID;
            TeacherID = teacherID;
            PaymentAmount = paymentAmount;
            PaymentDate = paymentDate;
            PaymentStatusID = paymentStatus;
        }
    }
}
