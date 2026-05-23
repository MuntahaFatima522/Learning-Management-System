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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class TF6M1 : Form
    {
        public TF6M1()
        {
            InitializeComponent();
            LoadCertificates();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            TF6M1 other = new TF6M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            TF6M2 other = new TF6M2();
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
        private void LoadCertificates()
        {
            try
            {

                DataTable dt = Certificate_CRUD.GetPendingCertificatesForTeacher(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    dt.Columns.Add("DisplayText", typeof(string), "CertificateID+' - '+StudentName+'-'+CourseName");

                    comboBox4.DisplayMember = "DisplayText";
                    comboBox4.ValueMember = "CertificateID";
                    comboBox4.DataSource = dt;

                    comboBox4.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading certificates: " + ex.Message);
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select a certificate id to issue");
                return;
            }

            int certificateId = Convert.ToInt32(comboBox4.SelectedValue);
            Certificate_CRUD.IssueCertificate(certificateId);
            LoadCertificates();

            MessageBox.Show("Certificate issued successfully.");
            TF6M1_Load(null, null);
        }

        private void TF6M1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable certificate = Certificate_CRUD.GetPendingCertificatesForTeacher(LoggedInUser.userID);

            dataGridView1.DataSource = certificate;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select a certificate id to reject");
                return;
            }

            int certificateId = Convert.ToInt32(comboBox4.SelectedValue);
            Certificate_CRUD.RejectCertificate(certificateId);
            LoadCertificates();

            MessageBox.Show("Certificate rejected successfully.");
            TF6M1_Load(null, null);
        }
    }
}
