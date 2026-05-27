using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class StudentMyRequestsForm : Form
    {
        private Student student;

        public StudentMyRequestsForm(Student student)
        {
            InitializeComponent();
            this.student = student;
           
            LoadMyRequests();
        }

       
        private void LoadMyRequests()
        {
            flowPanelRequests.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = @"SELECT er.*, u.FullName as MentorName 
                       FROM ExchangeRequests er 
                       INNER JOIN Users u ON er.MentorID = u.UserID 
                       WHERE er.StudentID = @ID 
                       ORDER BY er.RequestDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", student.UserID);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string responseMsg = reader["ResponseMessage"]?.ToString();
                   
                    int cardHeight = string.IsNullOrEmpty(responseMsg) ? 120 : 180;

                    Panel requestCard = new Panel();
                    requestCard.BackColor = Color.White;
                    requestCard.Size = new Size(710, cardHeight);
                    requestCard.Margin = new Padding(0, 0, 0, 10);

                   
                    Label lblSkill = new Label();
                    lblSkill.Text = "Skill: " + reader["SkillRequested"].ToString();
                    lblSkill.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblSkill.Location = new Point(15, 15);
                    lblSkill.Size = new Size(500, 25);
                    requestCard.Controls.Add(lblSkill);

                    
                    Label lblMentor = new Label();
                    lblMentor.Text = "Mentor: " + reader["MentorName"].ToString();
                    lblMentor.Font = new Font("Arial", 10);
                    lblMentor.Location = new Point(15, 45);
                    lblMentor.Size = new Size(400, 20);
                    requestCard.Controls.Add(lblMentor);

                    
                    Label lblDate = new Label();
                    lblDate.Text = "Date: " + Convert.ToDateTime(reader["RequestDate"]).ToString("dd/MM/yyyy");
                    lblDate.Font = new Font("Arial", 9);
                    lblDate.Location = new Point(15, 70);
                    lblDate.Size = new Size(200, 20);
                    requestCard.Controls.Add(lblDate);

                   
                    if (!string.IsNullOrEmpty(responseMsg))
                    {
                        Label lblMentorMsg = new Label();
                        lblMentorMsg.Text = "Mentor's Message: " + responseMsg;
                        lblMentorMsg.Font = new Font("Arial", 9, FontStyle.Italic);
                        lblMentorMsg.ForeColor = Color.Green;
                        lblMentorMsg.Location = new Point(15, 95);
                        lblMentorMsg.Size = new Size(680, 60);
                        lblMentorMsg.AutoSize = false;
                        requestCard.Controls.Add(lblMentorMsg);
                    }

                   
                    Label lblStatus = new Label();
                    lblStatus.Text = reader["Status"].ToString();
                    lblStatus.Font = new Font("Arial", 11, FontStyle.Bold);
                    lblStatus.Location = new Point(580, 35);
                    lblStatus.Size = new Size(110, 25);

                 
                    string status = reader["Status"].ToString();
                    if (status == "Pending")
                        lblStatus.ForeColor = Color.Orange;
                    else if (status == "Accepted")
                        lblStatus.ForeColor = Color.Green;
                    else if (status == "Rejected")
                        lblStatus.ForeColor = Color.Red;

                    requestCard.Controls.Add(lblStatus);

                   
                    flowPanelRequests.Controls.Add(requestCard);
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


    }
}


