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
    public partial class TF8M2 : Form
    {
        public TF8M2()
        {
            InitializeComponent();
            LoadRoles();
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
        private bool isRolesLoaded = false;

        private void LoadRoles()
        {
            try
            {
                DataTable dt = Role_CRUD.GetRolesForTeachers();

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DisplayMember = "role_name";
                    comboBox1.ValueMember = "role_id";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                    isRolesLoaded = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }

        private void LoadUsers(int roleId)
        {
            try
            {
                DataTable dt = User_CRUD.GetUsersByRole(roleId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DisplayMember = "FullName";
                    comboBox2.ValueMember = "UserID";
                    comboBox2.DataSource = dt;

                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int sender_id = LoggedInUser.userID;
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a receiver.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int receiver_id = Convert.ToInt32(comboBox2.SelectedValue);

            string message = textBox1.Text;
            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Message cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Notification n = new Notification(sender_id, receiver_id, message);
            Notification_CRUD.AddNotification(n);
            MessageBox.Show("Notification sent successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRolesLoaded && comboBox1.SelectedIndex != -1 && comboBox1.SelectedValue != null)
            {
                int selectedRoleId = Convert.ToInt32(comboBox1.SelectedValue);
                LoadUsers(selectedRoleId);
            }
        }
        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Clear();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
