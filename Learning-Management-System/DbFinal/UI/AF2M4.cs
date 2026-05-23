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

namespace DbFinal.UI
{
    public partial class AF2M4 : Form
    {
        public AF2M4()
        {
            InitializeComponent();
            LoadCourseIDs();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF2M1 other = new AF2M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF2M2 other = new AF2M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AF2M3 other = new AF2M3();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            AF2M5 other = new AF2M5();
            this.Hide();
            other.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminMenu other = new AdminMenu();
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

        private void label6_Click(object sender, EventArgs e)
        {
            AF2M4 other = new AF2M4();
            this.Hide();
            other.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a teacher_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int teacher_id = Convert.ToInt32(comboBox2.SelectedValue);
            DialogResult result = MessageBox.Show($"Are you sure you want to unassign course?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Course_Teacher ct = new Course_Teacher(course_id, teacher_id);
                Course_Teacher_CRUD.DeleteCourseTeacher(course_id, teacher_id);
                MessageBox.Show("Course unassigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            LoadCourseIDs();
            ClearFields();
        }
        private void ClearFields()
        {

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }
        private void LoadCourseIDs()
        {
            try
            {
                DataTable dt = Course_Teacher_CRUD.GetCoursesID();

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
        private void LoadTeacherIDs(int courseID)
        {
            try
            {
                DataTable dt = Course_Teacher_CRUD.GetCourseTeachers(courseID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "TeacherName";
                    comboBox2.ValueMember = "TeacherID";
                    comboBox2.DataSource = dt;

                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Teacher IDs: " + ex.Message);
            }
            
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox1.SelectedIndex == -1) || (comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int))
            {
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadTeacherIDs(course_id);
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox2.SelectedIndex == -1) || (comboBox2.SelectedValue == null) || !(comboBox2.SelectedValue is int))
            {

                return;
            }

            int teacher_id = Convert.ToInt32(comboBox2.SelectedValue);

        }
    }
}
