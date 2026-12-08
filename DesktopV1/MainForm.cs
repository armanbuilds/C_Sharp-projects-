using DesktopV1.Forms.AdminLogin;
using DesktopV1.Forms.Passenger;

namespace DesktopV1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            adminButton_Click.Anchor = AnchorStyles.None;
            btnPassenger_Click.Anchor = AnchorStyles.None;
            lblTitle.Anchor = AnchorStyles.Top;
        }

        private void adminButton_Click_Click(object sender, EventArgs e)
        {
            using var loginForm = new AdminLoginForm();
            loginForm.ShowDialog(this);
        }

        private void btnPassenger_Click_Click(object sender, EventArgs e)
        {
            using var passengerForm = new PassengerHomeForm();
            passengerForm.ShowDialog(this);
        }
    }
}
