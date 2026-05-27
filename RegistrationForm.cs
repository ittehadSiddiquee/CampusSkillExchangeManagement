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
using System.Text.RegularExpressions;

namespace CampusSkillExchange
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string role = cmbRole.SelectedItem.ToString();
            string skillsOffered = txtSkillsOffered.Text.Trim();
            string skillsWanted = txtSkillsWanted.Text.Trim(); 

            if (fullName == "")
            {
                MessageBox.Show("Please enter your full name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (email == "")
            {
                MessageBox.Show("Please enter your email", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (phone == "")
            {
                MessageBox.Show("Please enter your phone number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Please enter password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);

            try
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This email is already registered", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string insertQuery = "INSERT INTO Users (FullName, Email, Phone, Password, Role, IsApproved, IsBlocked) VALUES (@Name, @Email, @Phone, @Password, @Role, @Approved, 0); SELECT SCOPE_IDENTITY();";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@Name", fullName);
                insertCmd.Parameters.AddWithValue("@Email", email);
                insertCmd.Parameters.AddWithValue("@Phone", phone);
                insertCmd.Parameters.AddWithValue("@Password", password);
                insertCmd.Parameters.AddWithValue("@Role", role);

                if (role == "Student")
                {
                    insertCmd.Parameters.AddWithValue("@Approved", 1);
                }
                else
                {
                    insertCmd.Parameters.AddWithValue("@Approved", 0);
                }

                int userId = Convert.ToInt32(insertCmd.ExecuteScalar());

                if (skillsOffered != "")
                {
                    string[] skills = skillsOffered.Split(',');
                    foreach (string skill in skills)
                    {
                        if (skill.Trim() != "")
                        {
                            string skillQuery = "INSERT INTO Skills (UserID, SkillName, IsApproved) VALUES (@UserID, @SkillName, @Approved)";
                            SqlCommand skillCmd = new SqlCommand(skillQuery, conn);
                            skillCmd.Parameters.AddWithValue("@UserID", userId);
                            skillCmd.Parameters.AddWithValue("@SkillName", skill.Trim());

                            if (role == "Student")
                            {
                                skillCmd.Parameters.AddWithValue("@Approved", 1);
                            }
                            else
                            {
                                skillCmd.Parameters.AddWithValue("@Approved", 0);
                            }

                            skillCmd.ExecuteNonQuery();
                        }
                    }
                }

                if (skillsWanted != "")
                {
                    string[] skills = skillsWanted.Split(',');
                    foreach (string skill in skills)
                    {
                        if (skill.Trim() != "")
                        {
                            string wantedQuery = "INSERT INTO SkillsWanted (UserID, SkillName) VALUES (@UserID, @SkillName)";
                            SqlCommand wantedCmd = new SqlCommand(wantedQuery, conn);
                            wantedCmd.Parameters.AddWithValue("@UserID", userId);
                            wantedCmd.Parameters.AddWithValue("@SkillName", skill.Trim());
                            wantedCmd.ExecuteNonQuery();
                        }
                    }
                }

                string message = "";
                if (role == "Mentor")
                {
                    message = "Registration successful! Your mentor account is waiting for admin approval.";
                }
                else
                {
                    message = "Registration successful! You can now login.";
                }

                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
