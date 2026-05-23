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
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class AF2M1 : Form
    {
        public AF2M1()
        {
            InitializeComponent();
            textBox1.Enabled = true;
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

        private void label11_Click(object sender, EventArgs e)
        {
            AF2M3 other = new AF2M3();
            this.Hide();
            other.ShowDialog();
        }
        private void label4_Click(object sender, EventArgs e)
        {
            AF2M4 other = new AF2M4();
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
        private void LoadCourseIDs()
        {
            try
            {
                DataTable dt = Course_CRUD.GetCoursesID();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "CourseID";
                    comboBox1.ValueMember = "CourseID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Course IDs: " + ex.Message);
            }
            finally
            {
                comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged; 
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                MessageBox.Show("You cannot add a new course while an existing course is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearFields();
                return;
            }
            string courseName = textBox1.Text;

            if (Course_CRUD.IsCourseNameExists(courseName))
            {
                MessageBox.Show("Course name already exists! Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }


            string description = textBox2.Text;

           
            if (!int.TryParse(textBox3.Text, out int credits) || credits <= 0 ||credits>6)
            {
                MessageBox.Show("Invalid number of credits! Please enter a positive integer between 1 and 6.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }


            if (!decimal.TryParse(textBox4.Text, out decimal fee) || fee <= 1500)
            {
                MessageBox.Show("Invalid Fee Amount! Please enter a valid number Also remember that fee must be greater than equal to 1500.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            Course course = new Course(courseName,description, credits, fee);
            if (Course_CRUD.IsCourseAlreadyEntered(course))
            {
                MessageBox.Show("This course already exists in the database!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ICRUD<Course> course_crud = new Course_CRUD();
            course_crud.Add(course);

            MessageBox.Show("Course has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCourseIDs();
            ClearFields();
        }

        

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            string courseName = textBox1.Text;

            string description = textBox2.Text;

            if (!int.TryParse(textBox3.Text, out int credits) || credits <= 0 || credits > 6)
            {
                MessageBox.Show("Invalid number of credits! Please enter a positive integer between 1 and 6.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }


            if (!decimal.TryParse(textBox4.Text, out decimal fee) || fee <= 0)
            {
                MessageBox.Show("Invalid Fee Amount! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            Course course = new Course(course_id,courseName, description, credits, fee);
            if (Course_CRUD.IsCourseAlreadyEntered(course))
            {
                MessageBox.Show("This course already exists in the database! Update it if you want", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ICRUD<Course> course_crud = new Course_CRUD();
            course_crud.Update(course);

            MessageBox.Show("Course has been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCourseIDs();
            ClearFields();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            DialogResult result = MessageBox.Show($"Are you sure you want to delete course ID {course_id}?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<Course> course_crud = new Course_CRUD();
                course_crud.Delete(course_id);
                MessageBox.Show("Course deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
           
            LoadCourseIDs();
            ClearFields();
        }
        private void LoadCourseData(int courseID)
        {
            DataRow courseData = Course_CRUD.GetCourseByID(courseID);

            if (courseData != null)
            {
                textBox1.Text = courseData["CourseName"].ToString();
                textBox2.Text = courseData["Description"].ToString();
                textBox3.Text = courseData["Credits"].ToString();
                textBox4.Text = courseData["Fee"].ToString();
            }
            else
            {
                MessageBox.Show("Course not found.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ( ( comboBox1.SelectedIndex == -1) ||( comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int ))
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox1.Enabled=true;
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadCourseData(course_id);
            textBox1.Enabled = false;
        }
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Enabled = true;
            comboBox1.SelectedIndex = -1;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
