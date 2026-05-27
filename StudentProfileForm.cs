using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class StudentProfileForm : Form
    {
        private Student student;
        private Label lblWelcome;

        public StudentProfileForm(Student student, Label welcomeLabel)
        {
            InitializeComponent();
            this.student = student;
            lblWelcome = welcomeLabel;
           
            LoadProfile();
        }
      
        private void LoadProfile()
        {
            lblProfileName.Text = "Name: " + student.FullName;
            lblProfileEmail.Text = "Email: " + student.Email;
            lblProfilePhone.Text = "Phone: " + student.Phone;
            lblProfileRole.Text = "Role: " + student.Role;
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            Form editForm = new Form();
            editForm.Text = "Edit Profile";
            editForm.Size = new Size(400, 300);
            editForm.StartPosition = FormStartPosition.CenterParent;

            Label lblName = new Label();
            lblName.Text = "Full Name:";
            lblName.Font = new Font("Arial", 10, FontStyle.Bold);
            lblName.Location = new Point(20, 20);
            lblName.Size = new Size(100, 20);
            editForm.Controls.Add(lblName);

            TextBox txtName = new TextBox();
            txtName.Font = new Font("Arial", 10);
            txtName.Location = new Point(20, 50);
            txtName.Size = new Size(340, 25);
            txtName.Text = student.FullName;
            editForm.Controls.Add(txtName);

            Label lblPhone = new Label();
            lblPhone.Text = "Phone:";
            lblPhone.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPhone.Location = new Point(20, 90);
            lblPhone.Size = new Size(100, 20);
            editForm.Controls.Add(lblPhone);

            TextBox txtPhone = new TextBox();
            txtPhone.Font = new Font("Arial", 10);
            txtPhone.Location = new Point(20, 120);
            txtPhone.Size = new Size(340, 25);
            txtPhone.Text = student.Phone;
            editForm.Controls.Add(txtPhone);

            Button btnSave = new Button();
            btnSave.Text = "Save Changes";
            btnSave.Font = new Font("Arial", 10, FontStyle.Bold);
            btnSave.BackColor = Color.Green;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 180);
            btnSave.Size = new Size(340, 40);

            btnSave.Click += new EventHandler((s, ev) =>
            {
                if (txtName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter your name");
                    return;
                }

                if (txtPhone.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter your phone number");
                    return;
                }

                SqlConnection conn = new SqlConnection(BaseUser.connectionString);
                try
                {
                    conn.Open();
                    string query = "UPDATE Users SET FullName = @Name, Phone = @Phone WHERE UserID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@ID", student.UserID);
                    cmd.ExecuteNonQuery();

                    student.FullName = txtName.Text.Trim();
                    student.Phone = txtPhone.Text.Trim();

                    MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    editForm.Close();
                    LoadProfile();
                    lblWelcome.Text = "Welcome: " + student.FullName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            });

            editForm.Controls.Add(btnSave);
            editForm.ShowDialog();
        }

       
    }
}
