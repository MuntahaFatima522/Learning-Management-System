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
    public partial class StF3M4 : Form
    {
        public StF3M4()
        { 
            InitializeComponent();
            LoadAssignments();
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
        private void LoadAssignments()
        {
            try
            {
                DataTable dt = Submission_CRUD.GetAllSubmissions(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    
                    dt.Columns.Add("DisplayText", typeof(string), "CourseName+ ' - ' + Title");

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "AssignmentID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignments: " + ex.Message);
            }
        }

        



        private void LoadData(int assignmentID)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

           
            DataTable userTable = Exam_Result_CRUD.GetAssignmentResults(LoggedInUser.userID, assignmentID);

            dataGridView1.DataSource = userTable;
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

            int assignmentID = Convert.ToInt32(comboBox1.SelectedValue);
            LoadData(assignmentID); 
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
           
        }

        
    }

}
