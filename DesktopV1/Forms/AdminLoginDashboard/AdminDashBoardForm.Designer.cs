namespace DesktopV1.Forms.AdminLoginDashboard
{
    partial class AdminDashBoardForm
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
            lblDashboardTitle = new Label();
            btnManageRoutes = new Button();
            btnManageBuses = new Button();
            btnViewBooking = new Button();
            btnLogOut = new Button();
            SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.Location = new Point(150, 25);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(255, 38);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Admin Dashboard";
            // 
            // btnManageRoutes
            // 
            btnManageRoutes.Location = new Point(150, 100);
            btnManageRoutes.Name = "btnManageRoutes";
            btnManageRoutes.Size = new Size(220, 45);
            btnManageRoutes.TabIndex = 1;
            btnManageRoutes.Text = "Manage Routes";
            btnManageRoutes.UseVisualStyleBackColor = true;
            // 
            // btnManageBuses
            // 
            btnManageBuses.Location = new Point(150, 165);
            btnManageBuses.Name = "btnManageBuses";
            btnManageBuses.Size = new Size(220, 45);
            btnManageBuses.TabIndex = 2;
            btnManageBuses.Text = "Manage Buses";
            btnManageBuses.UseVisualStyleBackColor = true;
            // 
            // btnViewBooking
            // 
            btnViewBooking.Location = new Point(150, 230);
            btnViewBooking.Name = "btnViewBooking";
            btnViewBooking.Size = new Size(220, 45);
            btnViewBooking.TabIndex = 3;
            btnViewBooking.Text = "View Booking";
            btnViewBooking.UseVisualStyleBackColor = true;
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(190, 325);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(140, 40);
            btnLogOut.TabIndex = 4;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            // 
            // AdminDashBoardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogOut);
            Controls.Add(btnViewBooking);
            Controls.Add(btnManageBuses);
            Controls.Add(btnManageRoutes);
            Controls.Add(lblDashboardTitle);
            Name = "AdminDashBoardForm";
            Text = "AdminDashBoard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDashboardTitle;
        private Button btnManageRoutes;
        private Button btnManageBuses;
        private Button btnViewBooking;
        private Button btnLogOut;
    }
}