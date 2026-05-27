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
    public partial class MentorHomeDashboard : Form
    {
        private Mentor mentor;
        public MentorHomeDashboard(Mentor currerntmentor)
        {
            InitializeComponent();
            this.mentor=currerntmentor;
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            label5.Text= GetTotalRequests().ToString();
            label6.Text = GetPendingRequests().ToString();
            label7.Text = GetAcceptedRequests().ToString();

        }

        private int GetTotalRequests()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE MentorID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", mentor.UserID);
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

        private int GetPendingRequests()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE MentorID = @ID AND Status = 'Pending'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", mentor.UserID);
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

        private int GetAcceptedRequests()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE MentorID = @ID AND Status = 'Accepted'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", mentor.UserID);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
