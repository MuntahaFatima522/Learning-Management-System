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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class StF2M1 : Form
    {
        public StF2M1()
        {
            InitializeComponent();
            LoadCourseIDs();
            LoadEnrolledCourseIDs();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            StF2M1 other = new StF2M1();
            this.Hide();
            other.ShowDialog();
        }
        private void label1_Click(object sender, EventArgs e)
        {
            StF2M2 other = new StF2M2();
            this.Hide();
            other.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF2M3 other = new StF2M3();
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
        private void LoadCourseIDs()
        {
            try
            {
                DataTable dt = Course_Teacher_CRUD.GetCoursesWithTeachers();


                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    dt.Columns.Add("DisplayText", typeof(string), "CourseName + ' - ' + TeacherName");
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "CourseID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }
        private void LoadEnrolledCourseIDs()
        {
            try
            {
                DataTable dt = Enrollment_CRUD.GetStudentCourse(LoggedInUser.userID);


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
                MessageBox.Show("Error loading enrolled courses: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            int student_id=LoggedInUser.userID;
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (Enrollment_CRUD.IsAlreadyEnrolled(student_id, course_id))
            {
                MessageBox.Show("You are already enrolled in this course!", "Duplicate Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Enrollment er = new Enrollment(student_id, course_id);
            Enrollment_CRUD.AddEnrollment(er);
            MessageBox.Show("You are enrolled in course successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            comboBox1.SelectedIndex = -1;
            LoadCourseIDs();
            LoadEnrolledCourseIDs();
            ClearFields();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int student_id = LoggedInUser.userID;
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int course_id = Convert.ToInt32(comboBox2.SelectedValue);

            Enrollment er = new Enrollment(student_id, course_id);
           
            DialogResult result = MessageBox.Show($"Are you sure you want to delete your enrollment?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Enrollment_CRUD.DeleteEnrollment(student_id, course_id);
                MessageBox.Show("Enrollment deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            comboBox2.SelectedIndex = -1;
            LoadCourseIDs();
            LoadEnrolledCourseIDs();
            ClearFields();
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

    }
}
