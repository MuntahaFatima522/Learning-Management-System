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

namespace DbFinal.UI
{
    public partial class TF4M4 : Form
    {
        public TF4M4()
        {
            InitializeComponent();
            LoadCourseIDs();
            LoadExamTypes();
        }
        private void label4_Click(object sender, EventArgs e)
        {
            TF4M1 other = new TF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            TF4M2 other = new TF4M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            TF4M3 other = new TF4M3();
            this.Hide();
            other.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            TF4M4 other = new TF4M4();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            TF4M5 other = new TF4M5();
            this.Hide();
            other.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TeacherMenu other = new TeacherMenu();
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
        private void LoadCourseIDs()
        {
            try
            {
                DataTable dt = Course_Teacher_CRUD.GetAssignedCoursesForTeacher(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "CourseName";
                    comboBox1.ValueMember = "CourseID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Course IDs: " + ex.Message);
            }

        }
        private void LoadExamTypes()
        {
            try
            {
                DataTable dt = Lookup_CRUD.getExamType();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "Description";
                    comboBox2.ValueMember = "lookup_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exam types: " + ex.Message);
            }

        }
       private void LoadData(int courseID,int ExamTypeID)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable resultTable=Exam_Result_CRUD.GetResults(courseID, ExamTypeID);

            dataGridView1.DataSource = resultTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_type_id = Convert.ToInt32(comboBox2.SelectedValue);
            LoadData(course_id, exam_type_id);

        }
       
       
    }
}
