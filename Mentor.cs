using dashboard;
using System;
using System.Data.SqlClient;

namespace CampusSkillExchange
{
    public class Mentor : BaseUser
    {
        public Mentor()
        {
        }

        public Mentor(int id, string name, string email, string phone, bool approved, bool blocked)
        {
            UserID = id;
            FullName = name;
            Email = email;
            Phone = phone;
            Role = "Mentor";
            IsApproved = approved;
            IsBlocked = blocked;
        }

        public override void OpenDashboard()
        {
            MentorDashboard dashboard = new MentorDashboard(this);
            dashboard.Show();
        }
    }
}