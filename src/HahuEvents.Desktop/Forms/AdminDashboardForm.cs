using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly AuthApiService? _authApiService;

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        public AdminDashboardForm(AuthApiService authApiService)
            : this()
        {
            _authApiService = authApiService;

            var logoutButton = new Button
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Firebrick,
                Location = new Point(10, 480),
                Name = "btnLogout",
                Size = new Size(172, 30),
                Text = "Logout",
                TextAlign = ContentAlignment.MiddleLeft
            };
            logoutButton.Click += btnLogout_Click;
            pnlSidebar.Controls.Add(logoutButton);
            FormClosed += (_, _) => _authApiService.Logout();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _authApiService?.Logout();
                Close();
            }
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e) { }
        public void ShowDashboardView() { }
        public void ShowAllEventsView() { }
        private void button4_Click(object? sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button5_Click(object? sender, EventArgs e) { Close(); }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void panel2_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { }
        private void btnReset_Click(object sender, EventArgs e) { }
        private void dgvAllEvents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e) { }
        private void dgvAllEvents_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
