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
    public partial class TF5M1 : Form
    {
        public TF5M1()
        {
            InitializeComponent();
            LoadCourseIDs();
            isFormLoaded = true;
        }
        private bool isFormLoaded = false;

        private void label3_Click(object sender, EventArgs e)
        {
            TF5M1 other = new TF5M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            TF5M2 other = new TF5M2();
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
        private void LoadStudent(int courseId,DateTime date)
        {
            try
            {
                if(comboBox3.SelectedIndex==-1)
                {
                    return;
                }
                DataTable dt = Attendance_CRUD.GetAllAbsentAttendance(LoggedInUser.userID,courseId,date);

                comboBox1.DataSource = null;
                if (dt != null && dt.Rows.Count > 0)
                {

                    comboBox1.DisplayMember = "StudentName";
                    comboBox1.ValueMember = "AttendanceID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance: " + ex.Message);
            }
        }
        private void LoadDate(int courseId)
        {
            try
            {
                DataTable dt = Attendance_CRUD.GetDatesForCourse(LoggedInUser.userID,courseId);

                if (dt != null && dt.Rows.Count > 0)
                {

                    comboBox3.DisplayMember = "Date";
                    comboBox3.ValueMember = "Date";
                    comboBox3.DataSource = dt;

                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dates: " + ex.Message);
            }
        }
        private void LoadData(int courseId,DateTime date)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable attendanceTable = Attendance_CRUD.GetAllAttendance(LoggedInUser.userID,courseId,date);

            dataGridView1.DataSource = attendanceTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a student to mark as present");
                return;
            }

            int attendanceId = Convert.ToInt32(comboBox1.SelectedValue);
            Attendance_CRUD.MarkAttendanceAsPresent(attendanceId);
            MessageBox.Show("Attendance marked as present");
            comboBox1.SelectedIndex = -1;
            button5_Click(sender, e);   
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
                MessageBox.Show("Please select date");
                return;
            }
            DateTime date = DateTime.Parse(comboBox3.SelectedValue.ToString());
            LoadData(courseId, date);
            LoadStudent(courseId, date);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded || comboBox2.SelectedValue == null)
                return;

            int courseId = Convert.ToInt32(comboBox2.SelectedValue);
            LoadDate(courseId);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded || comboBox3.SelectedValue == null || comboBox2.SelectedValue == null)
                return;

            int courseId = Convert.ToInt32(comboBox2.SelectedValue);
            DateTime date = DateTime.Parse(comboBox3.SelectedValue.ToString());
            LoadStudent(courseId, date);
        }
    }
}
