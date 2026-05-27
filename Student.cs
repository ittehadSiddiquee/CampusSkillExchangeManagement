using System;
using System.Data.SqlClient;

namespace CampusSkillExchange
{
    public class Student : BaseUser
    {
        public Student()
        {
        }

        public Student(int id, string name, string email, string phone, bool approved, bool blocked)
        {
            UserID = id;
            FullName = name;
            Email = email;
            Phone = phone;
            Role = "Student";
            IsApproved = approved;
            IsBlocked = blocked;
        }

        public override void OpenDashboard()
        {
            StudentDashboard dashboard = new StudentDashboard(this);
            dashboard.Show();
        }
    }

}