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
    public partial class AF3M3 : Form
    {
        public AF3M3()
        {
            InitializeComponent();
            LoadCourses();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF3M1 other = new AF3M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF3M2 other = new AF3M2();
            this.Hide();
            other.ShowDialog();
        }


        private void label5_Click(object sender, EventArgs e)
        {
            AF3M3 other = new AF3M3();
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
        private void LoadCourses()
        {
            try
            {
                DataTable dt = Course_CRUD.GetCourses();

                if (dt != null && dt.Rows.Count > 0)
                {


                    comboBox1.DisplayMember = "CourseName";
                    comboBox1.ValueMember = "CourseID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading course ids: " + ex.Message);
            }
        }
        private void LoadRecords(int course_id)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable paymentTable = Payment_CRUD.GetPaymentsByCourseID(course_id);
            if (paymentTable == null || paymentTable.Rows.Count == 0)
            {
                MessageBox.Show("No payment records found for the selected course.");
                dataGridView1.DataSource = null;
                return;
            }

            dataGridView1.DataSource = paymentTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course ID.");
                return;
            }

            int courseId = Convert.ToInt32(comboBox1.SelectedValue);
            
            LoadRecords(courseId);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a course ID.");
                return;
            }

            int courseID = Convert.ToInt32(comboBox1.SelectedValue);
            decimal totalFee = Payment_CRUD.GetTotalFeeOfCourse(courseID);
            MessageBox.Show($"Total Fee Collected for Course ID {courseID}: {totalFee}", "Course Total");


        }

        private void button5_Click(object sender, EventArgs e)
        {
            decimal totalCollected = Payment_CRUD.GetTotalCollectedFee();
            MessageBox.Show($"Total Collected Fee (All Courses): {totalCollected}", "Overall Total");

        }


    }
}
