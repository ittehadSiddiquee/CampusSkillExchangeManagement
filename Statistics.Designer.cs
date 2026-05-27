namespace CampusSkillExchange
{
    partial class Statistics
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalStudent = new System.Windows.Forms.Label();
            this.lblTotalMentors = new System.Windows.Forms.Label();
            this.lblApprovedSkills = new System.Windows.Forms.Label();
            this.lblPendingRequest = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(203, 41);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(354, 34);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "AdminPanel--Statistics";
            // 
            // lblTotalStudent
            // 
            this.lblTotalStudent.AutoSize = true;
            this.lblTotalStudent.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudent.Location = new System.Drawing.Point(36, 130);
            this.lblTotalStudent.Name = "lblTotalStudent";
            this.lblTotalStudent.Size = new System.Drawing.Size(180, 26);
            this.lblTotalStudent.TabIndex = 5;
            this.lblTotalStudent.Text = "Total Student :";
            // 
            // lblTotalMentors
            // 
            this.lblTotalMentors.AutoSize = true;
            this.lblTotalMentors.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMentors.Location = new System.Drawing.Point(36, 186);
            this.lblTotalMentors.Name = "lblTotalMentors";
            this.lblTotalMentors.Size = new System.Drawing.Size(189, 26);
            this.lblTotalMentors.TabIndex = 6;
            this.lblTotalMentors.Text = "Total Mentors :";
            // 
            // lblApprovedSkills
            // 
            this.lblApprovedSkills.AutoSize = true;
            this.lblApprovedSkills.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedSkills.Location = new System.Drawing.Point(36, 248);
            this.lblApprovedSkills.Name = "lblApprovedSkills";
            this.lblApprovedSkills.Size = new System.Drawing.Size(278, 26);
            this.lblApprovedSkills.TabIndex = 7;
            this.lblApprovedSkills.Text = "Total Approved Skills :";
            // 
            // lblPendingRequest
            // 
            this.lblPendingRequest.AutoSize = true;
            this.lblPendingRequest.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingRequest.Location = new System.Drawing.Point(36, 309);
            this.lblPendingRequest.Name = "lblPendingRequest";
            this.lblPendingRequest.Size = new System.Drawing.Size(218, 26);
            this.lblPendingRequest.TabIndex = 8;
            this.lblPendingRequest.Text = "Pending Request :";
            // 
            // Statistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1100, 800);
            this.Controls.Add(this.lblPendingRequest);
            this.Controls.Add(this.lblApprovedSkills);
            this.Controls.Add(this.lblTotalMentors);
            this.Controls.Add(this.lblTotalStudent);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Statistics";
            this.Text = "Statistics";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalStudent;
        private System.Windows.Forms.Label lblTotalMentors;
        private System.Windows.Forms.Label lblApprovedSkills;
        private System.Windows.Forms.Label lblPendingRequest;
    }
}