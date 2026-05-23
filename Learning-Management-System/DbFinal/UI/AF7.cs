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
using DbFinal.Reports.UI;

namespace DbFinal.UI
{
    public partial class AF7 : Form
    {
        public AF7()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            User_Report_Form otherMenu = new User_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Enrollment_Report_Form otherMenu = new Enrollment_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Finance_Report_Form otherMenu = new Finance_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Attendance_Report_Form otherMenu = new Attendance_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Result_Report_Form otherMenu = new Result_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Fee_Report_Form otherMenu = new Fee_Report_Form();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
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
    }
}
