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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class AF2M3 : Form
    {
        public AF2M3()
        {
            InitializeComponent();
            LoadCourseIDs();
            LoadTeacherIDs();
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
        private void label6_Click(object sender, EventArgs e)
        {
            AF2M4 other = new AF2M4();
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
            if (Course_Teacher_CRUD.IsCourseAssignedToTeacher(course_id, teacher_id))
            {
                MessageBox.Show("This course is already assigned to the selected teacher.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearFields();
                return;
            }
            Course_Teacher ct = new Course_Teacher(course_id, teacher_id);
            Course_Teacher_CRUD.AddCourseTeacher(ct);

            MessageBox.Show("Course has been assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                DataTable dt = Course_CRUD.GetCoursesID();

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
            finally
            {
                comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            }
        }
        private void LoadTeacherIDs()
        {
            try
            {
                DataTable dt = User_CRUD.GetTeacherID();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = null;
                   
                    comboBox2.DisplayMember = "FullName";
                    comboBox2.ValueMember = "UserID";
                    comboBox2.DataSource = dt;

                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Teacher IDs: " + ex.Message);
            }
            finally
            {
                comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox1.SelectedIndex == -1) || (comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int))
            {
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);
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
