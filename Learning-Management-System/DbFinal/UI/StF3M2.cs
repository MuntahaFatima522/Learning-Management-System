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
    public partial class StF3M2 : Form
    {
        public StF3M2()
        {
            InitializeComponent();
            comboBox2.Enabled = true;
            LoadAssignmentIDs();
            LoadSubmissionIDs();
            ClearFields();
        }
        private void label7_Click(object sender, EventArgs e)
        {
            StF3M1 other = new StF3M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            StF3M3 other = new StF3M3();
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

        private void label3_Click(object sender, EventArgs e)
        {
            StF3M4 other = new StF3M4();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF3M2 other = new StF3M2();
            this.Hide();
            other.ShowDialog();
        }
        private void LoadAssignmentIDs()
        {
            try
            {
                DataTable dt = Exam_CRUD.GetAllAssignments(LoggedInUser.userID);



                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    dt.Columns.Add("DisplayText", typeof(string), "ExamID+'-'+CourseName +'-'+Title");
                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "ExamID";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignments: " + ex.Message);
            }
        }

        private void LoadSubmissionIDs()
        {
            try
            {
                DataTable dt = Submission_CRUD.GetAllSubmissions(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    dt.Columns.Add("DisplayText", typeof(string), "AssignmentID+'-'+CourseName+'-'+Title");
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "SubmissionID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading submissions: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                MessageBox.Show("You cannot add a new assinment while an existing assignment is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearFields();
                return;
            }
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an assignment_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int assignment_id = Convert.ToInt32(comboBox2.SelectedValue);

            DateTime timestamp = DateTime.Now;
            DateTime dueDate = Exam_CRUD.GetDueDateForAssignment(assignment_id);

            if (DateTime.Now > dueDate)
            {
                MessageBox.Show("The due date for this assignment has passed. You can no longer submit it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int student_id=LoggedInUser.userID;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please upload a file first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string filePath=textBox1.Text;
            if (Submission_CRUD.IsAssignmentAlreadySubmitted(assignment_id, student_id))
            {
                MessageBox.Show("You have already submitted this assignment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Submission s=new Submission(assignment_id, student_id,filePath);
            ICRUD<Submission> s_crud = new Submission_CRUD();
            s_crud.Add(s);
            MessageBox.Show("Your assignment is submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAssignmentIDs();
            LoadSubmissionIDs();
            ClearFields();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Assignment File";
            ofd.Filter = "All Files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = ofd.FileName; 
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a submission_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int submission_id = Convert.ToInt32(comboBox1.SelectedValue);
            int assignment_id=Convert.ToInt32(comboBox2.SelectedValue);
            DateTime dueDate = Exam_CRUD.GetDueDateForAssignment(assignment_id);

            if (DateTime.Now > dueDate)
            {
                MessageBox.Show("The due date for this assignment has passed. You can no longer delete it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show($"Are you sure you want to unsubmit assignment?",
                                               "Confirm Deletion",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<Submission> s_crud = new Submission_CRUD();
                s_crud.Delete(submission_id);
                MessageBox.Show("Your assignment is un-submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

            LoadAssignmentIDs() ;
            LoadSubmissionIDs() ;
            ClearFields();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a submission_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int submission_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an assignment_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int assignment_id = Convert.ToInt32(comboBox2.SelectedValue);
            int student_id = LoggedInUser.userID;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please upload a file first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string filePath = textBox1.Text;

            DateTime timestamp= DateTime.Now;
            DateTime dueDate = Exam_CRUD.GetDueDateForAssignment(assignment_id);

            if (DateTime.Now > dueDate)
            {
                MessageBox.Show("The due date for this assignment has passed. You can no longer edit it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Submission s = new Submission(submission_id,assignment_id, student_id, filePath,timestamp);
            ICRUD<Submission> s_crud = new Submission_CRUD();
            s_crud.Update(s);
            MessageBox.Show("Your assignment is updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAssignmentIDs();
            LoadSubmissionIDs();
            ClearFields();
        }

        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Clear();
            comboBox2.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((comboBox1.SelectedIndex == -1) || (comboBox1.SelectedValue == null) || !(comboBox1.SelectedValue is int))
            {
                comboBox2.Enabled=true;
                return;
            }

            int submission_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadSubmissionData(submission_id);
            comboBox2.Enabled = false;
        }
        private void LoadSubmissionData(int submissionID)
        {
            DataRow submissionData = Submission_CRUD.GetSubmissionByID(submissionID);

            if (submissionData != null)
            {
                comboBox2.SelectedValue = submissionData["AssignmentID"];
                textBox1.Text = submissionData["FilePath"].ToString();
            }
            else
            {
                MessageBox.Show("Submission not found.");
            }
        }

    }
}
