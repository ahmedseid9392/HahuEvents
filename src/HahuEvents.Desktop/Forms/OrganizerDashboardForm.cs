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
        private readonly ReportApiService _reportApiService;
        private readonly ContextMenuStrip _eventsContextMenuStrip = new();
        private readonly BindingSource _registrationEventsBindingSource = new();
        private readonly BindingSource _attendanceEventsBindingSource = new();
        private List<EventDto> _organizerEvents = new();
        private bool _isLoadingRegistrationEvents;
        private bool _isLoadingAttendanceEvents;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentOrganizerId { get; set; }

        public OrganizerDashboardForm(
            EventApiService eventApiService,
            AuthApiService authApiService,
            RegistrationApiService registrationApiService,
            ReportApiService reportApiService)
        {
            InitializeComponent();
            _eventApiService = eventApiService;
            _authApiService = authApiService;
            _registrationApiService = registrationApiService;
            _reportApiService = reportApiService;
            _eventsContextMenuStrip.Items.Add("Edit Event", null, EditSelectedEvent_Click);
            _eventsContextMenuStrip.Items.Add("Delete Event", null, DeleteSelectedEvent_Click);
            ConfigureDashboardAppearance();
            Load += OrganizerDashboardForm_Load;
            FormClosed += (_, _) =>
            {
                _authApiService.Logout();
                _eventsContextMenuStrip.Dispose();
                _registrationEventsBindingSource.Dispose();
                _attendanceEventsBindingSource.Dispose();
            };
            dgvMyEvents.CellDoubleClick += dgvMyEvents_CellDoubleClick;
            dgvMyEvents.MouseDown += dgvMyEvents_MouseDown;

            cmbStatusFilter.Items.AddRange(new object[] { "All", "Draft", "Published", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbRegistrationEvent.DisplayMember = nameof(EventDto.Title);
            cmbRegistrationEvent.DataSource = _registrationEventsBindingSource;
            cmbAttendanceEvent.DisplayMember = nameof(EventDto.Title);
            cmbAttendanceEvent.DataSource = _attendanceEventsBindingSource;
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

        private async void btnAttendance_Click(object sender, EventArgs e)
        {
            pnlSummary.Visible = false;
            pnlMyEvents.Visible = false;
            HideOtherContentPanels();
            pnlAttendance.Visible = true;
            lblDashboardTitle.Text = "Attendance";
            lblSubtitle.Text = "Mark participant attendance for your events";
            SetSelectedNavigationButton(btnAttendance);

            await LoadAttendanceEventsAsync();
        }

        private async Task LoadAttendanceEventsAsync()
        {
            try
            {
                var events = await _eventApiService.GetMineAsync();
                _organizerEvents = events;
                UpdateSummaryCards(events);

                _isLoadingAttendanceEvents = true;
                try
                {
                    var selectedEventId = (cmbAttendanceEvent.SelectedItem as EventDto)?.Id;
                    _attendanceEventsBindingSource.DataSource = events;
                    cmbAttendanceEvent.DisplayMember = nameof(EventDto.Title);

                    var selectedEvent = events.FirstOrDefault(
                        item => item.Id == selectedEventId) ?? events.FirstOrDefault();
                    cmbAttendanceEvent.SelectedItem = selectedEvent;

                    if (selectedEvent is null)
                    {
                        dgvAttendance.Rows.Clear();
                        lblAttendanceSummary.Text =
                            "Create an event before marking attendance.";
                        return;
                    }

                    await LoadAttendanceAsync(selectedEvent);
                }
                finally
                {
                    _isLoadingAttendanceEvents = false;
                }
            }
            catch (Exception ex)
            {
                _isLoadingAttendanceEvents = false;
                MessageBox.Show(
                    $"Could not load your events from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void AttendanceEventSelector_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (_isLoadingAttendanceEvents ||
                cmbAttendanceEvent.SelectedItem is not EventDto selectedEvent)
            {
                return;
            }

            await LoadAttendanceAsync(selectedEvent);
        }

        private async Task LoadAttendanceAsync(EventDto selectedEvent)
        {
            dgvAttendance.Rows.Clear();

            try
            {
                var registrations = await _registrationApiService.GetForEventAsync(
                    selectedEvent.Id);

                foreach (var registration in registrations)
                {
                    int rowIndex = dgvAttendance.Rows.Add(
                        registration.ParticipantName,
                        registration.Email,
                        FormatAttendanceStatus(registration.AttendanceStatus),
                        registration.RegistrationDate
                            .ToLocalTime()
                            .ToString("MMM dd, yyyy h:mm tt"));
                    dgvAttendance.Rows[rowIndex].Tag = registration;
                }

                UpdateAttendanceSummary(registrations);
            }
            catch (Exception ex)
            {
                lblAttendanceSummary.Text = "Could not load attendance.";
                MessageBox.Show(
                    $"Could not load registrations from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateAttendanceSummary(
            IReadOnlyList<RegistrationDto> registrations)
        {
            int present = registrations.Count(item =>
                item.AttendanceStatus.Equals("Present", StringComparison.OrdinalIgnoreCase));
            int absent = registrations.Count(item =>
                item.AttendanceStatus.Equals("Absent", StringComparison.OrdinalIgnoreCase));
            int notMarked = registrations.Count - present - absent;

            lblAttendanceSummary.Text =
                $"{registrations.Count} registered   |   " +
                $"{present} present   |   {absent} absent   |   " +
                $"{notMarked} not marked";
        }

        private static string FormatAttendanceStatus(string attendanceStatus)
        {
            return attendanceStatus.Equals("NotMarked", StringComparison.OrdinalIgnoreCase)
                ? "Not Marked"
                : attendanceStatus;
        }

        private async void SetSelectedAttendance_Click(object? sender, EventArgs e)
        {
            if (cmbAttendanceEvent.SelectedItem is not EventDto selectedEvent)
                return;

            if (dgvAttendance.CurrentRow?.Tag is not RegistrationDto registration)
            {
                MessageBox.Show(
                    "Select a participant in the attendance list first.",
                    "Attendance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string attendanceStatus = ReferenceEquals(sender, btnMarkPresent)
                ? "Present"
                : ReferenceEquals(sender, btnMarkAbsent)
                    ? "Absent"
                    : "NotMarked";

            SetAttendanceButtonsEnabled(false);
            try
            {
                await _registrationApiService.UpdateAttendanceAsync(
                    selectedEvent.Id,
                    registration.Id,
                    attendanceStatus);
                await LoadAttendanceAsync(selectedEvent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not update attendance:\n{ex.Message}",
                    "Attendance Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetAttendanceButtonsEnabled(true);
            }
        }

        private void SetAttendanceButtonsEnabled(bool enabled)
        {
            btnMarkPresent.Enabled = enabled;
            btnMarkAbsent.Enabled = enabled;
            btnClearAttendance.Enabled = enabled;
        }

        private async void btnMyReports_Click(object sender, EventArgs e)
        {
            pnlSummary.Visible = false;
            pnlMyEvents.Visible = false;
            HideOtherContentPanels();
            pnlReports.Visible = true;
            lblDashboardTitle.Text = "My Reports";
            lblSubtitle.Text = "Registration and attendance totals for your events";
            SetSelectedNavigationButton(btnMyReports);

            await LoadOrganizerReportsAsync();
        }

        private async Task LoadOrganizerReportsAsync()
        {
            dgvReports.Rows.Clear();

            try
            {
                var reports = await _reportApiService.GetMineAsync();

                foreach (var report in reports)
                {
                    dgvReports.Rows.Add(
                        report.EventTitle,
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

                lblReportSummary.Text =
                    $"{reports.Count} event(s)   |   " +
                    $"{totalRegistrations} registration(s)   |   " +
                    $"{totalPresent} present   |   " +
                    $"{attendanceRate:0.#}% attendance";
            }
            catch (Exception ex)
            {
                lblReportSummary.Text = "Could not load reports.";
                MessageBox.Show(
                    $"Could not load reports from the API:\n{ex.Message}",
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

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
