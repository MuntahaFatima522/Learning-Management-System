using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using DbFinal.BL;
using DbFinal.DL;

namespace DbFinal.UI
{
    public partial class TF4M1 : Form
    {
        public TF4M1()
        {
            InitializeComponent();
            LoadCourseIDs();
            LoadExamTypes();
            LoadExamIDs();
            ClearFields();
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

        private void LoadExamTypes()
        {
            try
            {
                DataTable dt = Lookup_CRUD.getExamType();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox3.DataSource = null;
                    comboBox3.DisplayMember = "Description";
                    comboBox3.ValueMember = "lookup_id";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exam types: " + ex.Message);
            }

        }
        private void LoadExamIDs()
        {
            try
            {
                DataTable dt = Exam_CRUD.GetExamsByTeacher(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    dt.Columns.Add("DisplayText", typeof(string), "ExamID + ' - ' + Title");
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "ExamID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Exam IDs: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                MessageBox.Show("You cannot add a new exam while an existing exam is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please select an exam type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_type_id = Convert.ToInt32(comboBox3.SelectedValue);

            string title=textBox1.Text;

            string description=textBox2.Text;

            DateTime date=dateTimePicker1.Value;

            int? duration_minutes = null;

            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                if (!int.TryParse(textBox3.Text, out int parsedDuration) ||
                    parsedDuration <= 15 ||
                    parsedDuration > 120)
                {
                    MessageBox.Show("Invalid Duration Minutes! Maximum time of an exam can only be 2 hours (120 minutes) and minimum time can only be 15 minutes.",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox3.Focus();
                    return;
                }

                duration_minutes = parsedDuration;
            }

            if (Exam_CRUD.IsExamScheduledOnDate(date))
            {
                MessageBox.Show("An exam is already scheduled on this date.", "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Exam ex = new Exam(course_id, exam_type_id, title, description, date, duration_minutes);
            ICRUD<Exam> exam_crud = new Exam_CRUD();
            exam_crud.Add(ex);
            MessageBox.Show("Exam created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadExamIDs();
            ClearFields();

        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox1.Clear();
            textBox2.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBox3.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_type_id = Convert.ToInt32(comboBox3.SelectedValue);

            string title = textBox1.Text;

            string description = textBox2.Text;

            DateTime date = dateTimePicker1.Value;

            int? duration_minutes = null;

            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                if (!int.TryParse(textBox3.Text, out int parsedDuration) ||
                    parsedDuration <= 15 ||
                    parsedDuration > 120)
                {
                    MessageBox.Show("Invalid Duration Minutes! Maximum time of an exam can only be 2 hours (120 minutes) and minimum time can only be 15 minutes.",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox3.Focus();
                    return;
                }

                duration_minutes = parsedDuration;
            }

            if (Exam_CRUD.IsExamScheduledOnDate(date,exam_id))
            {
                MessageBox.Show("An exam is already scheduled on this date.", "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Exam ex = new Exam(exam_id,course_id, exam_type_id, title, description, date, duration_minutes);
            ICRUD<Exam> exam_crud = new Exam_CRUD();
            exam_crud.Update(ex);
            MessageBox.Show("Exam updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadExamIDs();
            ClearFields();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_id = Convert.ToInt32(comboBox1.SelectedValue);

            DialogResult result = MessageBox.Show($"Are you sure you want to delete exam ID {exam_id}?",
                                               "Confirm Deletion",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<Exam> exam_crud = new Exam_CRUD();
                exam_crud.Delete(exam_id);
                MessageBox.Show("Exam deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboBox1.SelectedIndex = -1;
                LoadExamIDs();
            }
            LoadExamIDs();
            ClearFields();
        }
        private void LoadExamData(int examID)
        {
            DataRow examData = Exam_CRUD.GetExamByID(examID);

            if (examData != null)
            {
                comboBox2.SelectedValue = Convert.ToInt32(examData["CourseID"]);
                comboBox3.SelectedValue = Convert.ToInt32(examData["ExamTypeID"]);
                textBox1.Text = examData["Title"].ToString();
                textBox2.Text = examData["Description"].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(examData["Date"]);

                textBox3.Text = examData["DurationMinutes"] != DBNull.Value
                                ? examData["DurationMinutes"].ToString()
                                : string.Empty;
            }
            else
            {
                MessageBox.Show("Exam not found.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox1.SelectedIndex == -1) || (comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int))
            {
                return;
            }

            int exam_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadExamData(exam_id);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
