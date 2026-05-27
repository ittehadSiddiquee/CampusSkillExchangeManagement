namespace CampusSkillExchange
{
    partial class PendingSkills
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
            this.flowSkills = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(21, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(324, 33);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Pending Skills Approval:";
            // 
            // flowSkills
            // 
            this.flowSkills.AutoScroll = true;
            this.flowSkills.BackColor = System.Drawing.Color.Transparent;
            this.flowSkills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowSkills.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowSkills.Location = new System.Drawing.Point(26, 66);
            this.flowSkills.Name = "flowSkills";
            this.flowSkills.Size = new System.Drawing.Size(974, 681);
            this.flowSkills.TabIndex = 3;
            this.flowSkills.WrapContents = false;
            // 
            // PendingSkills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(1100, 800);
            this.Controls.Add(this.flowSkills);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PendingSkills";
            this.Text = "PendingSkills";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flowSkills;
    }
}