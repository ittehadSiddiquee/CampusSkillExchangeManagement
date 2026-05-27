using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class Statistics : Form
    {
        private Admin admin;
        public Statistics(Admin currentAdmin)
        {
            InitializeComponent();
            this.admin = currentAdmin;
            LoadStatistics();
        }

       

        private void LoadStatistics()
        {
            lblTotalStudent.Text = "Total Students: " + GetTotalStudents();
            lblTotalMentors.Text = "Total Mentors: " + GetTotalMentors();
            lblApprovedSkills.Text = "Approved Skills: " + GetTotalSkills();
            lblPendingRequest.Text = "Pending Requests: " + GetPendingExchanges();
           
        }

        private int GetTotalStudents()
        {
            using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Role = 'Student'", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch { return 0; }
            }
        }

        private int GetTotalMentors()
        {
            using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Role = 'Mentor' AND IsApproved = 1", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch { return 0; }
            }
        }

        private int GetTotalSkills()
        {
            using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(DISTINCT SkillName) FROM Skills WHERE IsApproved = 1", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch { return 0; }
            }
        }

        private int GetPendingExchanges()
        {
            using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM ExchangeRequests WHERE Status = 'Pending'", conn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch { return 0; }
            }
        }

       
    }
}
