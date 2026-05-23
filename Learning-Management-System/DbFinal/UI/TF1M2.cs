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
using DbFinal.Reports.UI;

namespace DbFinal.UI
{
    public partial class TF1M2 : Form
    {
        public TF1M2()
        {
            InitializeComponent();
            LoadPaymentIDs();
        }

        private void TF1M2_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable table = Teacher_Payment_CRUD.GetPaymentsForStatus(LoggedInUser.userID);

            dataGridView1.DataSource = table;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void label2_Click(object sender, EventArgs e)
        {
            TF1M1 other = new TF1M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            TF1M2 other = new TF1M2();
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
        private void LoadPaymentIDs()
        {
            try
            {
                DataTable dt = Teacher_Payment_CRUD.GetPaidPayments(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = null;
                    comboBox1.DisplayMember = "PaymentID";
                    comboBox1.ValueMember = "PaymentID";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a slip_id to print salary slip.");
                return;
            }

            int PaymentId = Convert.ToInt32(comboBox1.SelectedValue);
            Salary_Report_Form otherMenu = new Salary_Report_Form(PaymentId);
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

      
    }
    }

