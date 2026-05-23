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
    public partial class StudentMenu : Form
    {
        public StudentMenu()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainMenu otherMenu = new MainMenu();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            StF1 otherMenu = new StF1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF2 otherMenu = new StF2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF3 otherMenu = new StF3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF4 otherMenu = new StF4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF5 otherMenu = new StF5();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            StF6 otherMenu = new StF6();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            StF7 otherMenu = new StF7();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            StF8 otherMenu = new StF8();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
