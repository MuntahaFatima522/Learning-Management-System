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
    public partial class StF8M1 : Form
    {
        public StF8M1()
        {
            InitializeComponent();
            LoadTeacherIDs();
            LoadRatings();
        }
        private void label7_Click(object sender, EventArgs e)
        {
            StF8M1 other = new StF8M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF8M2 other = new StF8M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF8M3 other = new StF8M3();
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
        private void LoadTeacherIDs()
        {
            try
            {
                DataTable dt = Course_Teacher_CRUD.GetTeachersForLoggedInStudent(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "teacher_name";
                    comboBox1.ValueMember = "TeacherID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Teacher IDs: " + ex.Message);
            }
           
        }
        private void LoadRatings()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("rating_value", typeof(int));
                dt.Columns.Add("rating_display", typeof(string));

                for (int i = 1; i <= 5; i++)
                {
                    dt.Rows.Add(i, new string('★', i));
                }

                if (dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "rating_display";
                    comboBox2.ValueMember = "rating_value";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Ratings: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            int student_id=LoggedInUser.userID;
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a  teacher_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int teacher_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (Student_Review_CRUD.HasAlreadyReviewed(student_id, teacher_id))
            {
                MessageBox.Show("You have already reviewed this teacher.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a  rating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int rating = Convert.ToInt32(comboBox2.SelectedValue);

            string review_text=textBox2.Text;
           
            Student_Review sr=new Student_Review(student_id, teacher_id, rating,review_text);
            Student_Review_CRUD.AddReview(sr);
            MessageBox.Show("Review has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1; 
            comboBox2.SelectedIndex = -1; 
            textBox2.Clear();            
        }
    }
}
