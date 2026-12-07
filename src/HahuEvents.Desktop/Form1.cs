using HahuEvents.Desktop.Models;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop
{
    public partial class Form1 : Form
    {
        private const string UsernamePlaceholder = "Enter your username";
        private const string PasswordPlaceholder = "Enter your password";
        private readonly Color placeholderColor = Color.FromArgb(133, 139, 150);
        private readonly Color activeTextColor = Color.FromArgb(23, 28, 39);
        private bool isPasswordPlaceholderActive = true;
        private readonly EventApiService _eventApiService;

        public Form1(EventApiService eventApiService)
        {
            _eventApiService = eventApiService;
            InitializeComponent();
            ApplyRoundedCorners();
        }

        private async Task TestApiConnectionAsync()
        {
            try
            {
                var events = await _eventApiService.GetAllAsync();
                MessageBox.Show($"API connected successfully!\nTotal events: {events.Count}",
                    "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"API connection failed:\n{ex.Message}",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task TestEventCrudAsync()
        {
            try
            {
                var createdEvent = await _eventApiService.CreateAsync(new CreateEventDto
                {
                    Title = "Desktop API Test",
                    Description = "Testing event creation from WinForms",
                    EventDate = DateTime.Now.AddDays(10),
                    Location = "Debre Birhan",
                    Capacity = 100,
                    Status = "Pending",
                    OrganizerId = 1
                });

                if (createdEvent == null) throw new Exception("Event creation returned no data.");
                int eventId = createdEvent.Id;

                var foundEvent = await _eventApiService.GetByIdAsync(eventId);
                if (foundEvent == null) throw new Exception("Created event could not be retrieved.");

                await _eventApiService.UpdateAsync(eventId, new UpdateEventDto
                {
                    Title = "Updated Desktop API Test",
                    Description = "Testing event update from WinForms",
                    EventDate = DateTime.Now.AddDays(15),
                    Location = "Debre Birhan",
                    Capacity = 150,
                    Status = "Published"
                });

                var updatedEvent = await _eventApiService.GetByIdAsync(eventId);
                if (updatedEvent?.Title != "Updated Desktop API Test")
                    throw new Exception("Event update verification failed.");

                await _eventApiService.DeleteAsync(eventId);

                MessageBox.Show("Desktop CRUD test completed successfully!", "Test Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Desktop CRUD test failed:\n{ex.Message}", "Test Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRoundedCorners()
        {
            SetCurvedRegion(pnlMainCard, 20);
            SetCurvedRegion(pnlBrandIcon, 13);
            SetCurvedRegion(pnlEventCard, 13);
            SetCurvedRegion(pnlDateBox, 10);
            SetCurvedRegion(pnlCardLine1, 6);
            SetCurvedRegion(pnlCardLine2, 6);
            SetCurvedRegion(pnlCardLine3, 6);
            SetCurvedRegion(pnlUsernameBorder, 10);
            SetCurvedRegion(pnlPasswordBorder, 10);
            SetCurvedRegion(btnSignIn, 11);
        }

        private static void SetCurvedRegion(Control control, int radius)
        {
            if (control == null) return;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int diameter = radius * 2;
                Rectangle bounds = control.ClientRectangle;
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == UsernamePlaceholder)
            {
                txtUsername.Text = string.Empty;
                txtUsername.ForeColor = activeTextColor;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = UsernamePlaceholder;
                txtUsername.ForeColor = placeholderColor;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (isPasswordPlaceholderActive)
            {
                txtPassword.Text = string.Empty;
                txtPassword.ForeColor = activeTextColor;
                isPasswordPlaceholderActive = false;
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                isPasswordPlaceholderActive = true;
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = PasswordPlaceholder;
                txtPassword.ForeColor = placeholderColor;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (!isPasswordPlaceholderActive)
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnSignIn_Click(object sender, EventArgs e)
        {
            await TestApiConnectionAsync();
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e) { }
    }
}
