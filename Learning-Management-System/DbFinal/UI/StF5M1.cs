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
using DbFinal.BL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class StF5M1 : Form
    {
        public StF5M1()
        {
            InitializeComponent();
            LoadCourseIDs(LoggedInUser.userID);
        }
        private void label3_Click(object sender, EventArgs e)
        {
            StF5M1 other = new StF5M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF5M2 other = new StF5M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF5M3 other = new StF5M3();
            this.Hide();
            other.ShowDialog();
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
        private void LoadCourseIDs(int studentId)
        {
            try
            {
                DataTable dt = Enrollment_CRUD.GetEnrolledCourseIDs(studentId);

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
        private void button3_Click(object sender, EventArgs e)
        {
            int student_id=LoggedInUser.userID;
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (Attendance_CRUD.IsAlreadyAttended(student_id, course_id, DateTime.Now))
            {
                MessageBox.Show("Your have already requested today to attend this lecture..!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Attendance a=new Attendance(student_id, course_id);
            Attendance_CRUD.AddAttendance(a);
            MessageBox.Show("Your request to attend the lecture is submitted to teacher..!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
