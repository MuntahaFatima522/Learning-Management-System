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
    public partial class TF4M2 : Form
    {
        public TF4M2()
        {
            InitializeComponent();
            LoadCourseIDs();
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
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "CourseName";
                    comboBox2.ValueMember = "CourseID";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Course IDs: " + ex.Message);
            }

        }
        private void LoadExamTitle(int courseId)
        {
            try
            {
                DataTable dt = Exam_CRUD.LoadExamsTitles(courseId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox3.DataSource = null;
                    comboBox3.DisplayMember = "Title";
                    comboBox3.ValueMember = "ExamID";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Exam IDs: " + ex.Message);
            }

        }
        private void LoadStudent(int courseID,int examId)
        {
            try
            {

                DataTable dt = Exam_Attendance_CRUD.GetAbsentAttendance(LoggedInUser.userID,courseID,examId);
                comboBox1.DataSource = null;
                if (dt != null && dt.Rows.Count > 0)
                {

                    comboBox1.DisplayMember = "StudentName";
                    comboBox1.ValueMember = "ExamAttendanceID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a student to mark as present");
                return;
            }

            int attendanceId = Convert.ToInt32(comboBox1.SelectedValue);
            Exam_Attendance_CRUD.MarkAttendanceAsPresent(attendanceId);
            MessageBox.Show("Attendance marked as present");
            button5_Click(sender, e);
            comboBox1.SelectedIndex = -1;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null)
            {
                int courseId= Convert.ToInt32(comboBox2.SelectedValue);
                LoadExamTitle(courseId);
            }
        }

        private void LoadData(int courseId,int examId)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable ExamAttendanceTable = Exam_Attendance_CRUD.GetAllAttendance(LoggedInUser.userID,courseId,examId);

            dataGridView1.DataSource = ExamAttendanceTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a course");
                return;
            }

            int courseId = Convert.ToInt32(comboBox2.SelectedValue);
            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam title");
                return;
            }

            int examId = Convert.ToInt32(comboBox3.SelectedValue);
            LoadData(courseId, examId);
            LoadStudent(courseId, examId);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedValue != null && comboBox2.SelectedValue != null)
            {
                int courseId = Convert.ToInt32(comboBox2.SelectedValue);
                int examId = Convert.ToInt32(comboBox3.SelectedValue);

                LoadStudent(courseId, examId);
            }
        }
    }
}
