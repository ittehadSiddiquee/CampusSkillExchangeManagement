using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class PendingMentors : Form
    {
        private Admin admin;
        public PendingMentors(Admin currentAdmin)
        {
            InitializeComponent();
            this.admin = currentAdmin;
            LoadPendingMentors();
        }

        

        private void LoadPendingMentors()
        {
            flowMentors.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Role = 'Mentor' AND IsApproved = 0 AND IsBlocked = 0 ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                bool hasMentors = false;

                while (reader.Read())
                {
                    hasMentors = true;
                    Panel mentorCard = new Panel();
                    mentorCard.BackColor = Color.White;
                    mentorCard.Size = new Size(720, 120);
                    mentorCard.Margin = new Padding(0, 0, 0, 10);

                    Label lblName = new Label();
                    lblName.Text = "Name: " + reader["FullName"].ToString();
                    lblName.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblName.Location = new Point(15, 15);
                    lblName.Size = new Size(400, 25);
                    mentorCard.Controls.Add(lblName);

                    Label lblEmail = new Label();
                    lblEmail.Text = "Email: " + reader["Email"].ToString();
                    lblEmail.Font = new Font("Arial", 10);
                    lblEmail.Location = new Point(15, 45);
                    lblEmail.Size = new Size(400, 20);
                    mentorCard.Controls.Add(lblEmail);

                    Label lblPhone = new Label();
                    lblPhone.Text = "Phone: " + reader["Phone"].ToString();
                    lblPhone.Font = new Font("Arial", 10);
                    lblPhone.Location = new Point(15, 70);
                    lblPhone.Size = new Size(200, 20);
                    mentorCard.Controls.Add(lblPhone);

                    int userId = Convert.ToInt32(reader["UserID"]);

                    Button btnApprove = new Button();
                    btnApprove.Text = "Approve";
                    btnApprove.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnApprove.BackColor = Color.Green;
                    btnApprove.ForeColor = Color.White;
                    btnApprove.Location = new Point(530, 75);
                    btnApprove.Size = new Size(85, 30);
                    btnApprove.Click += new EventHandler((s, ev) => {
                        ApproveMentor(userId);
                    });
                    mentorCard.Controls.Add(btnApprove);

                    Button btnReject = new Button();
                    btnReject.Text = "Reject";
                    btnReject.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnReject.BackColor = Color.Red;
                    btnReject.ForeColor = Color.White;
                    btnReject.Location = new Point(625, 75);
                    btnReject.Size = new Size(85, 30);
                    btnReject.Click += new EventHandler((s, ev) => {
                        RejectMentor(userId);
                    });
                    mentorCard.Controls.Add(btnReject);

                    flowMentors.Controls.Add(mentorCard);
                }

                reader.Close();

                if (!hasMentors)
                {
                    Label lblNoMentors = new Label();
                    lblNoMentors.Text = "✓ No pending mentors to approve!";
                    lblNoMentors.Font = new Font("Arial", 13);
                    lblNoMentors.ForeColor = Color.Green;
                    lblNoMentors.AutoSize = true;
                    lblNoMentors.Margin = new Padding(10);
                    flowMentors.Controls.Add(lblNoMentors);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ApproveMentor(int userId)
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();

                string query1 = "UPDATE Users SET IsApproved = 1 WHERE UserID = @ID";
                SqlCommand cmd1 = new SqlCommand(query1, conn);
                cmd1.Parameters.AddWithValue("@ID", userId);
                cmd1.ExecuteNonQuery();

                string query2 = "UPDATE Skills SET IsApproved = 1 WHERE UserID = @ID";
                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@ID", userId);
                cmd2.ExecuteNonQuery();

                MessageBox.Show("Mentor approved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingMentors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void RejectMentor(int userId)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to reject this mentor?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(BaseUser.connectionString);
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Users WHERE UserID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", userId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Mentor rejected and removed!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingMentors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}