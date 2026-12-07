using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class LoginForm : Form
    {
        private readonly EventApiService _eventApiService;

        public LoginForm(EventApiService eventApiService)
        {
            _eventApiService = eventApiService;
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            try
            {
                using var dashboard = new OrganizerDashboardForm(_eventApiService);
                dashboard.CurrentOrganizerId = 1;
                dashboard.ShowDialog();
            }
            finally
            {
                txtPassword.Clear();
                Show();
            }
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            using var registerForm = new RegisterForm();
            Hide();
            registerForm.ShowDialog();
            Show();
        }
    }
}
