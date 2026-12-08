using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DesktopV1.Forms.Route_Management;
using DesktopV1.Forms.Bus_Management;
using DesktopV1.Forms.Booking_Management;

namespace DesktopV1.Forms.AdminLoginDashboard
{
    public partial class AdminDashBoardForm : Form
    {
        public AdminDashBoardForm()
        {
            InitializeComponent();
            lblDashboardTitle.Anchor = AnchorStyles.Top;
            btnManageRoutes.Anchor = AnchorStyles.None; btnManageBuses.Anchor = AnchorStyles.None;
            btnViewBooking.Anchor = AnchorStyles.None; btnLogOut.Anchor = AnchorStyles.None;
            btnManageRoutes.Click += (_, _) => { using var f = new RouteManagementForm(); f.ShowDialog(this); };
            btnManageBuses.Click += (_, _) => { using var f = new BusManagementForm(); f.ShowDialog(this); };
            btnViewBooking.Click += (_, _) => { using var f = new BookingManagementForm(); f.ShowDialog(this); };
            btnLogOut.Click += (_, _) => Close();
        }
    }
}
