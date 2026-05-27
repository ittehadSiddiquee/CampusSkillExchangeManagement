using CampusSkillExchange;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dashboard
{
    public partial class MentorDashboard : Form
    {
        private Mentor mentor;
        public MentorDashboard(Mentor currentmentor)
        {
            InitializeComponent();
            
            this.mentor = currentmentor;
            label2.Text = "Welcome: " + mentor.FullName;
            LoadForm(new MentorHomeDashboard(mentor));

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


       

        private void Dashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new MentorHomeDashboard(mentor));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadForm(new MentorPendingRequest(mentor));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadForm(new MentorMySkills(mentor));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadForm(new MentorMyprofile(mentor));
        }

        private void button5_Click(object sender, EventArgs e)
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

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
    

