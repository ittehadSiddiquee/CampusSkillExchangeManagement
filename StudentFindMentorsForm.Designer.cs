namespace CampusSkillExchange
{
    partial class StudentFindMentorsForm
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
            this.flowPanelMentors = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFindMentorsTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // flowPanelMentors
            // 
            this.flowPanelMentors.AutoScroll = true;
            this.flowPanelMentors.BackColor = System.Drawing.Color.Transparent;
            this.flowPanelMentors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowPanelMentors.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPanelMentors.Location = new System.Drawing.Point(20, 122);
            this.flowPanelMentors.Name = "flowPanelMentors";
            this.flowPanelMentors.Size = new System.Drawing.Size(973, 578);
            this.flowPanelMentors.TabIndex = 8;
            this.flowPanelMentors.WrapContents = false;
            // 
            // btnSearch
            // 
            this.btnSearch.AutoSize = true;
            this.btnSearch.BackColor = System.Drawing.Color.SlateBlue;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(738, 61);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(175, 38);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtSearch.Font = new System.Drawing.Font("Arial Narrow", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(20, 61);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(645, 36);
            this.txtSearch.TabIndex = 6;
            // 
            // lblFindMentorsTitle
            // 
            this.lblFindMentorsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFindMentorsTitle.Font = new System.Drawing.Font("Lucida Bright", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFindMentorsTitle.ForeColor = System.Drawing.Color.Black;
            this.lblFindMentorsTitle.Location = new System.Drawing.Point(35, 9);
            this.lblFindMentorsTitle.Name = "lblFindMentorsTitle";
            this.lblFindMentorsTitle.Size = new System.Drawing.Size(463, 49);
            this.lblFindMentorsTitle.TabIndex = 5;
            this.lblFindMentorsTitle.Text = "Find Mentors";
            // 
            // StudentFindMentorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(1082, 753);
            this.ControlBox = false;
            this.Controls.Add(this.flowPanelMentors);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblFindMentorsTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StudentFindMentorsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FindMentors";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanelMentors;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFindMentorsTitle;
    }
}