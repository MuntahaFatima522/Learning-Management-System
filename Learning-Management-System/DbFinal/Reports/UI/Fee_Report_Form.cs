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
    public partial class Fee_Report_Form : Form
    {
        public Fee_Report_Form()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Fee_Report_Formcs_Load(object sender, EventArgs e)
        {
            var dt = Payment_CRUD.FeeForReport();

            var rds = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dt);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);


            this.reportViewer1.RefreshReport();
        }
    }
}
