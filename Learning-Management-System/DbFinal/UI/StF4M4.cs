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
using DbFinal.Reports.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class StF4M4 : Form
    {
        public StF4M4()
        {
            InitializeComponent();
            LoadCourses();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            StudentMenu other = new StudentMenu();
            this.Hide();
            other.ShowDialog();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
            StF4M1 other = new StF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF4M2 other = new StF4M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF4M3 other = new StF4M3();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF4M4 other = new StF4M4();
            this.Hide();
            other.ShowDialog();
        }
        private void LoadCourses()
        {
            try
            {
                DataTable dt = Course_CRUD.GetCoursesForResults(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {


                    comboBox1.DisplayMember = "CourseName";
                    comboBox1.ValueMember = "CourseID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignments: " + ex.Message);
            }
        }





        private void LoadData(int courseID)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;


            DataTable userTable = Exam_Result_CRUD.GetExamsResultOnly(LoggedInUser.userID, courseID);

            dataGridView1.DataSource = userTable;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a Course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int courseID = Convert.ToInt32(comboBox1.SelectedValue);
            LoadData(courseID);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id to print result");
                return;
            }

            int CourseId = Convert.ToInt32(comboBox1.SelectedValue);
            Student_Result_Report_Form otherMenu = new Student_Result_Report_Form(CourseId);
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        
    }
}
