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
    public partial class Certificate_Form : Form
    {
        public Certificate_Form(int CertificateId)
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            Certificate_Form_Load(null, null, CertificateId);
        }

        private void Certificate_Form_Load(object sender, EventArgs e, int CertificateId)
        {

            var certificateList = Certificate_CRUD.GetCertificateReportRows(LoggedInUser.userID, CertificateId);

            if (certificateList == null || certificateList.Count == 0)
            {
                MessageBox.Show("No data found.");
                return;
            }

            var certificate = certificateList.FirstOrDefault();
            if (certificate != null)
            {
                List<ReportParameter> reportParameters = new List<ReportParameter>
                {
                    new ReportParameter("StudentName", certificate.StudentName),
                    new ReportParameter("CourseName", certificate.CourseName),
                    new ReportParameter("IssuedDate", certificate.IssuedDate.ToString("yyyy-MM-dd")),
                    new ReportParameter("IssuedBy", certificate.IssuedBy),
                    new ReportParameter("Grade", certificate.Grade.ToString())
                };

                reportViewer1.LocalReport.SetParameters(reportParameters);

                ReportDataSource rds = new ReportDataSource("DataSet1", certificateList);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.RefreshReport();
            }
        }
    }
}
