using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbFinal.BL
{
    internal class Certificate
    {
        public int CertificateID { get; private set; }
        public int StudentID { get; private set; }
        public int CourseID { get; private set; }
        public DateTime DateIssued { get; private set; }
        public string Grade { get; private set; }
        public string IssuedBy { get; private set; }
        public string CertificateStatus { get; private set; }
        public string CourseName { get; private set; }
    }
}
