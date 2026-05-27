namespace CampusSkillExchange
{
    partial class StudentDashboardHomeForm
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
            this.panelStatTotal = new System.Windows.Forms.Panel();
            this.lblStatTotalValue = new System.Windows.Forms.Label();
            this.lblStatTotalTitle = new System.Windows.Forms.Label();
            this.panelStatAccepted = new System.Windows.Forms.Panel();
            this.lblStatAcceptedValue = new System.Windows.Forms.Label();
            this.lblStatAcceptedTitle = new System.Windows.Forms.Label();
            this.panelStatPending = new System.Windows.Forms.Panel();
            this.lblStatPendingValue = new System.Windows.Forms.Label();
            this.lblStatPendingTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelStatTotal.SuspendLayout();
            this.panelStatAccepted.SuspendLayout();
            this.panelStatPending.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelStatTotal
            // 
            this.panelStatTotal.BackColor = System.Drawing.Color.PaleGreen;
            this.panelStatTotal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panelStatTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStatTotal.Controls.Add(this.lblStatTotalValue);
            this.panelStatTotal.Controls.Add(this.lblStatTotalTitle);
            this.panelStatTotal.Location = new System.Drawing.Point(49, 204);
            this.panelStatTotal.Name = "panelStatTotal";
            this.panelStatTotal.Size = new System.Drawing.Size(203, 103);
            this.panelStatTotal.TabIndex = 8;
            // 
            // lblStatTotalValue
            // 
            this.lblStatTotalValue.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblStatTotalValue.Location = new System.Drawing.Point(19, 49);
            this.lblStatTotalValue.Name = "lblStatTotalValue";
            this.lblStatTotalValue.Size = new System.Drawing.Size(84, 40);
            this.lblStatTotalValue.TabIndex = 1;
            this.lblStatTotalValue.Text = "0";
            // 
            // lblStatTotalTitle
            // 
            this.lblStatTotalTitle.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatTotalTitle.Location = new System.Drawing.Point(3, 11);
            this.lblStatTotalTitle.Name = "lblStatTotalTitle";
            this.lblStatTotalTitle.Size = new System.Drawing.Size(197, 38);
            this.lblStatTotalTitle.TabIndex = 0;
            this.lblStatTotalTitle.Text = "Total Requests:";
            // 
            // panelStatAccepted
            // 
            this.panelStatAccepted.BackColor = System.Drawing.Color.NavajoWhite;
            this.panelStatAccepted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStatAccepted.Controls.Add(this.lblStatAcceptedValue);
            this.panelStatAccepted.Controls.Add(this.lblStatAcceptedTitle);
            this.panelStatAccepted.Location = new System.Drawing.Point(538, 204);
            this.panelStatAccepted.Name = "panelStatAccepted";
            this.panelStatAccepted.Size = new System.Drawing.Size(203, 103);
            this.panelStatAccepted.TabIndex = 10;
            // 
            // lblStatAcceptedValue
            // 
            this.lblStatAcceptedValue.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatAcceptedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblStatAcceptedValue.Location = new System.Drawing.Point(36, 44);
            this.lblStatAcceptedValue.Name = "lblStatAcceptedValue";
            this.lblStatAcceptedValue.Size = new System.Drawing.Size(68, 47);
            this.lblStatAcceptedValue.TabIndex = 1;
            this.lblStatAcceptedValue.Text = "0";
            // 
            // lblStatAcceptedTitle
            // 
            this.lblStatAcceptedTitle.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatAcceptedTitle.Location = new System.Drawing.Point(26, 11);
            this.lblStatAcceptedTitle.Name = "lblStatAcceptedTitle";
            this.lblStatAcceptedTitle.Size = new System.Drawing.Size(159, 38);
            this.lblStatAcceptedTitle.TabIndex = 0;
            this.lblStatAcceptedTitle.Text = "Accepted:";
            // 
            // panelStatPending
            // 
            this.panelStatPending.AutoSize = true;
            this.panelStatPending.BackColor = System.Drawing.Color.Aquamarine;
            this.panelStatPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStatPending.Controls.Add(this.lblStatPendingValue);
            this.panelStatPending.Controls.Add(this.lblStatPendingTitle);
            this.panelStatPending.Location = new System.Drawing.Point(278, 202);
            this.panelStatPending.Name = "panelStatPending";
            this.panelStatPending.Size = new System.Drawing.Size(203, 103);
            this.panelStatPending.TabIndex = 9;
            // 
            // lblStatPendingValue
            // 
            this.lblStatPendingValue.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatPendingValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblStatPendingValue.Location = new System.Drawing.Point(17, 46);
            this.lblStatPendingValue.Name = "lblStatPendingValue";
            this.lblStatPendingValue.Size = new System.Drawing.Size(76, 40);
            this.lblStatPendingValue.TabIndex = 1;
            this.lblStatPendingValue.Text = "0";
            // 
            // lblStatPendingTitle
            // 
            this.lblStatPendingTitle.Font = new System.Drawing.Font("Lucida Bright", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatPendingTitle.Location = new System.Drawing.Point(21, 13);
            this.lblStatPendingTitle.Name = "lblStatPendingTitle";
            this.lblStatPendingTitle.Size = new System.Drawing.Size(137, 38);
            this.lblStatPendingTitle.TabIndex = 0;
            this.lblStatPendingTitle.Text = "Pending:";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Lucida Bright", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(52, 120);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 55);
            this.lblTitle.TabIndex = 11;
            this.lblTitle.Text = "DashBoard";
            // 
            // StudentDashboardHomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(1100, 800);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelStatTotal);
            this.Controls.Add(this.panelStatAccepted);
            this.Controls.Add(this.panelStatPending);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StudentDashboardHomeForm";
            this.Text = "Dashboard";
            this.panelStatTotal.ResumeLayout(false);
            this.panelStatAccepted.ResumeLayout(false);
            this.panelStatPending.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelStatTotal;
        private System.Windows.Forms.Label lblStatTotalValue;
        private System.Windows.Forms.Label lblStatTotalTitle;
        private System.Windows.Forms.Panel panelStatAccepted;
        private System.Windows.Forms.Label lblStatAcceptedValue;
        private System.Windows.Forms.Label lblStatAcceptedTitle;
        private System.Windows.Forms.Panel panelStatPending;
        private System.Windows.Forms.Label lblStatPendingValue;
        private System.Windows.Forms.Label lblStatPendingTitle;
        private System.Windows.Forms.Label lblTitle;
    }
}