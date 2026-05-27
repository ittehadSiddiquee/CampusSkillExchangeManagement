using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class StudentDashboard : Form
    {
        private Student student;

        public StudentDashboard(Student currentStudent)
        {
            InitializeComponent();
            student = currentStudent;

            lblWelcome.Text = "Welcome: " + student.FullName;

           
            LoadForm(new StudentDashboardHomeForm(student));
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
            LoadForm(new StudentDashboardHomeForm(student));
        }

        private void btnFindMentors_Click(object sender, EventArgs e)
        {
            LoadForm(new StudentFindMentorsForm(student));
        }

        private void btnMyRequests_Click(object sender, EventArgs e)
        {
            LoadForm(new StudentMyRequestsForm(student));
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadForm(new StudentProfileForm(student, lblWelcome));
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

        private void makeupLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
