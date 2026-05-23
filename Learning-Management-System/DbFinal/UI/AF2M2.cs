using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.DL;

namespace DbFinal.UI
{
    public partial class AF2M2 : Form
    {
        public AF2M2()
        {
            InitializeComponent();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF2M1 other = new AF2M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF2M2 other = new AF2M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AF2M4 other = new AF2M4();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            AF2M5 other = new AF2M5();
            this.Hide();
            other.ShowDialog();
        }
        private void label11_Click(object sender, EventArgs e)
        {
            AF2M3 other = new AF2M3();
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

        private void AF2M2_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

            DataTable coursesTable = Course_CRUD.GetCourses();

            dataGridView1.DataSource = coursesTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        
    }
}
