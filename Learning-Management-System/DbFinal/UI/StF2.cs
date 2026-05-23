using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DbFinal.UI
{
    public partial class StF2 : Form
    {
        public StF2()
        {
            InitializeComponent();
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

      
    }
}
