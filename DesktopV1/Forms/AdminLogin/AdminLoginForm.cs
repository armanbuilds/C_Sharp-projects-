using DesktopV1.Forms.AdminLoginDashboard;
using Project_02_nov.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesktopV1.Forms.AdminLogin
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
            lblLoginTitle.Anchor = AnchorStyles.Top;
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogin.Anchor = AnchorStyles.Bottom;
            btnCancel.Anchor = AnchorStyles.Bottom;
            btnLogin.Click += LoginButton_Click;
            btnCancel.Click += CancelButton_Click;
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            var adminService = new AdminService();

            if (!adminService.ValidatePassword(txtPassword.Text.Trim()))
            {
                MessageBox.Show("Incorrect password. Try again.", "Login failed");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Hide();

            using (var dashboard = new AdminDashBoardForm())
            {
                dashboard.ShowDialog(this);
            }

            Close();
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            Close();
        }


    }
}
