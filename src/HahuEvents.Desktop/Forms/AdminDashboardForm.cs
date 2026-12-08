using HahuEvents.Desktop.DTOs;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly AdminDashboardApiService? _adminDashboardApiService;
        private readonly EventApiService? _eventApiService;
        private readonly AuthApiService? _authApiService;
        private readonly Panel _organizersPanel = new();
        private readonly Panel _infoPanel = new();
        private readonly DataGridView _organizersGrid = new();
        private readonly Label _infoLabel = new();
        private List<EventDto> _allEvents = new();
        private List<EventDto> _dashboardEvents = new();
        private bool _allEventsLoaded;

        public AdminDashboardForm()
        {
            InitializeComponent();
            ConfigureAdditionalViews();
            button4.Click += button4_Click;
            button5.Click += button5_Click;
            dgvAllEvents.CellContentClick += dgvAllEvents_CellContentClick;
            dgvAllEvents.CellFormatting += dgvAllEvents_CellFormatting;
            cmbStatusFilter.SelectedIndex = 0;
            cmbOrganizerFilter.Items.Add("All");
            cmbOrganizerFilter.SelectedIndex = 0;
            dtpStartDate.ShowCheckBox = true;
            dtpStartDate.Checked = false;
            dtpEndDate.ShowCheckBox = true;
            dtpEndDate.Checked = false;
        }

        public AdminDashboardForm(
            AdminDashboardApiService adminDashboardApiService,
            EventApiService eventApiService,
            AuthApiService authApiService)
            : this()
        {
            _adminDashboardApiService = adminDashboardApiService;
            _eventApiService = eventApiService;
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

        private void ConfigureAdditionalViews()
        {
            _organizersPanel.BackColor = Color.White;
            _organizersPanel.Dock = DockStyle.Fill;
            _organizersPanel.Padding = new Padding(18);
            _organizersGrid.AllowUserToAddRows = false;
            _organizersGrid.AllowUserToDeleteRows = false;
            _organizersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _organizersGrid.BackgroundColor = Color.White;
            _organizersGrid.Dock = DockStyle.Fill;
            _organizersGrid.ReadOnly = true;
            _organizersGrid.RowHeadersVisible = false;
            _organizersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _organizersGrid.Columns.Add("Id", "Organizer ID");
            _organizersGrid.Columns.Add("FullName", "Name");
            _organizersGrid.Columns.Add("Username", "Username");
            _organizersGrid.Columns.Add("IsActive", "Status");
            _organizersPanel.Controls.Add(_organizersGrid);
            pnlContent.Controls.Add(_organizersPanel);
            _organizersPanel.Visible = false;

            _infoPanel.BackColor = Color.White;
            _infoPanel.Dock = DockStyle.Fill;
            _infoLabel.Dock = DockStyle.Fill;
            _infoLabel.Font = new Font("Segoe UI", 13F);
            _infoLabel.ForeColor = Color.FromArgb(23, 32, 51);
            _infoLabel.TextAlign = ContentAlignment.MiddleCenter;
            _infoPanel.Controls.Add(_infoLabel);
            pnlContent.Controls.Add(_infoPanel);
            _infoPanel.Visible = false;
        }

        private async void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            if (_adminDashboardApiService is null)
                return;

            try
            {
                var dashboard = await _adminDashboardApiService.GetDashboardAsync();
                label5.Text = "Total Events";
                label6.Text = "Total Organizers";
                label7.Text = "Total Participants";
                label8.Text = "Total Registrations";
                label9.Text = dashboard.TotalEvents.ToString();
                label10.Text = dashboard.TotalOrganizers.ToString();
                label11.Text = dashboard.TotalParticipants.ToString();
                label12.Text = dashboard.TotalRegistrations.ToString();
                _dashboardEvents = dashboard.UpcomingAndPublishedEvents;
                ShowDashboardView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load dashboard statistics from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadAllEventsAsync()
        {
            if (_eventApiService is null)
                return;

            try
            {
                _allEvents = await _eventApiService.GetAllAsync();
                _allEventsLoaded = true;
                cmbOrganizerFilter.Items.Clear();
                cmbOrganizerFilter.Items.Add("All");
                foreach (int organizerId in _allEvents
                    .Select(item => item.OrganizerId)
                    .Distinct()
                    .OrderBy(id => id))
                {
                    cmbOrganizerFilter.Items.Add(organizerId.ToString());
                }

                cmbOrganizerFilter.SelectedIndex = 0;
                PopulateEventsGrid(_allEvents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load events from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PopulateEventsGrid(IEnumerable<EventDto> events)
        {
            dgvAllEvents.Rows.Clear();
            foreach (EventDto eventItem in events)
            {
                int rowIndex = dgvAllEvents.Rows.Add(
                    $"EVT-{eventItem.Id:D3}",
                    eventItem.Title,
                    eventItem.OrganizerId,
                    eventItem.EventDate.ToString("MMM dd, yyyy h:mm tt"),
                    eventItem.Location,
                    eventItem.Capacity,
                    eventItem.RegistrationCount,
                    eventItem.Status,
                    "View Details");
                dgvAllEvents.Rows[rowIndex].Tag = eventItem;
            }
        }

        public void ShowDashboardView()
        {
            SetActiveView(pnlALLEvents, button1);
            pnlSummaryCards.Visible = true;
            pnlEventFilters.Visible = false;
            label2.Text = "Administrator Dashboard";
            label3.Text = "Monitor upcoming and published events";
            PopulateEventsGrid(_dashboardEvents);
        }

        public async void ShowAllEventsView()
        {
            SetActiveView(pnlALLEvents, button2);
            pnlSummaryCards.Visible = false;
            pnlEventFilters.Visible = true;
            label2.Text = "All Events";
            label3.Text = "View and filter events across the platform";

            if (!_allEventsLoaded)
                await LoadAllEventsAsync();
            else
                ApplyEventFilters();
        }

        private void SetActiveView(Control view, Button selectedButton)
        {
            pnlALLEvents.Visible = view == pnlALLEvents;
            _organizersPanel.Visible = view == _organizersPanel;
            _infoPanel.Visible = view == _infoPanel;
            foreach (Button button in new[] { button1, button2, button3, button4, button5 })
            {
                bool selected = button == selectedButton;
                button.BackColor = selected ? Color.FromArgb(36, 87, 197) : Color.White;
                button.ForeColor = selected ? Color.White : Color.FromArgb(102, 112, 133);
            }
        }

        private async void ShowOrganizersView()
        {
            SetActiveView(_organizersPanel, button3);
            pnlSummaryCards.Visible = false;
            label2.Text = "Manage Organizers";
            label3.Text = "View organizer accounts";

            if (_adminDashboardApiService is null)
                return;

            try
            {
                var organizers = await _adminDashboardApiService.GetOrganizersAsync();
                _organizersGrid.Rows.Clear();
                foreach (AdminOrganizerDto organizer in organizers)
                {
                    _organizersGrid.Rows.Add(
                        organizer.Id,
                        organizer.FullName,
                        organizer.Username,
                        organizer.IsActive ? "Active" : "Inactive");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load organizers from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowInfoView(string title, string description, Button selectedButton)
        {
            SetActiveView(_infoPanel, selectedButton);
            pnlSummaryCards.Visible = false;
            label2.Text = title;
            label3.Text = description;
            _infoLabel.Text = description;
        }

        private void ApplyEventFilters()
        {
            string searchText = txtSearchEvent.Text.Trim();
            string selectedStatus = cmbStatusFilter.Text;
            string selectedOrganizer = cmbOrganizerFilter.Text;
            var filteredEvents = _allEvents.Where(eventItem =>
                (string.IsNullOrWhiteSpace(searchText) ||
                 eventItem.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                 eventItem.Location.Contains(searchText, StringComparison.OrdinalIgnoreCase)) &&
                (selectedStatus == "All" ||
                 eventItem.Status.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase)) &&
                (selectedOrganizer == "All" ||
                 eventItem.OrganizerId.ToString() == selectedOrganizer) &&
                (!dtpStartDate.Checked ||
                 eventItem.EventDate.Date >= dtpStartDate.Value.Date) &&
                (!dtpEndDate.Checked ||
                 eventItem.EventDate.Date <= dtpEndDate.Value.Date));
            PopulateEventsGrid(filteredEvents);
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

        private void button1_Click(object sender, EventArgs e) => ShowDashboardView();

        private void button2_Click(object sender, EventArgs e) => ShowAllEventsView();

        private void button3_Click(object sender, EventArgs e) => ShowOrganizersView();

        private void button4_Click(object? sender, EventArgs e)
        {
            ShowInfoView(
                "System Reports",
                "Dashboard statistics are available on the Dashboard screen.",
                button4);
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            ShowInfoView(
                "System Settings",
                "There are no system settings to manage yet.",
                button5);
        }

        private void button6_Click(object sender, EventArgs e) => ShowDashboardView();

        private void label1_Click(object sender, EventArgs e) => ShowDashboardView();

        private void label2_Click(object sender, EventArgs e) { }

        private void panel2_Click(object sender, EventArgs e) => ShowAllEventsView();

        private void label6_Click(object sender, EventArgs e) => ShowAllEventsView();

        private void label10_Click(object sender, EventArgs e) => ShowAllEventsView();

        private void btnSearch_Click(object sender, EventArgs e) => ApplyEventFilters();

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchEvent.Clear();
            cmbOrganizerFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            dtpStartDate.Checked = false;
            dtpEndDate.Checked = false;
            ApplyEventFilters();
        }

        private void dgvAllEvents_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dgvAllEvents.Columns[e.ColumnIndex].Name == nameof(colEventDate))
            {
                e.CellStyle.Format = "g";
            }
        }

        private void dgvAllEvents_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvAllEvents.Columns[e.ColumnIndex].Name != nameof(colViewDetails) ||
                dgvAllEvents.Rows[e.RowIndex].Tag is not EventDto eventItem)
            {
                return;
            }

            MessageBox.Show(
                $"{eventItem.Title}\n\nOrganizer ID: {eventItem.OrganizerId}\n" +
                $"Date: {eventItem.EventDate:g}\nLocation: {eventItem.Location}\n" +
                $"Registrations: {eventItem.RegistrationCount}/{eventItem.Capacity}\n" +
                $"Status: {eventItem.Status}",
                "Event Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
