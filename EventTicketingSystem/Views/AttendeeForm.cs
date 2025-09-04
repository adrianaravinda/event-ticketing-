using EventTicketingSystem.Controllers;
using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class AttendeeForm : Form
    {
        private readonly AttendeeController _attendeeController;
        public AttendeeForm()
        {
            InitializeComponent();
            _attendeeController = new AttendeeController();
        }
        public AttendeeForm(AttendeeController attendeeController)
        {
            InitializeComponent(); 
            _attendeeController = attendeeController;
        }
        private void AttendeeForm_Load(object sender, EventArgs e)
        {
            RefreshAttendeeGrid();
        }
        private void RefreshAttendeeGrid()
        {
            dataGridViewAttendees.DataSource = null;
            dataGridViewAttendees.DataSource = _attendeeController.GetAllAttendees();

            if (dataGridViewAttendees.Columns["AttendeeId"] != null)
                dataGridViewAttendees.Columns["AttendeeId"].Visible = false;
            if (dataGridViewAttendees.Columns["PurchasedTicketIds"] != null)
                dataGridViewAttendees.Columns["PurchasedTicketIds"].Visible = false;

            dataGridViewAttendees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAddAttendee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Name and Email cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _attendeeController.CreateAttendee(txtName.Text, txtEmail.Text);

            MessageBox.Show("Attendee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtName.Clear();
            txtEmail.Clear();
            RefreshAttendeeGrid();
        }
    }
}

