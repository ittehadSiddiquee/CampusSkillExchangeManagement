using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CampusSkillExchange
{
   
    public partial class AdminDashboard : Form
    {
        private Admin admin;
        public AdminDashboard(Admin currentAdmin)
        {
            admin = currentAdmin;
           
            InitializeComponent();
            LoadForm(new AdminHomeDashboard(admin));
        }

        private void LoadForm(Form form)
        {
            if (mainPanel.Controls.Count > 0)
                mainPanel.Controls.RemoveAt(0);

            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(form);
            mainPanel.Tag = form;
            form.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new AdminHomeDashboard(admin));
        }

        private void btnAllUser_Click(object sender, EventArgs e)
        {
            LoadForm(new AllUsers(admin));
        }

        private void btnPendingMentor_Click(object sender, EventArgs e)
        {
            LoadForm(new PendingMentors(admin));
        }

        private void btnPendingSkills_Click(object sender, EventArgs e)
        {
            LoadForm(new PendingSkills(admin));
        }

        private void btnStatictics_Click(object sender, EventArgs e)
        {
            LoadForm(new Statistics(admin));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Do you want to logout?",
               "Confirm",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }
    }
}
