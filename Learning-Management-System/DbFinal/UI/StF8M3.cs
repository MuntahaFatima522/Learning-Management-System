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
    public partial class StF8M3 : Form
    {
        public StF8M3()
        {
            InitializeComponent();
            LoadNotifications();
        }
        private void label7_Click(object sender, EventArgs e)
        {
            StF8M1 other = new StF8M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF8M2 other = new StF8M2();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            StF8M3 other = new StF8M3();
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

        private void StF8M3_Load(object sender, EventArgs e)
        {

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DeepSkyBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            DataTable notificationTable = Notification_CRUD.GetAllNotificationsByID(LoggedInUser.userID);

            dataGridView1.DataSource = notificationTable;

            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void LoadNotifications()
        {
            try
            {
                DataTable dt = Notification_CRUD.GetAllNotificationsByStatusID(LoggedInUser.userID);

                if (dt != null && dt.Rows.Count > 0)
                {

                    dt.Columns.Add("DisplayText", typeof(string), "NotificationID + ' - ' + Message");

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "NotificationID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading messages: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a notification to mark as read");
                return;
            }

            int notificationId = Convert.ToInt32(comboBox1.SelectedValue);
            Notification_CRUD.UpdateNotificationtoRead(notificationId);

            LoadNotifications();

            StF8M3_Load(null, null);
            MessageBox.Show("Notification marked as read");

        }

        
    }
}
