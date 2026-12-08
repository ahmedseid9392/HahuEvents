using HahuEvents.Desktop.DTOs;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly AuthApiService? _authApiService;
        private readonly ReportApiService? _reportApiService;
        private Panel? _pnlReports;
        private DataGridView? _dgvReports;
        private Label? _lblReportSummary;

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        public AdminDashboardForm(
            AuthApiService authApiService,
            ReportApiService reportApiService)
            : this()
        {
            _authApiService = authApiService;
            _reportApiService = reportApiService;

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

            button4.Click += button4_Click;
            BuildReportsPanel();
        }

        private void BuildReportsPanel()
        {
            _pnlReports = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Name = "pnlReports",
                Visible = false
            };

            var lblTitle = new Label
            {
                Text = "System Reports",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(400, 30)
            };

            var lblSubtitle = new Label
            {
                Text = "Registration and attendance totals across all events.",
                ForeColor = Color.FromArgb(102, 112, 133),
                Location = new Point(22, 50),
                Size = new Size(700, 22)
            };

            _lblReportSummary = new Label
            {
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(22, 80),
                Size = new Size(780, 24)
            };

            _dgvReports = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                    | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Location = new Point(22, 115),
                MultiSelect = false,
                Name = "dgvReports",
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(780, 330)
            };
            _dgvReports.Columns.Add("colReportEvent", "Event");
            _dgvReports.Columns.Add("colReportOrganizer", "Organizer");
            _dgvReports.Columns.Add("colReportRegistrations", "Registrations");
            _dgvReports.Columns.Add("colReportPresent", "Present");
            _dgvReports.Columns.Add("colReportAbsent", "Absent");
            _dgvReports.Columns.Add("colReportNotMarked", "Not Marked");
            _dgvReports.Columns.Add("colReportRate", "Attendance Rate");
            _dgvReports.Columns.Add("colReportStatus", "Event Status");

            _pnlReports.Controls.Add(lblTitle);
            _pnlReports.Controls.Add(lblSubtitle);
            _pnlReports.Controls.Add(_lblReportSummary);
            _pnlReports.Controls.Add(_dgvReports);

            pnlContent.Controls.Add(_pnlReports);
            _pnlReports.BringToFront();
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

        private async void button4_Click(object? sender, EventArgs e)
        {
            ShowReportsView();
            await LoadSystemReportsAsync();
        }

        private void ShowReportsView()
        {
            pnlALLEvents.Visible = false;
            if (_pnlReports is not null)
            {
                _pnlReports.Visible = true;
                _pnlReports.BringToFront();
            }

            label2.Text = "System Reports";
            label3.Text = "Registration and attendance totals across all events";
        }

        private void ShowAllEventsView()
        {
            if (_pnlReports is not null)
                _pnlReports.Visible = false;

            pnlALLEvents.Visible = true;
            label2.Text = "Administrator Dashboard";
            label3.Text = "Monitor events,organizers and system activity";
        }

        private async Task LoadSystemReportsAsync()
        {
            if (_reportApiService is null || _dgvReports is null ||
                _lblReportSummary is null)
            {
                return;
            }

            _dgvReports.Rows.Clear();

            try
            {
                var reports = await _reportApiService.GetSystemAsync();

                foreach (var report in reports)
                {
                    _dgvReports.Rows.Add(
                        report.EventTitle,
                        report.OrganizerName,
                        report.Registrations,
                        report.Present,
                        report.Absent,
                        report.NotMarked,
                        $"{report.AttendanceRate:0.#}%",
                        report.Status);
                }

                int totalRegistrations = reports.Sum(item => item.Registrations);
                int totalPresent = reports.Sum(item => item.Present);
                double attendanceRate = totalRegistrations == 0
                    ? 0
                    : totalPresent * 100.0 / totalRegistrations;

                _lblReportSummary.Text =
                    $"{reports.Count} event(s)   |   " +
                    $"{totalRegistrations} registration(s)   |   " +
                    $"{totalPresent} present   |   " +
                    $"{attendanceRate:0.#}% attendance";
            }
            catch (Exception ex)
            {
                _lblReportSummary.Text = "Could not load reports.";
                MessageBox.Show(
                    $"Could not load system reports:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e) { }
        public void ShowDashboardView() { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) => ShowAllEventsView();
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
