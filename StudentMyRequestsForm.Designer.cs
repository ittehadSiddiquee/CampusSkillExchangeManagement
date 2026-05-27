namespace CampusSkillExchange
{
    partial class StudentMyRequestsForm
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
            this.flowPanelRequests = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMyRequestsTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // flowPanelRequests
            // 
            this.flowPanelRequests.AutoScroll = true;
            this.flowPanelRequests.BackColor = System.Drawing.Color.Transparent;
            this.flowPanelRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowPanelRequests.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPanelRequests.Location = new System.Drawing.Point(25, 69);
            this.flowPanelRequests.Name = "flowPanelRequests";
            this.flowPanelRequests.Size = new System.Drawing.Size(980, 619);
            this.flowPanelRequests.TabIndex = 3;
            this.flowPanelRequests.WrapContents = false;
            // 
            // lblMyRequestsTitle
            // 
            this.lblMyRequestsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMyRequestsTitle.Font = new System.Drawing.Font("Lucida Bright", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMyRequestsTitle.Location = new System.Drawing.Point(20, 22);
            this.lblMyRequestsTitle.Name = "lblMyRequestsTitle";
            this.lblMyRequestsTitle.Size = new System.Drawing.Size(642, 32);
            this.lblMyRequestsTitle.TabIndex = 2;
            this.lblMyRequestsTitle.Text = "My Learning Requests";
            // 
            // StudentMyRequestsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(1082, 753);
            this.ControlBox = false;
            this.Controls.Add(this.flowPanelRequests);
            this.Controls.Add(this.lblMyRequestsTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StudentMyRequestsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "MyRequest";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanelRequests;
        private System.Windows.Forms.Label lblMyRequestsTitle;
    }
}