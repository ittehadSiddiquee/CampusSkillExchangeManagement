using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CampusSkillExchange
{
    public partial class AllUsers : Form
    {
        private Admin admin;
        public AllUsers(Admin admin)
        {
            InitializeComponent();
            LoadAllUsers();
            this.admin = admin;
        }


        private void LoadAllUsers()
        {
            flowUsers.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Role != 'Admin' AND IsApproved = 1 ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Panel userCard = new Panel();
                    userCard.BackColor = Color.White;
                    userCard.Size = new Size(720, 100);
                    userCard.Margin = new Padding(0, 0, 0, 10);

                    Label lblName = new Label();
                    lblName.Text = "Name: " + reader["FullName"].ToString();
                    lblName.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblName.Location = new Point(15, 15);
                    lblName.Size = new Size(400, 25);
                    userCard.Controls.Add(lblName);

                    Label lblEmail = new Label();
                    lblEmail.Text = "Email: " + reader["Email"].ToString();
                    lblEmail.Font = new Font("Arial", 10);
                    lblEmail.Location = new Point(15, 45);
                    lblEmail.Size = new Size(400, 20);
                    userCard.Controls.Add(lblEmail);

                    Label lblRole = new Label();
                    lblRole.Text = "Role: " + reader["Role"].ToString();
                    lblRole.Font = new Font("Arial", 10);
                    lblRole.Location = new Point(15, 70);
                    lblRole.Size = new Size(200, 20);
                    userCard.Controls.Add(lblRole);

                    int userId = Convert.ToInt32(reader["UserID"]);

                    Button btnDelete = new Button();
                    btnDelete.Text = "Delete";
                    btnDelete.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnDelete.BackColor = Color.Red;
                    btnDelete.ForeColor = Color.White;
                    btnDelete.Location = new Point(620, 35);
                    btnDelete.Size = new Size(80, 30);
                    btnDelete.Click += new EventHandler((s, ev) => {
                        DeleteUser(userId);
                    });
                    userCard.Controls.Add(btnDelete);

                    flowUsers.Controls.Add(userCard);
                }

                reader.Close();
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

        private void DeleteUser(int userId)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this user? This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection(BaseUser.connectionString);
                try
                {
                    conn.Open();

                    string query = "DELETE FROM Users WHERE UserID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", userId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadAllUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}