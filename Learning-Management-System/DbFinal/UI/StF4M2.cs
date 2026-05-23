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
    public partial class StF4M2 : Form
    {
        public StF4M2()
        {
            InitializeComponent();
            LoadExamIDs(LoggedInUser.userID);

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
        private void label4_Click(object sender, EventArgs e)
        {
            StF4M1 other = new StF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF4M2 other = new StF4M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF4M3 other = new StF4M3();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF4M4 other = new StF4M4();
            this.Hide();
            other.ShowDialog();
        }
        private void LoadExamIDs(int studentId)
        {
            try
            {
                DataTable dt = Exam_CRUD.GetExamsOfEnrolledCourses(studentId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "DisplayExam";
                    comboBox1.ValueMember = "ExamID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
                else
                {
                    comboBox1.DataSource = null;
                    comboBox1.Items.Clear();
                    MessageBox.Show("No exams are available for your enrolled courses.", "No Exams", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exams: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            int student_id = LoggedInUser.userID;
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int exam_id = Convert.ToInt32(comboBox1.SelectedValue);
            Exam_Attendance ea=new Exam_Attendance(student_id, exam_id);
            if (Exam_Attendance_CRUD.HasStudentAlreadyAttended(ea))
            {
                MessageBox.Show("You have already submitted a request for this exam.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Exam_Attendance_CRUD.AddExamAttendance(ea);
            MessageBox.Show("Your request to attend the exam is submitted to teacher..!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
