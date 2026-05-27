using CampusSkillExchange;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dashboard
{
    public partial class MentorMyprofile : Form
    {
        private Mentor mentor;
        public MentorMyprofile(Mentor currentmentor)
        {
            InitializeComponent();
            this.mentor = currentmentor;
            LoadProfile();
        }

        private void LoadProfile()
        {
            label1.Text = "Name: " + mentor.FullName;
            label2.Text = "Email: " + mentor.Email;
            label3.Text = "Phone: " + mentor.Phone;
            label4.Text = "Role: " + mentor.Role;
        }


       

       

        private void btnEditProfile_Click_1(object sender, EventArgs e)
        {
            Form editForm = new Form();
            editForm.Text = "Edit Profile";
            editForm.Size = new Size(450, 350);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "Edit Your Profile Information";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 25);
            editForm.Controls.Add(lblTitle);

            Label lblName = new Label();
            lblName.Text = "Full Name:";
            lblName.Font = new Font("Arial", 10, FontStyle.Bold);
            lblName.Location = new Point(20, 60);
            lblName.Size = new Size(100, 20);
            editForm.Controls.Add(lblName);

            TextBox txtName = new TextBox();
            txtName.Font = new Font("Arial", 10);
            txtName.Location = new Point(20, 85);
            txtName.Size = new Size(390, 25);
            txtName.Text = mentor.FullName;
            editForm.Controls.Add(txtName);

            Label lblPhone = new Label();
            lblPhone.Text = "Phone Number:";
            lblPhone.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPhone.Location = new Point(20, 130);
            lblPhone.Size = new Size(120, 20);
            editForm.Controls.Add(lblPhone);

            TextBox txtPhone = new TextBox();
            txtPhone.Font = new Font("Arial", 10);
            txtPhone.Location = new Point(20, 155);
            txtPhone.Size = new Size(390, 25);
            txtPhone.Text = mentor.Phone;
            editForm.Controls.Add(txtPhone);

            Label lblNote = new Label();
            lblNote.Text = "Note: Email cannot be changed";
            lblNote.Font = new Font("Arial", 9, FontStyle.Italic);
            lblNote.ForeColor = Color.Gray;
            lblNote.Location = new Point(20, 195);
            lblNote.Size = new Size(390, 20);
            editForm.Controls.Add(lblNote);

            Button btnSave = new Button();
            btnSave.Text = "✓ Save Changes";
            btnSave.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSave.BackColor = Color.Green;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 230);
            btnSave.Size = new Size(390, 45);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += new EventHandler((s, ev) => {
                
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter your name", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter your phone number", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                if (txtPhone.Text.Trim().Length < 10)
                {
                    MessageBox.Show("Please enter a valid phone number (at least 10 digits)", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "UPDATE Users SET FullName = @Name, Phone = @Phone WHERE UserID = @ID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@ID", mentor.UserID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                           
                            mentor.FullName = txtName.Text.Trim();
                            mentor.Phone = txtPhone.Text.Trim();

                            MessageBox.Show("✓ Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            editForm.Close();

                            
                            LoadProfile();
                        }
                        else
                        {
                            MessageBox.Show("Failed to update profile. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            });
            editForm.Controls.Add(btnSave);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Arial", 10);
            btnCancel.BackColor = Color.Gray;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(330, 285);
            btnCancel.Size = new Size(80, 30);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += new EventHandler((s, ev) => {
                editForm.Close();
            });
            editForm.Controls.Add(btnCancel);

            editForm.ShowDialog();
        }

    }
}

