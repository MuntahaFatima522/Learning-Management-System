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
    public partial class TF4M3 : Form
    {
        public TF4M3()
        {
            InitializeComponent();
            LoadCourseIDs();
            LoadExamTypes();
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
        private void LoadExamTypes()
        {
            try
            {
                DataTable dt = Lookup_CRUD.getExamType();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "Description";
                    comboBox2.ValueMember = "lookup_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exam types: " + ex.Message);
            }

        }
        private void LoadExamIDs()
        {
            if (comboBox1.SelectedIndex != -1 && comboBox2.SelectedIndex != -1)
            {
                int courseId = Convert.ToInt32(comboBox1.SelectedValue);
                int examTypeId = Convert.ToInt32(comboBox2.SelectedValue);

                try
                {
                    DataTable dt = Exam_CRUD.GetExamsByCourseAndType(courseId, examTypeId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        dt.Columns.Add("Display", typeof(string), "ExamID + ' - ' + Title");
                        comboBox3.DataSource = null;
                        comboBox3.DisplayMember = "Display";
                        comboBox3.ValueMember = "ExamID";
                        comboBox3.DataSource = dt;
                        comboBox3.SelectedIndex = -1;
                    }
                    else
                    {
                        comboBox3.DataSource = null;
                        comboBox3.Items.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading exam IDs: " + ex.Message);
                }
            }
        }
        private void LoadStudents(int examId)
        {
            try
            {
                DataTable dt = Exam_Result_CRUD.getStudentsByExamId(examId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox4.DataSource = null;
                    comboBox4.DisplayMember = "StudentName";
                    comboBox4.ValueMember = "StudentID";
                    comboBox4.DataSource = dt;
                    comboBox4.SelectedIndex = -1;
                }
                else
                {
                MessageBox.Show("No student has given this exam.", "No record", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student ids: " + ex.Message);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
          
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int course_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_type_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_id = Convert.ToInt32(comboBox3.SelectedValue);

            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select an student_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int student_id = Convert.ToInt32(comboBox4.SelectedValue);
            int total_marks=Convert.ToInt32(textBox1.Text);
            if (!int.TryParse(textBox2.Text, out int obtained_marks))
            {
                MessageBox.Show("Please enter valid numeric values for marks.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (obtained_marks < 0)
            {
                MessageBox.Show("Obtained marks cannot be less than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (obtained_marks > total_marks)
            {
                MessageBox.Show("Obtained marks cannot be greater than total marks.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string grade=textBox3.Text;

            Exam_Result er=new Exam_Result(exam_id,student_id,total_marks,obtained_marks,grade);
            Exam_Result_CRUD.UpdateExamResult(er);
            MessageBox.Show("Result updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCourseIDs();
            LoadExamTypes();
            ClearFields();  
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadExamIDs();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (!comboBox2.Focused)
                return;

            if (comboBox2.SelectedValue != null && int.TryParse(comboBox2.SelectedValue.ToString(), out int examId) && examId > 0)
            {
                int totalMarks = 0;
                string examName=Lookup_CRUD.getExamName(examId);
                switch (examId)
                {
                    case 9: 
                        totalMarks = 10;
                        break;
                    case 10:
                        totalMarks = 50;
                        break;
                    case 11:
                        totalMarks = 30;
                        break;
                    case 12: 
                        totalMarks = 40;
                        break;
                    case 13:
                        totalMarks = 15;
                        break;
                    default:
                        MessageBox.Show("Unknown Exam ID. Cannot determine total marks.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                textBox1.Text = totalMarks.ToString();
                textBox1.Enabled = false;

                MessageBox.Show($"Total marks for {examName} are {totalMarks}.",
                                "Exam Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadExamIDs();

            }
        }

        private void LoadStudentResult(int examID, int studentID)
        {
            try
            {
                DataRow result = Exam_Result_CRUD.GetResultByExamAndStudent(examID, studentID);

                if (result != null &&
      result["TotalMarks"] != DBNull.Value &&
      result["MarksObtained"] != DBNull.Value &&
      result["Grade"] != DBNull.Value)
                {
                    textBox1.Text = result["TotalMarks"].ToString();
                    textBox2.Text = result["MarksObtained"].ToString();
                    textBox3.Text = result["Grade"].ToString();
                    textBox1.Enabled = false;
                    textBox2.Enabled = true;
                    textBox3.Enabled = false;
                }
                else
                {
                    

                    MessageBox.Show("No result found for this student and exam.", "No Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Enabled = false; 
                    textBox2.Enabled = true; 
                    textBox3.Enabled = false; 

                    textBox2.Clear();
                    textBox3.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student result: " + ex.Message);
            }
        }



        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex != -1)
            {
                int examId = Convert.ToInt32(comboBox3.SelectedValue);
                LoadStudents(examId);
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (!comboBox4.Focused)
                return;
            if (comboBox3.SelectedValue != null && comboBox4.SelectedValue != null)
            {
                int examID = Convert.ToInt32(comboBox3.SelectedValue);
                int studentID = Convert.ToInt32(comboBox4.SelectedValue);
                LoadStudentResult(examID, studentID);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            textBox1.Clear();
            textBox1.Enabled=true;
            textBox2.Clear();
            textBox3.Clear();
            textBox3.Enabled=true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int obtainedMarks) &&
                int.TryParse(textBox1.Text, out int totalMarks) &&
                obtainedMarks >= 0 && obtainedMarks <= totalMarks)
            {
                double percentage = (obtainedMarks * 100.0) / totalMarks;
                string grade = CalculateGrade(percentage);
                textBox3.Text = grade;
                textBox3.Enabled = false;
            }
            else
            {
                textBox3.Clear();
            }
        }

        private string CalculateGrade(double percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 85) return "A";
            if (percentage >= 80) return "A-";
            if (percentage >= 75) return "B+";
            if (percentage >= 70) return "B";
            if (percentage >= 65) return "B-";
            if (percentage >= 60) return "C+";
            if (percentage >= 55) return "C";
            if (percentage >= 50) return "C-";
            if (percentage >= 45) return "D+";
            if (percentage >= 40) return "D";
            if (percentage >= 35) return "D-";
            return "F";
        }

    }
}
