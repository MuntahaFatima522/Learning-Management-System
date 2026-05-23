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
    public partial class TF8 : Form
    {
        public TF8()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            TF8M1 other = new TF8M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            TF8M2 other = new TF8M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            TF8M3 other = new TF8M3();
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
