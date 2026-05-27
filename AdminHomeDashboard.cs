using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class AdminHomeDashboard : Form
    {
        private Admin admin;
        public AdminHomeDashboard(Admin currentAdmin)
        {
            InitializeComponent();
            this.admin = currentAdmin;
            LoadStatistics();
        }


        private void LoadStatistics()
        {
            lblStat1Value.Text = GetTotalUsers().ToString();
            lblStat2Value.Text = GetPendingMentors().ToString();
            lblStat3Value.Text = GetPendingSkills().ToString();
            lblStat4Value.Text = GetTotalExchanges().ToString();
        }


        private int GetTotalUsers()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role != 'Admin'";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
            catch
            {
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }

        private int GetPendingMentors()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role = 'Mentor' AND IsApproved = 0 AND IsBlocked = 0";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
            catch
            {
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }

        private int GetPendingSkills()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Skills WHERE IsApproved = 0";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
            catch
            {
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }

        private int GetTotalExchanges()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE Status IN ('Pending', 'Accepted', 'Rejected')";
                SqlCommand cmd = new SqlCommand(query, conn);
                return (int)cmd.ExecuteScalar();
            }
            catch
            {
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}