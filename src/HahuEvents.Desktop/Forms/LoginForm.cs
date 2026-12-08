using HahuEvents.Desktop.DTOs;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthApiService _authApiService;
        private readonly EventApiService _eventApiService;
        private readonly RegistrationApiService _registrationApiService;
        private readonly AdminDashboardApiService _adminDashboardApiService;
        private readonly ReportApiService _reportApiService;

        public LoginForm(
            AuthApiService authApiService,
            EventApiService eventApiService,
            RegistrationApiService registrationApiService,
            AdminDashboardApiService adminDashboardApiService,
            ReportApiService reportApiService)
        {
            _authApiService = authApiService;
            _eventApiService = eventApiService;
            _registrationApiService = registrationApiService;
            _adminDashboardApiService = adminDashboardApiService;
            _reportApiService = reportApiService;
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var authentication = await _authApiService.LoginAsync(username, password);
                OpenDashboard(authentication);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                txtPassword.Clear();
            }
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            using var registerForm = new RegisterForm(_authApiService);
            if (registerForm.ShowDialog(this) == DialogResult.OK &&
                registerForm.Authentication is AuthResponseDto authentication)
            {
                OpenDashboard(authentication);
            }
        }

        private void OpenDashboard(AuthResponseDto authentication)
        {
            Form? dashboard = authentication.User.Role.Trim().ToUpperInvariant() switch
            {
                "ORGANIZER" => new OrganizerDashboardForm(
                    _eventApiService,
                    _authApiService,
                    _registrationApiService,
                    _reportApiService)
                {
                    CurrentOrganizerId = authentication.User.Id
                },
                "ADMIN" or "ADMINISTRATOR" => new AdminDashboardForm(
                    _adminDashboardApiService,
                    _eventApiService,
                    _authApiService,
                    _reportApiService),
                _ => null
            };

            if (dashboard is null)
            {
                _authApiService.Logout();
                MessageBox.Show(
                    "This account does not have a supported desktop role.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Hide();
            try
            {
                using (dashboard)
                    dashboard.ShowDialog(this);
            }
            finally
            {
                _authApiService.Logout();
                txtPassword.Clear();
                Show();
                Activate();
            }
        }
    }
}
