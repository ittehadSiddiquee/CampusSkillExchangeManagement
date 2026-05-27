using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class StudentFindMentorsForm : Form
    {
        private Student student;

        public StudentFindMentorsForm(Student student)
        {
            InitializeComponent();
            this.student = student;
           
            LoadMentors("");
        }

     
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadMentors(txtSearch.Text);
        }

        private void LoadMentors(string searchText)
        {
            flowPanelMentors.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = @"SELECT DISTINCT u.UserID, u.FullName, u.Email, s.SkillName 
               FROM Users u 
               INNER JOIN Skills s ON u.UserID = s.UserID 
               WHERE u.Role = 'Mentor' AND u.IsApproved = 1 
               AND u.IsBlocked = 0 AND s.IsApproved = 1";

                if (searchText != "")
                {
                    query += " AND s.SkillName LIKE @Search";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                if (searchText != "")
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");
                }

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Panel mentorCard = new Panel();
                    mentorCard.BackColor = Color.White;
                    mentorCard.Size = new Size(710, 90);
                    mentorCard.Margin = new Padding(0, 0, 0, 10);

                    Label lblName = new Label();
                    lblName.Text = "Mentor: " + reader["FullName"].ToString();
                    lblName.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblName.Location = new Point(15, 15);
                    lblName.Size = new Size(400, 25);
                    mentorCard.Controls.Add(lblName);

                    Label lblSkill = new Label();
                    lblSkill.Text = "Skill: " + reader["SkillName"].ToString();
                    lblSkill.Font = new Font("Arial", 10);
                    lblSkill.Location = new Point(15, 45);
                    lblSkill.Size = new Size(400, 20);
                    mentorCard.Controls.Add(lblSkill);

                    Button btnRequest = new Button();
                    btnRequest.Text = "Send Request";
                    btnRequest.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnRequest.BackColor = Color.Green;
                    btnRequest.ForeColor = Color.White;
                    btnRequest.Location = new Point(580, 25);
                    btnRequest.Size = new Size(110, 35);

                    int mentorId = Convert.ToInt32(reader["UserID"]);
                    string skillName = reader["SkillName"].ToString();

                    btnRequest.Click += new EventHandler((s, ev) =>
                    {
                        SendRequest(mentorId, skillName);
                    });

                    mentorCard.Controls.Add(btnRequest);
                    flowPanelMentors.Controls.Add(mentorCard);
                }

                reader.Close();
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

        private void SendRequest(int mentorId, string skillName)
        {
            string message = "Hi, I want to learn " + skillName + " from you.";

            DialogResult result = MessageBox.Show(
                "Do you want to send a learning request for " + skillName + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(BaseUser.connectionString);
                try
                {
                    conn.Open();
                    string query = "INSERT INTO ExchangeRequests (StudentID, MentorID, SkillRequested, RequestMessage, Status) VALUES (@StudentID, @MentorID, @Skill, @Message, 'Pending')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", student.UserID);
                    cmd.Parameters.AddWithValue("@MentorID", mentorId);
                    cmd.Parameters.AddWithValue("@Skill", skillName);
                    cmd.Parameters.AddWithValue("@Message", message);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Request sent successfully!", "Success");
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


