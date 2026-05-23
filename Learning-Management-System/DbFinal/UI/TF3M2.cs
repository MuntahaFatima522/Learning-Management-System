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
    public partial class TF3M2 : Form
    {
        public TF3M2()
        {
            InitializeComponent();
            LoadAssignments();
        }
        private void label7_Click(object sender, EventArgs e)
        {
            TF3M1 other = new TF3M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            TF3M2 other = new TF3M2();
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
        private void LoadAssignments()
        {
            try
            {
                DataTable dt = Exam_CRUD.GetAllAssignmentsForTeacher(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    dt.Columns.Add("Display", typeof(string), "CourseName + ' - ' + Title");
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "Display";
                    comboBox1.ValueMember = "ExamID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignments: " + ex.Message);
            }
        }
        private void LoadRecords(int assignment_id)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable table = Submission_CRUD.GetSubmissionByAssignemnt(LoggedInUser.userID,assignment_id);

            dataGridView1.DataSource = table;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an assignment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int assignment_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(assignment_id);
        }

       
    }

}
