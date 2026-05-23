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
    public partial class AF3M1 : Form
    {
        public AF3M1()
        {
            InitializeComponent();
            LoadPaymentIDs();
           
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


        private void LoadPaymentIDs()
        {
            try
            {
                DataTable dt = Teacher_Payment_CRUD.GetAllPendingPayments();

                if (dt != null && dt.Rows.Count > 0)
                {


                    comboBox1.DisplayMember = "PaymentID";
                    comboBox1.ValueMember = "PaymentID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment ids: " + ex.Message);
            }
        }

        private void AF3M1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable paymentTable = Teacher_Payment_CRUD.GetTeacherPayments();

            dataGridView1.DataSource = paymentTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a payment to pay");
                return;
            }

            int PaymentId = Convert.ToInt32(comboBox1.SelectedValue);

            Teacher_Payment_CRUD.PaySalary(PaymentId);
            LoadPaymentIDs();
            AF3M1_Load(null, null);
            MessageBox.Show("Salary Paid!!!");
        }
    }
    
}
