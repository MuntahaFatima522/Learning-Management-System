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

namespace DbFinal.UI
{
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
            checkBox2.CheckedChanged += chkShowPassword_CheckedChanged;
            checkBox1.CheckedChanged += chkShowPassword_CheckedChanged;
            this.ActiveControl = panel1;

        }
      
        private void SetPlaceholder(TextBox txt, string placeholder, bool isPassword = false)
        {
            txt.Tag = placeholder;
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            if (isPassword)
                txt.UseSystemPasswordChar = false;

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;

                    if (isPassword)
                        txt.UseSystemPasswordChar = true;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;

                    if (isPassword)
                        txt.UseSystemPasswordChar = false;
                }
            };
        }
       

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (textBox4.Text != textBox4.Tag.ToString())
            {
                textBox4.UseSystemPasswordChar = !checkBox1.Checked;
            }
            if (textBox2.Text != textBox2.Tag.ToString())
            {
                textBox2.UseSystemPasswordChar = !checkBox2.Checked;
            }

        }



        private void ForgetPassword_Load(object sender, EventArgs e)
        {

            SetPlaceholder(textBox3, "Enter your email");
            SetPlaceholder(textBox1, "Enter your username");
            SetPlaceholder(textBox2, "Enter your new password", true);
            SetPlaceholder(textBox4, "Confirm your password", true);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string email = textBox3.Text.Trim();
            string newPassword = textBox2.Text;      
            string confirmPassword = textBox4.Text;     


            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!User_CRUD.checkPassword(newPassword))
            {
                MessageBox.Show("Password must contain at least one digit, one alphabet, and one special character.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = User_CRUD.ResetPassword(username, email, newPassword);

            if (success)
            {
                MessageBox.Show("Password has been reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid username or email.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NewLogin other = new NewLogin();
            this.Hide();
            other.ShowDialog();
        }
    }
}

