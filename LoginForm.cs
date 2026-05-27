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

namespace CampusSkillExchange
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
           
        }
       

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }


        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm regForm = new RegistrationForm();
            regForm.Show();
            this.Hide();
        }



        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "")
            {
                MessageBox.Show("Please enter email", "Error");
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Please enter password", "Error");
                return;
            }

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);

            try
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    bool isBlocked = Convert.ToBoolean(reader["IsBlocked"]);

                    if (isBlocked)
                    {
                        MessageBox.Show("Your account is deleted", "Error");
                        reader.Close();
                        return;
                    }

                    int userId = Convert.ToInt32(reader["UserID"]);
                    string fullName = reader["FullName"].ToString();
                    string phone = reader["Phone"].ToString();
                    string role = reader["Role"].ToString();
                    bool isApproved = Convert.ToBoolean(reader["IsApproved"]);

                    reader.Close();

                    if (role == "Mentor" && !isApproved)
                    {
                        MessageBox.Show("Your mentor account is waiting for admin approval", "Pending");
                        return;
                    }

                    MessageBox.Show("Login successful! Welcome " + fullName, "Success");

                    if (role == "Admin")
                    {
                        Admin admin = new Admin(userId, fullName, email, phone, isApproved, isBlocked);
                        admin.OpenDashboard();
                    }
                    else if (role == "Mentor")
                    {
                        Mentor mentor = new Mentor(userId, fullName, email, phone, isApproved, isBlocked);
                        mentor.OpenDashboard();
                    }
                    else
                    {
                        Student student = new Student(userId, fullName, email, phone, isApproved, isBlocked);
                        student.OpenDashboard();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid email or password", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error");
            }
            finally
            {
                conn.Close();
            }

        }

    
    }
    }

