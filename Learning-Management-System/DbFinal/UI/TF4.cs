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
    public partial class TF4 : Form
    {
        public TF4()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            TF4M1 other = new TF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            TF4M2 other = new TF4M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            TF4M3 other = new TF4M3();
            this.Hide();
            other.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            TF4M4 other = new TF4M4();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            TF4M5 other = new TF4M5();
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
    }
}
