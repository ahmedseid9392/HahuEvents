using HahuEvents.Desktop.Models;

namespace HahuEvents.Desktop.Forms
{
    public partial class OrganizerEventForm : Form
    {
        private readonly int _organizerId;
        private readonly EventDto? _existingEvent;

        public EventDto? SavedEvent { get; private set; }
        public bool IsUpdate => _existingEvent != null;

        public OrganizerEventForm()
        {
            InitializeComponent();
            ConfigureForm();
        }

        public OrganizerEventForm(int organizerId, EventDto? existingEvent = null) : this()
        {
            if (organizerId <= 0)
                throw new ArgumentException("A valid organizer ID is required.", nameof(organizerId));

            _organizerId = organizerId;
            _existingEvent = existingEvent;

            if (existingEvent != null)
            {
                if (existingEvent.OrganizerId != _organizerId)
                    throw new UnauthorizedAccessException("You can only edit your own events.");
                LoadEventDetails(existingEvent);
            }
        }

        private void ConfigureForm()
        {
            cmbEventStatus.Items.AddRange(new object[] { "Draft", "Published", "Cancelled" });
            cmbEventStatus.SelectedIndex = 0;
            dtpEventDate.Format = DateTimePickerFormat.Custom;
            dtpEventDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEventDate.ShowUpDown = true;

            if (_existingEvent == null)
            {
                Text = "Create Event";
                lblFormTitle.Text = "Create New Event";
                btnSaveEvent.Text = "Save Event";
            }
        }

        private void LoadEventDetails(EventDto existingEvent)
        {
            Text = "Edit Event";
            lblFormTitle.Text = "Edit Event";
            btnSaveEvent.Text = "Save Changes";

            txtEventTitle.Text = existingEvent.Title;
            txtDescription.Text = existingEvent.Description;
            txtLocation.Text = existingEvent.Location;
            nudCapacity.Value = Math.Max(nudCapacity.Minimum, Math.Min(nudCapacity.Maximum, existingEvent.Capacity));
            dtpEventDate.Value = existingEvent.EventDate == default ? DateTime.Now.AddDays(1) : existingEvent.EventDate;
            cmbEventStatus.SelectedItem = string.IsNullOrWhiteSpace(existingEvent.Status) ? "Draft" : existingEvent.Status;
        }

        private void btnSaveEvent_Click(object sender, EventArgs e)
        {
            string title = txtEventTitle.Text.Trim();
            string description = txtDescription.Text.Trim();
            string location = txtLocation.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Enter an event title.");
                txtEventTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show("Enter the event location.");
                txtLocation.Focus();
                return;
            }

            if (dtpEventDate.Value <= DateTime.Now)
            {
                MessageBox.Show("Event date must be in the future.");
                return;
            }

            if (cmbEventStatus.SelectedItem is not string selectedStatus)
            {
                MessageBox.Show("Select an event status.");
                return;
            }

            SavedEvent = new EventDto
            {
                Id = _existingEvent?.Id ?? 0,
                OrganizerId = _organizerId,
                Title = title,
                Description = description,
                EventDate = dtpEventDate.Value,
                Location = location,
                Capacity = (int)nudCapacity.Value,
                Status = selectedStatus
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEventTitle.Clear();
            txtDescription.Clear();
            txtLocation.Clear();
            nudCapacity.Value = 1;
            dtpEventDate.Value = DateTime.Now.AddDays(1);
            if (cmbEventStatus.Items.Count > 0) cmbEventStatus.SelectedIndex = 0;
            txtEventTitle.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
