namespace DesktopV1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            adminButton_Click = new Button();
            btnPassenger_Click = new Button();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // adminButton_Click
            // 
            adminButton_Click.Location = new Point(290, 190);
            adminButton_Click.Name = "adminButton_Click";
            adminButton_Click.Size = new Size(220, 50);
            adminButton_Click.TabIndex = 0;
            adminButton_Click.Text = "Admin";
            adminButton_Click.UseVisualStyleBackColor = true;
            adminButton_Click.Click += adminButton_Click_Click;
            // 
            // btnPassenger_Click
            // 
            btnPassenger_Click.Location = new Point(290, 279);
            btnPassenger_Click.Name = "btnPassenger_Click";
            btnPassenger_Click.Size = new Size(220, 50);
            btnPassenger_Click.TabIndex = 1;
            btnPassenger_Click.Text = "Browse and Book";
            btnPassenger_Click.UseVisualStyleBackColor = true;
            btnPassenger_Click.Click += btnPassenger_Click_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(152, 44);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(547, 60);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Bus Management System";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitle);
            Controls.Add(btnPassenger_Click);
            Controls.Add(adminButton_Click);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button adminButton_Click;
        private Button btnPassenger_Click;
        private Label lblTitle;
    }
}
