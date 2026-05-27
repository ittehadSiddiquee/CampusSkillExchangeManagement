using System;
using System.Data.SqlClient;

namespace CampusSkillExchange
{
   
    public class BaseUser
    {
        
        public int UserID;
        public string FullName;
        public string Email;
        public string Phone;
        public string Role;
        public bool IsApproved;
        public bool IsBlocked;

       
        public static string connectionString = @"Data Source=SHIBLEE\SQLEXPRESS;Initial Catalog=CampusSkillExchange;Integrated Security=True;TrustServerCertificate=True";

       
        public BaseUser()
        {
        }

     
        public BaseUser(int id, string name, string email, string phone, string role, bool approved, bool blocked)
        {
            UserID = id;
            FullName = name;
            Email = email;
            Phone = phone;
            Role = role;
            IsApproved = approved;
            IsBlocked = blocked;
        }

       
        public virtual void OpenDashboard()
        {
           
        }

        
        public bool UpdateProfile(string newName, string newPhone)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                string query = "UPDATE Users SET FullName = @Name, Phone = @Phone WHERE UserID = @ID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@Phone", newPhone);
                cmd.Parameters.AddWithValue("@ID", UserID);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    FullName = newName;
                    Phone = newPhone;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}