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
    public partial class User_Report_Form : Form
    {
        public User_Report_Form()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void User_Report_From_Load(object sender, EventArgs e)
        {
            var dt = User_CRUD.DisplayAllUserReport();

            var rds = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dt); 
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);

            this.reportViewer1.RefreshReport();
        }
    }
}
