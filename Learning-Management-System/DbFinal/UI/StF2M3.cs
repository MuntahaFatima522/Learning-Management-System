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
    public partial class StF2M3 : Form
    {
        
        public StF2M3()
        {
            InitializeComponent();;
        }
        private void label2_Click(object sender, EventArgs e)
        {
            StF2M1 other = new StF2M1();
            this.Hide();
            other.ShowDialog();
        }
        private void label1_Click(object sender, EventArgs e)
        {
            StF2M2 other = new StF2M2();
            this.Hide();
            other.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF2M3 other = new StF2M3();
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

        private void StF2M3_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

            DataTable Enrollement = Enrollment_CRUD.GetStudentCourse(LoggedInUser.userID);

            dataGridView1.DataSource = Enrollement;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

       
    }
}
