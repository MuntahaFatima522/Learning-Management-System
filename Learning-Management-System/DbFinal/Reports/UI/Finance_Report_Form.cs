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
using Microsoft.Reporting.WinForms;

namespace DbFinal.Reports.UI
{
    public partial class Finance_Report_Form : Form
    {
        public Finance_Report_Form()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Finance_Report_Form_Load(object sender, EventArgs e)
        {

            DataTable incomeDT = Payment_CRUD.GetIncomeData();
            DataTable expenseDT = Teacher_Payment_CRUD.GetExpenseData();
            DataTable profitLossDT = Payment_CRUD.GetProfitLossData();

            ReportDataSource incomeSource = new ReportDataSource("DataSet1", incomeDT);
            ReportDataSource expenseSource = new ReportDataSource("DataSet2", expenseDT);
            ReportDataSource profitLossSource = new ReportDataSource("DataSet3", profitLossDT);

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(incomeSource);
            reportViewer1.LocalReport.DataSources.Add(expenseSource);
            reportViewer1.LocalReport.DataSources.Add(profitLossSource);


            reportViewer1.RefreshReport();
        }
    }
}
