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
    public partial class StF7M1 : Form
    {
        public StF7M1()
        {
            InitializeComponent();
            LoadCourseIDs(LoggedInUser.userID);
            LoadPostIDs(LoggedInUser.userID);

             ClearFields();
            isFormLoaded = true;

        }

        private bool isFormLoaded = false;

        private void label2_Click(object sender, EventArgs e)
        {
            StF7M1 other = new StF7M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF7M2 other = new StF7M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            StF7M3 other = new StF7M3();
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
        private void LoadTeachers(int courseId)
        {
            try
            {
                DataTable dt = User_CRUD.GetTeachersForEnrolledCourses(LoggedInUser.userID, courseId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox3.DataSource = null;
                    comboBox3.DisplayMember = "TeacherName";
                    comboBox3.ValueMember = "TeacherID";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers: " + ex.Message);
            }

        }
        private void LoadParentPostIDs(int teacherId, int courseID, int? excludePostID = null)
        {
            try
            {
                DataTable dt = Discussion_Forum_CRUD.GetParentPostsByStudent(teacherId, courseID);

                if (dt == null)
                    dt = new DataTable();

                if (dt.Columns.Count == 0)
                {
                    dt.Columns.Add("PostID", typeof(int));
                    dt.Columns.Add("PostContent", typeof(string));
                }

                if (excludePostID.HasValue)
                {
                    var filteredRows = dt.AsEnumerable()
                                         .Where(row => Convert.ToInt32(row["PostID"]) != excludePostID.Value);

                    if (filteredRows.Any())
                    {
                        dt = filteredRows.CopyToDataTable();
                    }
                    else
                    {
                        dt = dt.Clone();
                    }
                }

                DataRow noneRow = dt.NewRow();
                noneRow["PostID"] = DBNull.Value;
                noneRow["PostContent"] = "None (no parent)";
                dt.Rows.InsertAt(noneRow, 0);

                comboBox5.DataSource = null;
                comboBox5.DisplayMember = "PostContent";
                comboBox5.ValueMember = "PostID";
                comboBox5.DataSource = dt;
                comboBox5.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading parent post IDs: " + ex.Message);
            }
        }


        private void LoadPostIDs(int studentId)
        {
            try
            {
                DataTable dt = Discussion_Forum_CRUD.GetPostsByStudent(studentId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    dt.Columns.Add("DisplayText", typeof(string), "PostID + ' - ' + PostContent");
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "PostID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Post IDs: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                MessageBox.Show("You cannot add a new post while an existing post is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearFields();
                return; 
            }
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a teacher_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int receiver_id = Convert.ToInt32(comboBox3.SelectedValue);
            int sender_id = LoggedInUser.userID;

            
            int post_type_id = 7;



            object selectedValue = comboBox5.SelectedValue;
            int? parent_post_id = selectedValue == null || selectedValue == DBNull.Value ? (int?)null : Convert.ToInt32(selectedValue);
            string post_content = textBox1.Text;
            if (string.IsNullOrWhiteSpace(post_content))
            {
                MessageBox.Show("Post content cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Discussion_Forum df = new Discussion_Forum(course_id, sender_id, receiver_id,post_type_id, parent_post_id, post_content);
            ICRUD<Discussion_Forum> df_crud = new Discussion_Forum_CRUD();
            df_crud.Add(df);
            MessageBox.Show("Posted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadPostIDs(LoggedInUser.userID);
            ClearFields();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a post_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int post_id = Convert.ToInt32(comboBox1.SelectedValue);

            DialogResult result = MessageBox.Show($"Are you sure you want to delete post ID {post_id}?",
                                               "Confirm Deletion",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<Discussion_Forum> df_crud = new Discussion_Forum_CRUD();
                df_crud.Delete(post_id);
                MessageBox.Show("Post deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboBox1.SelectedIndex = -1;
                LoadPostIDs(LoggedInUser.userID);
            }

            LoadPostIDs(LoggedInUser.userID);
            ClearFields();


        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isFormLoaded || comboBox2.SelectedValue == null || comboBox2.SelectedIndex == -1)
                return;

            int course_id = Convert.ToInt32(comboBox2.SelectedValue);
            LoadTeachers(course_id);
            LoadParentPostIDs(LoggedInUser.userID, course_id);
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.DataSource = null;

            if (comboBox5.Items.Count > 0)
            {
                comboBox5.SelectedIndex = -1; 
            }
            else
            {
                comboBox5.SelectedIndex = -1; 
            }

            textBox1.Clear();
        }

        private void LoadPostData(int postID)
        {
            DataRow postData = Discussion_Forum_CRUD.GetPostByID(postID);

            if (postData != null)
            {
                comboBox2.SelectedValue = Convert.ToInt32(postData["CourseID"]);
                comboBox3.SelectedValue = Convert.ToInt32(postData["ReceiverID"]);
                comboBox5.SelectedValue = postData["ParentPostID"] != DBNull.Value ? Convert.ToInt32(postData["ParentPostID"]) : 0;
                textBox1.Text = postData["PostContent"].ToString();
            }
            else
            {
                MessageBox.Show("Post not found.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox1.SelectedIndex == -1) || (comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int))
            {
                return;
            }

            int post_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadPostData(post_id);
            if (comboBox2.SelectedValue != null)
            {
                int course_id = Convert.ToInt32(comboBox2.SelectedValue);
                LoadParentPostIDs(LoggedInUser.userID, course_id, post_id);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a post_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int post_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a teacher_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int receiver_id = Convert.ToInt32(comboBox3.SelectedValue);
            int sender_id = LoggedInUser.userID;

           
            int post_type_id = 7;



            object selectedValue = comboBox5.SelectedValue;
            int? parent_post_id = selectedValue == null || selectedValue == DBNull.Value ? (int?)null : Convert.ToInt32(selectedValue);
            string post_content = textBox1.Text;

            if (string.IsNullOrWhiteSpace(post_content))
            {
                MessageBox.Show("Post content cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Discussion_Forum df = new Discussion_Forum(post_id,course_id, sender_id, receiver_id, post_type_id, parent_post_id, post_content,DateTime.Now);
            ICRUD<Discussion_Forum> df_crud = new Discussion_Forum_CRUD();
            df_crud.Update(df);
            MessageBox.Show("Post updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPostIDs(LoggedInUser.userID);
            ClearFields();

        }
    }
}
