using System.ComponentModel;
using HahuEvents.Desktop.DTOs;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop.Forms
{
    public partial class OrganizerDashboardForm : Form
    {
        private readonly EventApiService _eventApiService;
        private readonly AuthApiService _authApiService;
        private readonly RegistrationApiService _registrationApiService;
        private readonly ContextMenuStrip _eventsContextMenuStrip = new();
        private readonly BindingSource _registrationEventsBindingSource = new();
        private List<EventDto> _organizerEvents = new();
        private bool _isLoadingRegistrationEvents;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentOrganizerId { get; set; }

        public OrganizerDashboardForm(
            EventApiService eventApiService,
            AuthApiService authApiService,
            RegistrationApiService registrationApiService)
        {
            InitializeComponent();
            _eventApiService = eventApiService;
            _authApiService = authApiService;
            _registrationApiService = registrationApiService;
            _eventsContextMenuStrip.Items.Add("Edit Event", null, EditSelectedEvent_Click);
            _eventsContextMenuStrip.Items.Add("Delete Event", null, DeleteSelectedEvent_Click);
            ConfigureDashboardAppearance();
            Load += OrganizerDashboardForm_Load;
            FormClosed += (_, _) =>
            {
                _authApiService.Logout();
                _eventsContextMenuStrip.Dispose();
                _registrationEventsBindingSource.Dispose();
            };
            dgvMyEvents.CellDoubleClick += dgvMyEvents_CellDoubleClick;
            dgvMyEvents.MouseDown += dgvMyEvents_MouseDown;

            cmbStatusFilter.Items.AddRange(new object[] { "All", "Draft", "Published", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbRegistrationEvent.DisplayMember = nameof(EventDto.Title);
            cmbRegistrationEvent.DataSource = _registrationEventsBindingSource;
            btnRegisterParticipant.Enabled = false;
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
                _organizerEvents = await _eventApiService.GetMineAsync();

                foreach (EventDto eventItem in _organizerEvents)
                {
                    int rowIndex = dgvMyEvents.Rows.Add(
                        $"EVT-{eventItem.Id:D3}",
                        eventItem.Title,
                        eventItem.EventDate.ToString("MMM dd, yyyy h:mm tt"),
                        eventItem.Location,
                        eventItem.Capacity,
                        eventItem.RegistrationCount,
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
            lblTotalRegistrations.Text = organizerEvents.Sum(
                item => item.RegistrationCount).ToString();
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

        private void dgvMyEvents_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hit = dgvMyEvents.HitTest(e.X, e.Y);
            if (hit.RowIndex < 0 || hit.ColumnIndex < 0)
                return;

            dgvMyEvents.ClearSelection();
            dgvMyEvents.CurrentCell = dgvMyEvents.Rows[hit.RowIndex].Cells[hit.ColumnIndex];
            dgvMyEvents.Rows[hit.RowIndex].Selected = true;

            if (GetSelectedEvent() is not null)
                _eventsContextMenuStrip.Show(dgvMyEvents, e.Location);
        }

        private async void btnRegistrations_Click(object sender, EventArgs e)
        {
            pnlSummary.Visible = false;
            pnlMyEvents.Visible = false;
            pnlRegistrations.Visible = true;
            HideOtherContentPanels();
            pnlRegistrations.Visible = true;
            lblDashboardTitle.Text = "Participant Registrations";
            lblSubtitle.Text = "Register participants for your events";
            SetSelectedNavigationButton(btnRegistrations);

            await LoadRegistrationEventsAsync();
        }

        private async Task LoadRegistrationEventsAsync()
        {
            try
            {
                var events = await _eventApiService.GetMineAsync();
                _organizerEvents = events;
                UpdateSummaryCards(events);

                _isLoadingRegistrationEvents = true;
                try
                {
                    var selectedEventId = (cmbRegistrationEvent.SelectedItem as EventDto)?.Id;
                    _registrationEventsBindingSource.DataSource = events;
                    cmbRegistrationEvent.DisplayMember = nameof(EventDto.Title);

                    var selectedEvent = events.FirstOrDefault(
                        item => item.Id == selectedEventId) ?? events.FirstOrDefault();
                    if (selectedEvent is not null)
                        cmbRegistrationEvent.SelectedItem = selectedEvent;
                    else
                        cmbRegistrationEvent.SelectedIndex = -1;

                    btnRegisterParticipant.Enabled = selectedEvent is not null &&
                        !selectedEvent.Status.Equals(
                            "Cancelled",
                            StringComparison.OrdinalIgnoreCase);

                    if (selectedEvent is null)
                    {
                        dgvRegistrations.Rows.Clear();
                        lblRegistrationSummary.Text =
                            "Create an event before registering participants.";
                        return;
                    }

                    await LoadRegistrationsAsync(selectedEvent);
                }
                finally
                {
                    _isLoadingRegistrationEvents = false;
                }
            }
            catch (Exception ex)
            {
                _isLoadingRegistrationEvents = false;
                MessageBox.Show(
                    $"Could not load your events from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void RegistrationEventSelector_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (_isLoadingRegistrationEvents ||
                cmbRegistrationEvent.SelectedItem is not EventDto selectedEvent)
            {
                return;
            }

            btnRegisterParticipant.Enabled = !selectedEvent.Status.Equals(
                "Cancelled",
                StringComparison.OrdinalIgnoreCase);
            await LoadRegistrationsAsync(selectedEvent);
        }

        private async Task LoadRegistrationsAsync(EventDto selectedEvent)
        {
            dgvRegistrations.Rows.Clear();

            try
            {
                var registrations = await _registrationApiService.GetForEventAsync(
                    selectedEvent.Id);

                foreach (var registration in registrations)
                {
                    dgvRegistrations.Rows.Add(
                        registration.ParticipantName,
                        registration.Email,
                        registration.Phone,
                        registration.RegistrationDate
                            .ToLocalTime()
                            .ToString("MMM dd, yyyy h:mm tt"));
                }

                lblRegistrationSummary.Text =
                    $"{registrations.Count} participant(s) registered for " +
                    $"{selectedEvent.Title} ({selectedEvent.Capacity} capacity).";
            }
            catch (Exception ex)
            {
                lblRegistrationSummary.Text = "Could not load registrations.";
                MessageBox.Show(
                    $"Could not load registrations from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void RegisterParticipant_Click(object? sender, EventArgs e)
        {
            if (cmbRegistrationEvent.SelectedItem is not EventDto selectedEvent)
                return;

            using var registrationForm = new ParticipantRegistrationForm(
                selectedEvent.Title);
            if (registrationForm.ShowDialog(this) != DialogResult.OK)
                return;

            btnRegisterParticipant.Enabled = false;
            try
            {
                await _registrationApiService.RegisterParticipantAsync(
                    selectedEvent.Id,
                    new CreateParticipantRegistrationDto(
                        registrationForm.ParticipantName,
                        registrationForm.Email,
                        registrationForm.Phone));
                await LoadRegistrationEventsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not register participant:\n{ex.Message}",
                    "Registration Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRegisterParticipant.Enabled =
                    !selectedEvent.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase);
            }
        }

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
