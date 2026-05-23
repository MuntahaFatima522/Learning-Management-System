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
    public partial class AF5M1 : Form
    {
        public AF5M1()
        {
            InitializeComponent();
            LoadReviews();
        }
        private void label2_Click(object sender, EventArgs e)
        {
            AF5M1 other = new AF5M1();
            this.Hide();
            other.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            AF5M2 other = new AF5M2();
            this.Hide();
            other.ShowDialog();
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

        public void LoadReviews()
        {
            try
            {
                DataTable dt = Student_Review_CRUD.GetUnapprovedReviews(); 

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox1.DisplayMember = "ReviewID";
                    comboBox1.ValueMember = "ReviewID";
                    comboBox1.DataSource = dt;

                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reviews: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a review_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int reviewId = Convert.ToInt32(comboBox1.SelectedValue);
            Student_Review_CRUD.UpdateReviewtoApproved(reviewId);

            MessageBox.Show("Review approved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            comboBox1.SelectedIndex = -1;

            AF5M1_Load(null, null);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a review_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            int reviewId = Convert.ToInt32(comboBox1.SelectedValue);
            Student_Review_CRUD.UpdateReviewtoDisApproved(reviewId);

            MessageBox.Show("Review rejected successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            comboBox1.SelectedIndex = -1;

            AF5M1_Load(null, null);

        }

        private void button5_Click(object sender, EventArgs e)
        {

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a review_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int review_id = Convert.ToInt32(comboBox1.SelectedValue);
            DialogResult result = MessageBox.Show($"Are you sure you want to delete this review?",
                                                "Confirm Deletion",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Student_Review_CRUD.DeleteReview(review_id);
                MessageBox.Show("Review deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            comboBox1.SelectedIndex = -1;

            AF5M1_Load(null, null);
        }

        private void AF5M1_Load(object sender, EventArgs e)
        {
            LoadReviews();
        }
    }
}
