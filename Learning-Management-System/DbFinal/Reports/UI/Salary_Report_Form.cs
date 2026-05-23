using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.DL;
using Microsoft.Reporting.WinForms;

namespace DbFinal.Reports.UI
{
    public partial class Salary_Report_Form : Form
    {
        public Salary_Report_Form(int PaymentId)
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            Salary_Report_Form_Load(null, null, PaymentId);
        }

        private void Salary_Report_Form_Load(object sender, EventArgs e,int paymentId)
        {
            var slipList = Teacher_Payment_CRUD.GetSalarySlipRows(LoggedInUser.userID, paymentId);

            if (slipList == null)
            {
                MessageBox.Show("No data found.");
                return;
            }

            var slip = slipList.FirstOrDefault();
            if (slip != null)
            {
                List<ReportParameter> reportParameters = new List<ReportParameter>
        {
            new ReportParameter("TeacherName", slip.TeacherName),
            new ReportParameter("PayedBy", slip.PayedBy),
            new ReportParameter("Amount", slip.Amount.ToString()),
            new ReportParameter("PaymentDate", slip.PaymentDate.ToString("yyyy-MM-dd")),
            new ReportParameter("CourseName", slip.CourseName)
        };

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource rds = new ReportDataSource("DataSet1", slipList);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.LocalReport.SetParameters(reportParameters);
                reportViewer1.RefreshReport();
            }
        }

    }
}

