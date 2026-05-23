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
    public partial class NewLogin : Form
    {
        public NewLogin()
        {
            InitializeComponent();
            checkBox2.CheckedChanged += chkShowPassword_CheckedChanged;
            this.ActiveControl = panel1;
        }
        private void textBox_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt.Text == txt.Tag.ToString())
            {
                txt.Text = "";
                txt.ForeColor = Color.Black;
            }
        }

        private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = txt.Tag.ToString();
                txt.ForeColor = Color.Gray;
            }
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


        private void Form1_Load(object sender, EventArgs e)
        {


            SetPlaceholder(textBox3, "Enter your username");
            SetPlaceholder(textBox4, "Enter your password",true);


        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NewSignUp up= new NewSignUp();
            this.Hide();
            up.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox3.Text;
            string password = textBox4.Text;

            (bool isLoggedIn, int roleID, int userID,string email) = User_CRUD.Login(username, password);

            if (isLoggedIn)
            {
                LoggedInUser.SetUserID(userID);
                LoggedInUser.SetEmail(email);
                LoggedInUser.SetUserName(username);
                switch (roleID)
                {
                    case 1:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Admin!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Admin admin = new Admin();
                        admin.ShowMenu();
                        break;
                    case 2:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Faculty!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Teacher teacher = new Teacher();
                        teacher.ShowMenu();
                        break;
                    case 3:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Student!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Student student= new Student();
                        student.ShowMenu();
                        break;
                    default:
                        MessageBox.Show("Invalid Role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                this.Hide();
            }
        }
         private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (textBox4.Text != textBox4.Tag.ToString())
            {
                textBox4.UseSystemPasswordChar = !checkBox2.Checked;
            }
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgetPassword other = new ForgetPassword();
            this.Hide();
            other.ShowDialog();
        }
    }
}
