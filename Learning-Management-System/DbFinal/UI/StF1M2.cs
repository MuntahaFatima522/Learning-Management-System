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
    public partial class StF1M2 : Form
    {
        public StF1M2()
        {
            InitializeComponent();
            LoadPaymentIDs();
        }
        private void label4_Click(object sender, EventArgs e)
        {
            StF1M2 other = new StF1M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF1M1 other = new StF1M1();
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
        private void StF1M2_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

            DataTable payments = Payment_CRUD.getAllFee(LoggedInUser.userID);

            dataGridView1.DataSource = payments;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void LoadPaymentIDs()
        {
            try
            {
                DataTable dt = Payment_CRUD.GetPendingPayment(LoggedInUser.userID);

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
                MessageBox.Show("Please select a challan_id to pay fee");
                return;
            }

            int PaymentId = Convert.ToInt32(comboBox1.SelectedValue);
            DateTime timestamp = DateTime.Now;
            DateTime dueDate = Payment_CRUD.GetDueDateForPayment(PaymentId);
            if (DateTime.Now > dueDate)
            {
                MessageBox.Show("The due date for this fee has passed. You can no longer submit it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Payment_CRUD.PayFee(PaymentId);
            LoadPaymentIDs();
            StF1M2_Load(null, null);
            MessageBox.Show("Fee paid! Please wait for your payment to be approved by the admin.");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a challan_id to print that challan");
                return;
            }

            int PaymentId = Convert.ToInt32(comboBox1.SelectedValue);
            FeeChallan_Form otherMenu = new FeeChallan_Form(PaymentId);
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }
    }
}
