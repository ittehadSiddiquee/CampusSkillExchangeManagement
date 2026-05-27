using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class StudentDashboardHomeForm : Form
    {
        private Student student;

        public StudentDashboardHomeForm(Student student)
        {
            InitializeComponent();
            this.student = student;
           
            LoadDashboardStats();
        }

      

        private void LoadDashboardStats()
        {
            lblStatTotalValue.Text = GetTotalRequests().ToString();
            lblStatPendingValue.Text = GetPendingRequests().ToString();
            lblStatAcceptedValue.Text = GetAcceptedRequests().ToString();
        }

        private int GetTotalRequests()
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE StudentID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", student.UserID);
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
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE StudentID = @ID AND Status = 'Pending'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", student.UserID);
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
                string query = "SELECT COUNT(*) FROM ExchangeRequests WHERE StudentID = @ID AND Status = 'Accepted'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", student.UserID);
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
