using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class PendingSkills : Form
    {
        private Admin admin;
        public PendingSkills(Admin currentAdmin)
        {
            InitializeComponent();
            this.admin = currentAdmin;
            LoadPendingSkills();
        }

        

        private void LoadPendingSkills()
        {
            flowSkills.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = @"SELECT s.SkillID, s.SkillName, s.SkillCategory, s.ExperienceLevel, 
                               u.FullName as MentorName, u.Email as MentorEmail 
                               FROM Skills s 
                               INNER JOIN Users u ON s.UserID = u.UserID 
                               WHERE s.IsApproved = 0 
                               ORDER BY s.SkillID DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                bool hasSkills = false;

                while (reader.Read())
                {
                    hasSkills = true;
                    Panel skillCard = new Panel();
                    skillCard.BackColor = Color.White;
                    skillCard.Size = new Size(720, 120);
                    skillCard.Margin = new Padding(0, 0, 0, 10);

                    Label lblSkill = new Label();
                    lblSkill.Text = "📚 Skill: " + reader["SkillName"].ToString();
                    lblSkill.Font = new Font("Arial", 13, FontStyle.Bold);
                    lblSkill.Location = new Point(15, 15);
                    lblSkill.Size = new Size(500, 25);
                    skillCard.Controls.Add(lblSkill);

                    Label lblMentor = new Label();
                    lblMentor.Text = "Mentor: " + reader["MentorName"].ToString();
                    lblMentor.Font = new Font("Arial", 10);
                    lblMentor.Location = new Point(15, 45);
                    lblMentor.Size = new Size(400, 20);
                    skillCard.Controls.Add(lblMentor);

                    Label lblEmail = new Label();
                    lblEmail.Text = "Email: " + reader["MentorEmail"].ToString();
                    lblEmail.Font = new Font("Arial", 9);
                    lblEmail.ForeColor = Color.Gray;
                    lblEmail.Location = new Point(15, 70);
                    lblEmail.Size = new Size(400, 20);
                    skillCard.Controls.Add(lblEmail);

                    int skillId = Convert.ToInt32(reader["SkillID"]);

                    Button btnApprove = new Button();
                    btnApprove.Text = "✓ Approve";
                    btnApprove.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnApprove.BackColor = Color.Green;
                    btnApprove.ForeColor = Color.White;
                    btnApprove.Location = new Point(530, 75);
                    btnApprove.Size = new Size(85, 30);
                    btnApprove.Click += new EventHandler((s, ev) => {
                        ApproveSkill(skillId);
                    });
                    skillCard.Controls.Add(btnApprove);

                    Button btnReject = new Button();
                    btnReject.Text = "✗ Reject";
                    btnReject.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnReject.BackColor = Color.Red;
                    btnReject.ForeColor = Color.White;
                    btnReject.Location = new Point(625, 75);
                    btnReject.Size = new Size(85, 30);
                    btnReject.Click += new EventHandler((s, ev) => {
                        RejectSkill(skillId);
                    });
                    skillCard.Controls.Add(btnReject);

                    flowSkills.Controls.Add(skillCard);
                }

                reader.Close();

                if (!hasSkills)
                {
                    Label lblNoSkills = new Label();
                    lblNoSkills.Text = "✓ No pending skills to approve!";
                    lblNoSkills.Font = new Font("Arial", 13);
                    lblNoSkills.ForeColor = Color.Green;
                    lblNoSkills.AutoSize = true;
                    lblNoSkills.Margin = new Padding(10);
                    flowSkills.Controls.Add(lblNoSkills);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ApproveSkill(int skillId)
        {
            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "UPDATE Skills SET IsApproved = 1 WHERE SkillID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", skillId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Skill approved successfully! Now visible to students.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingSkills();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void RejectSkill(int skillId)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to reject this skill? It will be deleted.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(BaseUser.connectionString);
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Skills WHERE SkillID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", skillId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Skill rejected and removed!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingSkills();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}
