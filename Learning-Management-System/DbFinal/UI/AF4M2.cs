using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.DL;

namespace DbFinal.UI
{
    public partial class AF4M2 : Form
    {
        public AF4M2()
        {
            InitializeComponent();
            LoadRoles();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF4M1 other = new AF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF4M2 other = new AF4M2();
            this.Hide();
            other.ShowDialog();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            AF4M3 other = new AF4M3();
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
        private void LoadRoles()
        {
            try
            {
                DataTable dt = Role_CRUD.GetRoles();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DisplayMember = "role_name";
                    comboBox1.ValueMember = "role_id";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }
        private void LoadRecords(int role_id)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable userTable=User_CRUD.GetUsersByRole(role_id);

            dataGridView1.DataSource = userTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int role_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(role_id);
        }
    }
}
