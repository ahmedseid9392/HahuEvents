using System.ComponentModel;
using HahuEvents.Desktop.Models;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class OrganizerDashboardForm : Form
    {
        private readonly EventApiService _eventApiService;
        private readonly AuthApiService _authApiService;
        private List<EventDto> _organizerEvents = new();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentOrganizerId { get; set; }

        public OrganizerDashboardForm(
            EventApiService eventApiService,
            AuthApiService authApiService)
        {
            InitializeComponent();
            _eventApiService = eventApiService;
            _authApiService = authApiService;
            ConfigureDashboardAppearance();
            Load += OrganizerDashboardForm_Load;
            FormClosed += (_, _) => _authApiService.Logout();
            dgvMyEvents.CellDoubleClick += dgvMyEvents_CellDoubleClick;

            cmbStatusFilter.Items.AddRange(new object[] { "All", "Draft", "Published", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            dgvMyEvents.AllowUserToAddRows = false;
            dgvMyEvents.ReadOnly = true;
            dgvMyEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyEvents.MultiSelect = false;
            dgvMyEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void OrganizerDashboardForm_Load(object? sender, EventArgs e)
        {
            await LoadOrganizerEventsAsync();
        }

        private async Task LoadOrganizerEventsAsync()
        {
            dgvMyEvents.Rows.Clear();
            if (CurrentOrganizerId <= 0)
            {
                MessageBox.Show(
                    "The authenticated organizer ID is invalid.",
                    "Account Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                var allEvents = await _eventApiService.GetAllAsync();
                _organizerEvents = allEvents
                    .Where(item => item.OrganizerId == CurrentOrganizerId)
                    .OrderBy(item => item.EventDate)
                    .ToList();

                foreach (EventDto eventItem in _organizerEvents)
                {
                    int rowIndex = dgvMyEvents.Rows.Add(
                        $"EVT-{eventItem.Id:D3}",
                        eventItem.Title,
                        eventItem.EventDate.ToString("MMM dd, yyyy h:mm tt"),
                        eventItem.Location,
                        eventItem.Capacity,
                        0,
                        eventItem.Status);
                    dgvMyEvents.Rows[rowIndex].Tag = eventItem;
                }

                UpdateSummaryCards(_organizerEvents);
                ApplyEventFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load events from the API:\n{ex.Message}", "API Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummaryCards(IEnumerable<EventDto> events)
        {
            var organizerEvents = events.ToList();
            lblMyEventsCount.Text = organizerEvents.Count.ToString();
            lblPublishedEventsCount.Text = organizerEvents.Count(item => item.Status == "Published").ToString();
            lblTotalRegistrations.Text = "0";
            lblUpcomingEventsCount.Text = organizerEvents.Count(item => item.EventDate >= DateTime.Now).ToString();
        }

        private void ConfigureDashboardAppearance()
        {
            Color canvasColor = Color.FromArgb(245, 247, 251);
            BackColor = canvasColor;
            pnlSidebar.BackColor = Color.White;
            pnlHeader.BackColor = canvasColor;
            pnlSummary.BackColor = canvasColor;
            pnlMyEvents.BackColor = Color.White;

            AddSummaryCard(pnlSummary, 15, "My Events", lblMyEventsCount, "Events you created");
            AddSummaryCard(pnlSummary, 254, "Published Events", lblPublishedEventsCount, "Your live events");
            AddSummaryCard(pnlSummary, 493, "Total Registrations", lblTotalRegistrations, "Across your events");
            AddSummaryCard(pnlSummary, 732, "Upcoming Events", lblUpcomingEventsCount, "Events scheduled");

            lblDashboardTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDashboardTitle.Location = new Point(20, 14);
            lblDashboardTitle.Size = new Size(600, 36);
            lblSubtitle.Location = new Point(22, 52);
            btnLogout.Visible = true;
            btnLogout.ForeColor = Color.FromArgb(170, 55, 55);
            dgvMyEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void ShowDashboardView()
        {
            pnlSummary.Visible = true;
            pnlMyEvents.Location = new Point(225, 252);
            pnlMyEvents.Size = new Size(967, 408);
            pnlMyEvents.Visible = true;
            HideOtherContentPanels();
            lblDashboardTitle.Text = "Organizer Dashboard";
            lblSubtitle.Text = "Manage Events and Participants";
            SetSelectedNavigationButton(btnDashboard);
        }

        private async void ShowMyEventsView()
        {
            pnlSummary.Visible = false;
            pnlMyEvents.Location = new Point(225, 115);
            pnlMyEvents.Size = new Size(967, 545);
            pnlMyEvents.Visible = true;
            HideOtherContentPanels();
            lblDashboardTitle.Text = "My Events";
            lblSubtitle.Text = "View, edit, and manage your events";
            SetSelectedNavigationButton(btnMyEvents);
            await LoadOrganizerEventsAsync();
        }

        private void HideOtherContentPanels()
        {
            pnlRegistrations.Visible = false;
            pnlAttendance.Visible = false;
            pnlReports.Visible = false;
        }

        private void SetSelectedNavigationButton(Button selectedButton)
        {
            Color selectedColor = Color.FromArgb(36, 87, 197);
            Color idleTextColor = Color.FromArgb(91, 111, 145);
            foreach (Button button in new[] { btnDashboard, btnMyEvents, btnCreateEvent, btnRegistrations, btnAttendance, btnMyReports })
            {
                bool selected = button == selectedButton;
                button.BackColor = selected ? selectedColor : Color.White;
                button.ForeColor = selected ? Color.White : idleTextColor;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => ApplyEventFilters();

        private void ApplyEventFilters()
        {
            string searchText = txtSearchEvent.Text.Trim();
            string selectedStatus = cmbStatusFilter.Text;
            foreach (DataGridViewRow row in dgvMyEvents.Rows)
            {
                string title = Convert.ToString(row.Cells["EventTitle"].Value) ?? "";
                string location = Convert.ToString(row.Cells["Location"].Value) ?? "";
                string status = Convert.ToString(row.Cells["Status"].Value) ?? "";
                bool matchesText = string.IsNullOrWhiteSpace(searchText) ||
                    title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    location.Contains(searchText, StringComparison.OrdinalIgnoreCase);
                bool matchesStatus = selectedStatus == "All" || status.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase);
                row.Visible = matchesText && matchesStatus;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchEvent.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            ApplyEventFilters();
        }

        private async void btnCreateEvent_Click(object sender, EventArgs e)
        {
            if (CurrentOrganizerId <= 0)
            {
                MessageBox.Show(
                    "The authenticated organizer ID is invalid.",
                    "Account Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using var eventForm = new OrganizerEventForm(CurrentOrganizerId);
            if (eventForm.ShowDialog(this) != DialogResult.OK || eventForm.SavedEvent is not EventDto savedEvent)
                return;

            try
            {
                await _eventApiService.CreateAsync(new CreateEventDto
                {
                    Title = savedEvent.Title,
                    Description = savedEvent.Description,
                    EventDate = savedEvent.EventDate,
                    Location = savedEvent.Location,
                    Capacity = savedEvent.Capacity,
                    Status = savedEvent.Status,
                    OrganizerId = CurrentOrganizerId
                });
                ShowMyEventsView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create event:\n{ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMyEvents_Click(object sender, EventArgs e) => ShowMyEventsView();

        private void dgvMyEvents_MouseDown(object? sender, MouseEventArgs e) { }

        private void btnRegistrations_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Registrations are not connected to the API yet.", "HahuEvents", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RegistrationEventSelector_SelectedIndexChanged(object? sender, EventArgs e) { }
        private void RegisterParticipant_Click(object? sender, EventArgs e) { }

        private void dgvMyEvents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMyEvents.Rows[e.RowIndex].Tag is not EventDto selectedEvent) return;
            MessageBox.Show(
                $"Event ID: EVT-{selectedEvent.Id:D3}\nDate: {selectedEvent.EventDate:MMM dd, yyyy h:mm tt}\nLocation: {selectedEvent.Location}\nCapacity: {selectedEvent.Capacity}\nStatus: {selectedEvent.Status}\n\n{selectedEvent.Description}",
                "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private EventDto? GetSelectedEvent()
        {
            if (dgvMyEvents.CurrentRow?.Tag is EventDto selectedEvent && selectedEvent.OrganizerId == CurrentOrganizerId)
                return selectedEvent;
            return null;
        }

        private async void EditSelectedEvent_Click(object? sender, EventArgs e)
        {
            EventDto? selectedEvent = GetSelectedEvent();
            if (selectedEvent == null) return;

            using var eventForm = new OrganizerEventForm(CurrentOrganizerId, selectedEvent);
            if (eventForm.ShowDialog(this) != DialogResult.OK || eventForm.SavedEvent is not EventDto updatedEvent)
                return;

            try
            {
                await _eventApiService.UpdateAsync(updatedEvent.Id, new UpdateEventDto
                {
                    Title = updatedEvent.Title,
                    Description = updatedEvent.Description,
                    EventDate = updatedEvent.EventDate,
                    Location = updatedEvent.Location,
                    Capacity = updatedEvent.Capacity,
                    Status = updatedEvent.Status
                });
                await LoadOrganizerEventsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update event:\n{ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DeleteSelectedEvent_Click(object? sender, EventArgs e)
        {
            EventDto? selectedEvent = GetSelectedEvent();
            if (selectedEvent == null) return;

            DialogResult result = MessageBox.Show($"Delete '{selectedEvent.Title}'? This cannot be undone.", "Delete Event",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                await _eventApiService.DeleteAsync(selectedEvent.Id);
                await LoadOrganizerEventsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete event:\n{ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Attendance is not connected to the API yet.", "HahuEvents", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMyReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports are not connected to the API yet.", "HahuEvents", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AttendanceEventSelector_SelectedIndexChanged(object? sender, EventArgs e) { }
        private void SetSelectedAttendance_Click(object? sender, EventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _authApiService.Logout();
                Close();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e) => ShowDashboardView();
    }
}
