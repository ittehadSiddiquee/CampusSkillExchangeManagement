using System;
using System.Data.SqlClient;

namespace CampusSkillExchange
{
    public class Admin : BaseUser
    {
        public Admin()
        {
        }

        public Admin(int id, string name, string email, string phone, bool approved, bool blocked)
        {
            UserID = id;
            FullName = name;
            Email = email;
            Phone = phone;
            Role = "Admin";
            IsApproved = approved;
            IsBlocked = blocked;
        }

        public override void OpenDashboard()
        {
            AdminDashboard dashboard = new AdminDashboard(this);
            dashboard.Show();
        }
    }
}
