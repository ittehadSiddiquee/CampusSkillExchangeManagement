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
    public partial class MentorMySkills : Form
    {
        private Mentor mentor;
        public MentorMySkills(Mentor currentmentor)
        {
            InitializeComponent();
            this.mentor = currentmentor;
            LoadSkills();
        }

        private void LoadSkills()
        {
            flowLayoutPanel1.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Skills WHERE UserID = @ID ORDER BY IsApproved DESC, SkillID DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", mentor.UserID);
                SqlDataReader reader = cmd.ExecuteReader();

                bool hasSkills = false;

                while (reader.Read())
                {
                    hasSkills = true;

                    Panel skillCard = new Panel();
                    skillCard.BackColor = Color.White;
                    skillCard.Size = new Size(710, 80);
                    skillCard.Margin = new Padding(0, 0, 0, 10); 
                    skillCard.BorderStyle = BorderStyle.FixedSingle;

                    Label lblSkill = new Label();
                    lblSkill.Text = "📚 Skill: " + reader["SkillName"].ToString();
                    lblSkill.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblSkill.Location = new Point(15, 15);
                    lblSkill.Size = new Size(500, 25);
                    skillCard.Controls.Add(lblSkill);

                    bool isApproved = Convert.ToBoolean(reader["IsApproved"]);

                    Label lblStatus = new Label();
                    lblStatus.Text = isApproved ? "✓ Approved - Visible to Students" : "⏳ Waiting for Admin Approval";
                    lblStatus.Font = new Font("Arial", 10);
                    lblStatus.ForeColor = isApproved ? Color.Green : Color.Orange;
                    lblStatus.Location = new Point(15, 45);
                    lblStatus.Size = new Size(500, 20);
                    skillCard.Controls.Add(lblStatus);

                   
                    if (!isApproved)
                    {
                        int skillId = Convert.ToInt32(reader["SkillID"]);

                        Button btnDelete = new Button();
                        btnDelete.Text = "✗ Delete";
                        btnDelete.Font = new Font("Arial", 9, FontStyle.Bold);
                        btnDelete.BackColor = Color.Red;
                        btnDelete.ForeColor = Color.White;
                        btnDelete.Location = new Point(780, 25);
                        btnDelete.Size = new Size(80, 30);
                        btnDelete.Cursor = Cursors.Hand;
                        btnDelete.Click += new EventHandler((s, ev) => {
                            DeleteSkill(skillId);
                        });
                        skillCard.Controls.Add(btnDelete);
                    }

                    flowLayoutPanel1.Controls.Add(skillCard);
                }

                reader.Close();

                
                if (!hasSkills)
                {
                    Label lblNoSkills = new Label();
                    lblNoSkills.Text = "📝 No skills added yet. Click 'Add New Skills' to get started!";
                    lblNoSkills.Font = new Font("Arial", 12);
                    lblNoSkills.ForeColor = Color.Gray;
                    lblNoSkills.AutoSize = true;
                    lblNoSkills.Margin = new Padding(20);
                    flowLayoutPanel1.Controls.Add(lblNoSkills);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading skills: " + ex.Message, "Error");
            }
            finally
            {
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form addForm = new Form();
            addForm.Text = "Add New Skill";
            addForm.Size = new Size(400, 350);
            addForm.StartPosition = FormStartPosition.CenterParent;
            addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            addForm.MaximizeBox = false;
            addForm.MinimizeBox = false;

            Label lblSkill = new Label();
            lblSkill.Text = "Skill Name:";
            lblSkill.Font = new Font("Arial", 10, FontStyle.Bold);
            lblSkill.Location = new Point(20, 20);
            lblSkill.Size = new Size(100, 20);
            addForm.Controls.Add(lblSkill);

            TextBox txtSkill = new TextBox();
            txtSkill.Font = new Font("Arial", 10);
            txtSkill.Location = new Point(20, 50);
            txtSkill.Size = new Size(340, 25);
            addForm.Controls.Add(txtSkill);

            Label lblCategory = new Label();
            lblCategory.Text = "Category:";
            lblCategory.Font = new Font("Arial", 10, FontStyle.Bold);
            lblCategory.Location = new Point(20, 90);
            lblCategory.Size = new Size(100, 20);
            addForm.Controls.Add(lblCategory);

            ComboBox cmbCategory = new ComboBox();
            cmbCategory.Font = new Font("Arial", 10);
            cmbCategory.Location = new Point(20, 120);
            cmbCategory.Size = new Size(340, 25);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] {
                "Programming",
                "Design",
                "Business",
                "Language",
                "Science",
                "Mathematics",
                "Arts",
                "Music",
                "Sports",
                "Other"
            });
            cmbCategory.SelectedIndex = 0;
            addForm.Controls.Add(cmbCategory);

            Label lblLevel = new Label();
            lblLevel.Text = "Experience Level:";
            lblLevel.Font = new Font("Arial", 10, FontStyle.Bold);
            lblLevel.Location = new Point(20, 160);
            lblLevel.Size = new Size(150, 20);
            addForm.Controls.Add(lblLevel);

            ComboBox cmbLevel = new ComboBox();
            cmbLevel.Font = new Font("Arial", 10);
            cmbLevel.Location = new Point(20, 190);
            cmbLevel.Size = new Size(340, 25);
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.Items.AddRange(new object[] {
                "Beginner",
                "Intermediate",
                "Advanced",
                "Expert"
            });
            cmbLevel.SelectedIndex = 0;
            addForm.Controls.Add(cmbLevel);

            Button btnSave = new Button();
            btnSave.Text = "✓ Add Skill";
            btnSave.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSave.BackColor = Color.Green;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 240);
            btnSave.Size = new Size(340, 40);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += new EventHandler((s, ev) => {
                if (string.IsNullOrWhiteSpace(txtSkill.Text))
                {
                    MessageBox.Show("Please enter skill name", "Required");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = @"INSERT INTO Skills (UserID, SkillName, SkillCategory, ExperienceLevel, IsApproved) 
                                       VALUES (@UserID, @Skill, @Category, @Level, 0)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@UserID", mentor.UserID);
                        cmd.Parameters.AddWithValue("@Skill", txtSkill.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Level", cmbLevel.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("✓ Skill added successfully!\n\nYour skill is now waiting for admin approval.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        addForm.Close();
                        LoadSkills();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error");
                    }
                }
            });
            addForm.Controls.Add(btnSave);

            addForm.ShowDialog();
        }

        private void DeleteSkill(int skillId)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this skill?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM Skills WHERE SkillID = @ID AND UserID = @UserID";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", skillId);
                        cmd.Parameters.AddWithValue("@UserID", mentor.UserID);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("✓ Skill deleted successfully!", "Success");
                        LoadSkills();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting skill: " + ex.Message, "Error");
                    }
                }
            }
        }

        
       
    }
    
}

