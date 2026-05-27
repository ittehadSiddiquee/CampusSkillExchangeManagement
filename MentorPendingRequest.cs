using CampusSkillExchange;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace dashboard
{
    public partial class MentorPendingRequest : Form
    {
        private Mentor mentor;

        public MentorPendingRequest(Mentor currentmentor)
        {
            InitializeComponent();
            this.mentor = currentmentor;
            LoadPendingRequest();
        }

        private void LoadPendingRequest()
        {
            flowLayoutPanel1.Controls.Clear();

            SqlConnection conn = new SqlConnection(BaseUser.connectionString);
            try
            {
                conn.Open();
                string query = @"SELECT er.*, u.FullName as StudentName, u.Email as StudentEmail 
                               FROM ExchangeRequests er 
                               INNER JOIN Users u ON er.StudentID = u.UserID 
                               WHERE er.MentorID = @ID AND er.Status = 'Pending' 
                               ORDER BY er.RequestDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", mentor.UserID);
                SqlDataReader reader = cmd.ExecuteReader();

                bool hasRequests = false;

                while (reader.Read())
                {
                    hasRequests = true;

                    Panel requestCard = new Panel();
                    requestCard.BackColor = Color.White;
                    requestCard.Size = new Size(800, 160);
                    requestCard.Margin = new Padding(0, 0, 0, 10);
                    requestCard.BorderStyle = BorderStyle.FixedSingle;

                    Label lblSkill = new Label();
                    lblSkill.Text = "📚 Skill: " + reader["SkillRequested"].ToString();
                    lblSkill.Font = new Font("Arial", 12, FontStyle.Bold);
                    lblSkill.Location = new Point(15, 15);
                    lblSkill.Size = new Size(500, 25);
                    requestCard.Controls.Add(lblSkill);

                    Label lblStudent = new Label();
                    lblStudent.Text = "👤 Student: " + reader["StudentName"].ToString();
                    lblStudent.Font = new Font("Arial", 10);
                    lblStudent.Location = new Point(15, 45);
                    lblStudent.Size = new Size(400, 20);
                    requestCard.Controls.Add(lblStudent);

                    Label lblEmail = new Label();
                    lblEmail.Text = "📧 Email: " + reader["StudentEmail"].ToString();
                    lblEmail.Font = new Font("Arial", 9);
                    lblEmail.ForeColor = Color.Gray;
                    lblEmail.Location = new Point(15, 70);
                    lblEmail.Size = new Size(400, 20);
                    requestCard.Controls.Add(lblEmail);

                    Label lblMessage = new Label();
                    lblMessage.Text = "💬 Message: " + reader["RequestMessage"].ToString();
                    lblMessage.Font = new Font("Arial", 9);
                    lblMessage.Location = new Point(15, 95);
                    lblMessage.Size = new Size(850, 20);
                    requestCard.Controls.Add(lblMessage);

                    int requestId = Convert.ToInt32(reader["RequestID"]);

                    Button btnAccept = new Button();
                    btnAccept.Text = "✓ Accept";
                    btnAccept.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnAccept.BackColor = Color.Green;
                    btnAccept.ForeColor = Color.White;
                    btnAccept.Location = new Point(535, 120);
                    btnAccept.Size = new Size(80, 30);
                    btnAccept.Cursor = Cursors.Hand;
                    btnAccept.Click += new EventHandler((s, ev) => {
                        ShowAcceptDialog(requestId);
                    });
                    requestCard.Controls.Add(btnAccept);

                    Button btnReject = new Button();
                    btnReject.Text = "✗ Reject";
                    btnReject.Font = new Font("Arial", 9, FontStyle.Bold);
                    btnReject.BackColor = Color.Red;
                    btnReject.ForeColor = Color.White;
                    btnReject.Location = new Point(625, 120);
                    btnReject.Size = new Size(80, 30);
                    btnReject.Cursor = Cursors.Hand;
                    btnReject.Click += new EventHandler((s, ev) => {
                        HandleRequest(requestId, "Rejected", "");
                    });
                    requestCard.Controls.Add(btnReject);

                    flowLayoutPanel1.Controls.Add(requestCard);
                }

                reader.Close();

                if (!hasRequests)
                {
                    Label lblNoRequests = new Label();
                    lblNoRequests.Text = "✓ No pending requests at the moment!";
                    lblNoRequests.Font = new Font("Arial", 13);
                    lblNoRequests.ForeColor = Color.Green;
                    lblNoRequests.AutoSize = true;
                    lblNoRequests.Margin = new Padding(20);
                    flowLayoutPanel1.Controls.Add(lblNoRequests);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message, "Error");
            }
            finally
            {
                conn.Close();
            }
        }

        private void ShowAcceptDialog(int requestId)
        {
            Form acceptForm = new Form();
            acceptForm.Text = "Accept Request - Send Message to Student";
            acceptForm.Size = new Size(500, 380);
            acceptForm.StartPosition = FormStartPosition.CenterParent;
            acceptForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            acceptForm.MaximizeBox = false;
            acceptForm.MinimizeBox = false;

            Label lblInfo = new Label();
            lblInfo.Text = "Enter meeting details for the student:";
            lblInfo.Font = new Font("Arial", 11, FontStyle.Bold);
            lblInfo.Location = new Point(20, 20);
            lblInfo.Size = new Size(450, 25);
            acceptForm.Controls.Add(lblInfo);

            Label lblMessage = new Label();
            lblMessage.Text = "Your Message:";
            lblMessage.Font = new Font("Arial", 10, FontStyle.Bold);
            lblMessage.Location = new Point(20, 60);
            lblMessage.Size = new Size(450, 20);
            acceptForm.Controls.Add(lblMessage);

            TextBox txtMessage = new TextBox();
            txtMessage.Font = new Font("Arial", 10);
            txtMessage.Location = new Point(20, 85);
            txtMessage.Size = new Size(440, 120);
            txtMessage.Multiline = true;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Text = "Location: [Enter room/building]\nTime: [Enter date & time]\nAdditional Notes: [Any instructions]";
            acceptForm.Controls.Add(txtMessage);

            Button btnSend = new Button();
            btnSend.Text = "✓ Accept & Send Message";
            btnSend.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSend.BackColor = Color.Green;
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(20, 230);
            btnSend.Size = new Size(440, 45);
            btnSend.Cursor = Cursors.Hand;
            btnSend.Click += new EventHandler((s, ev) => {
                if (string.IsNullOrWhiteSpace(txtMessage.Text))
                {
                    MessageBox.Show("Please enter a message for the student", "Required");
                    return;
                }

                HandleRequest(requestId, "Accepted", txtMessage.Text.Trim());
                acceptForm.Close();
            });
            acceptForm.Controls.Add(btnSend);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Arial", 10);
            btnCancel.BackColor = Color.Gray;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(380, 290);
            btnCancel.Size = new Size(80, 40);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += new EventHandler((s, ev) => {
                acceptForm.Close();
            });
            acceptForm.Controls.Add(btnCancel);

            acceptForm.ShowDialog();
        }

        private void HandleRequest(int requestId, string status, string responseMessage)
        {
            using (SqlConnection conn = new SqlConnection(BaseUser.connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE ExchangeRequests SET Status = @Status, ResponseDate = GETDATE(), ResponseMessage = @ResponseMessage WHERE RequestID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@ResponseMessage", responseMessage ?? "");
                    cmd.Parameters.AddWithValue("@ID", requestId);
                    cmd.ExecuteNonQuery();

                    string message = status == "Accepted"
                        ? "✓ Request accepted! Your message has been sent to the student."
                        : "✓ Request rejected successfully.";

                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadPendingRequest();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
    }
}