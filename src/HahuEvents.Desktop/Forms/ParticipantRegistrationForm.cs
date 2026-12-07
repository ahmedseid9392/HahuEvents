namespace HahuEvents.Desktop.Forms
{
    public sealed partial class ParticipantRegistrationForm : Form
    {
        public string ParticipantName => txtFullName.Text.Trim();
        public string Email => txtEmail.Text.Trim();
        public string Phone => txtPhone.Text.Trim();

        public ParticipantRegistrationForm(string eventTitle)
        {
            InitializeComponent();
            lblEventTitle.Text = $"Register for: {eventTitle}";
        }

        private void RegisterButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ParticipantName) || string.IsNullOrWhiteSpace(Email))
            {
                MessageBox.Show(this, "Name and email are required.", "Registration",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
