using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbFinal.BL;
using DbFinal.DL;
using MySql.Data.MySqlClient;

namespace DbFinal.UI
{
    public partial class NewSignUp : Form
    {
        public NewSignUp()
        {
            InitializeComponent();
            LoadRoles();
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
        private void comboBox1_Enter(object sender, EventArgs e)
        {
            comboBox1.SelectionStart = 0;
            comboBox1.SelectionLength = 0;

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


        private void NewSignUp_Load(object sender, EventArgs e)
        {
            SetPlaceholder(textBox1, "Enter your username");
            SetPlaceholder(textBox2, "Enter your password",true);
            SetPlaceholder(textBox3, "Enter your email");
            SetPlaceholder(textBox4, "Enter your phone number");
            SetPlaceholder(textBox5, "Enter your address");
        }

       

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NewLogin other= new NewLogin();
            this.Hide();
            other.ShowDialog();
        }
        private void LoadRoles()
        {
            try
            {
                DataTable dt = Role_CRUD.GetRoles();

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow placeholderRow = dt.NewRow();
                    placeholderRow["role_id"] = -1;
                    placeholderRow["role_name"] = "Choose role";
                    dt.Rows.InsertAt(placeholderRow, 0);

                    comboBox1.DisplayMember = "role_name";
                    comboBox1.ValueMember = "role_id";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = 0;
                    comboBox1.ForeColor = Color.Gray;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }


        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex > 0)
            {
                comboBox1.ForeColor = Color.Black;
            }
            else
            {
                comboBox1.ForeColor = Color.Gray;
            }
        }

       


        
        private void button2_Click(object sender, EventArgs e)
        {
            
            string user_name = textBox1.Text;
            if (User_CRUD.IsUserNameExists(user_name))
            {
                MessageBox.Show("User name already exists! Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }


            string password = textBox2.Text;
            if (!User_CRUD.checkPassword(password))
            {
                MessageBox.Show("Invalid Password! Must contain at least one letter, one number, and one special character.");
                return;
            }

            string email = textBox3.Text;

            if (User_CRUD.IsEmailExists(email))
            {
                MessageBox.Show("Email already exists! Please enter a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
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

            if (comboBox1.SelectedIndex == 0 || comboBox1.SelectedValue == null || comboBox1.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Please select a role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int role_id = Convert.ToInt32(comboBox1.SelectedValue);


            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);


            User u;

            if (role_id == 1)
                u = new Student(user_name, email, hashedPassword, role_id, phone, address);
            else if (role_id == 2) 
                u = new Teacher(user_name, email, hashedPassword, role_id, phone, address);
            else 
                u = new Admin(user_name, email, hashedPassword, role_id, phone, address);
            ICRUD<User> user_crud = new User_CRUD();
            user_crud.Add(u);
            MessageBox.Show("Your account has been created successfully. You can now log in!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NewSignUp_Load(null,null);
            LoadRoles();
        }


        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (textBox2.Text != textBox2.Tag.ToString())
            {
                textBox2.UseSystemPasswordChar = !checkBox2.Checked;
            }
        }   

       
    }
}
