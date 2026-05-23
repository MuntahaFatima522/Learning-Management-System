using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.DL;

namespace DbFinal.Reports.UI
{
    public partial class Enrollment_Report_Form : Form
    {
        public Enrollment_Report_Form()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Enrollment_Report_Form_Load(object sender, EventArgs e)
        {
            var dt = Enrollment_CRUD.GetAllEnrolledStudentsForReport();

            var rds = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dt);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);

            this.reportViewer1.RefreshReport();
        }
    }
}
