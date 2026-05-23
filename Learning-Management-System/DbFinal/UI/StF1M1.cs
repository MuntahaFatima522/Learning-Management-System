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
    public partial class StF1M1 : Form
    {
        public StF1M1()
        {
            InitializeComponent();
            LoadData();
        }
        private void label4_Click(object sender, EventArgs e)
        {
            StF1M2 other = new StF1M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF1M1 other = new StF1M1();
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
        private void LoadData()
        {
            DataRow Data = User_CRUD.GetUserRowByRole(LoggedInUser.userID,3);

            if (Data != null)
            {
                textBox1.Text = Data["FullName"].ToString();
                textBox3.Text = Data["Email"].ToString();
                textBox4.Text = Data["Phone"].ToString();
                textBox5.Text = Data["Address"].ToString();
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {

            int user_id = LoggedInUser.userID;
            string user_name = textBox1.Text;
            if (user_name != LoggedInUser.userName)
            {
                if (User_CRUD.IsUserNameExists(user_name))
                {
                    MessageBox.Show("User name already exists! Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }
            }

            
            string email = textBox3.Text;
            if (email != LoggedInUser.email)
            {
                if (User_CRUD.IsEmailExists(email))
                {
                    MessageBox.Show("Email already exists! Please enter a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox4.Focus();
                    return;
                }
            }

            if (!email.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Invalid Email! Please enter a valid Gmail address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string phone = textBox4.Text;
            if (!User_CRUD.IsValidContact(phone))
            {
                MessageBox.Show("Invalid contact number! Please enter exactly 11 digits starting with 0 or +92.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string address = textBox5.Text;


            User updatedUser = new Student(user_id, user_name, email, phone, address);
            ICRUD<User> user_crud = new User_CRUD();
            user_crud.Update(updatedUser);

            MessageBox.Show("Your details have been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            

            int user_id = LoggedInUser.userID;
            DialogResult result = MessageBox.Show($"Are you sure you want to delete your profile?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ICRUD<User> user_crud = new User_CRUD();
                user_crud.Delete(user_id);
                MessageBox.Show("Profile deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainMenu other =new MainMenu();
                this.Hide();
                other.ShowDialog();


            }
        }
    }
}
