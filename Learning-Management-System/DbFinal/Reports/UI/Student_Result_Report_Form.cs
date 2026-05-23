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
using Microsoft.Reporting.WinForms;
using DbFinal.DL;

namespace DbFinal.Reports.UI
{
    public partial class Student_Result_Report_Form : Form
    {
        public Student_Result_Report_Form(int course_id)
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            Student_Result_Report_Form_Load(null,null,course_id);
        }

        private void Student_Result_Report_Form_Load(object sender, EventArgs e, int course_id)
        {
            var resultList = Exam_Result_CRUD.GetStudentResults(LoggedInUser.userID, course_id);

            if (resultList == null || resultList.Count == 0)
            {
                MessageBox.Show("No data found.");
                return;
            }

            var first = resultList.FirstOrDefault();
            if (first != null)
            {
                List<ReportParameter> parameters = new List<ReportParameter>
        {
            new ReportParameter("StudentName", first.StudentName),
            new ReportParameter("CourseName", first.CourseName)
        };

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource rds = new ReportDataSource("DataSet1", resultList);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.LocalReport.SetParameters(parameters);
                reportViewer1.RefreshReport();
            }
        }
    }
}
