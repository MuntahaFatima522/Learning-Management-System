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
using DbFinal.Reports.BL;
using Microsoft.Reporting.WinForms;
using static DbFinal.Reports.BL.FeeChallan;

namespace DbFinal.Reports.UI
{
    public partial class FeeChallan_Form : Form
    {
        public FeeChallan_Form(int PaymentId)
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            FeeChallan_Form_Load(null, null, PaymentId);
        }

        private void FeeChallan_Form_Load(object sender, EventArgs e, int PaymentId)
        {
            var challanList = Payment_CRUD.GetChallanReportRows(LoggedInUser.userID, PaymentId);

            if (challanList == null || challanList.Count == 0)
            {
                MessageBox.Show("No data found.");
                return;
            }

            var challan = challanList.FirstOrDefault();
            if (challan != null)
            {
                List<ReportParameter> reportParameters = new List<ReportParameter>
                {
                    new ReportParameter("ChallanNumber", challan.ChallanNumber.ToString()),
                    new ReportParameter("StudentName", challan.StudentName),
                    new ReportParameter("DueDate", challan.DueDate.ToString("yyyy-MM-dd")),
                    new ReportParameter("TotalAmount", challan.TotalAmount.ToString()),
                    new ReportParameter("RegNumber", challan.RegNumber.ToString())
                };

                reportViewer1.LocalReport.SetParameters(reportParameters);

                ReportDataSource rds = new ReportDataSource("DataSet1", challanList);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.RefreshReport();
            }
        }
    }
}
