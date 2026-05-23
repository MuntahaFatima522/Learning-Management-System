using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.DL;
using DbFinal.BL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbFinal.UI
{
    public partial class AF4M1 : Form
    {
        public AF4M1()
        {
            InitializeComponent();
            LoadRoles();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF4M1 other = new AF4M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF4M2 other = new AF4M2();
            this.Hide();
            other.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminMenu other = new AdminMenu();
            this.Hide();
            other.ShowDialog();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            AF4M3 other = new AF4M3();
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRolesLoaded && comboBox1.SelectedIndex != -1 && comboBox1.SelectedValue != null)
            {
                int selectedRoleId = Convert.ToInt32(comboBox1.SelectedValue);
                LoadUsers(selectedRoleId);
            }
        }
       
      

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a user to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int user_id = Convert.ToInt32(comboBox2.SelectedValue);
            DialogResult result = MessageBox.Show($"Are you sure you want to delete user ID {user_id}?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<User> user_crud = new User_CRUD();
                user_crud.Delete(user_id);
                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                if (comboBox1.SelectedIndex != -1)
                {
                    int roleId = Convert.ToInt32(comboBox1.SelectedValue);
                    LoadUsers(roleId);
                }
            }
        }
        private bool isRolesLoaded = false;

        private void LoadRoles()
        {
            try
            {
                DataTable dt = Role_CRUD.GetRoles();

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
       

    }


}

