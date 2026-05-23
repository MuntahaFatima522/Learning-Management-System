using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Esf;

namespace DbFinal.UI
{
    public partial class TF3 : Form
    {
        public TF3()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            TF3M1 other = new TF3M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            TF3M2 other = new TF3M2();  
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
