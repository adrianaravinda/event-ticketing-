using EventTicketingSystem.Controllers;
using EventTicketingSystem.Models;
using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class EventForm : Form
    {
        private readonly EventController _eventController;
        private readonly Event? _eventToEdit;
        public EventForm()
        {
            InitializeComponent();
            _eventController = new EventController();
        }
        public EventForm(EventController eventController) : this() 
        {
            _eventController = eventController;
            lblTitle.Text = "Create New Event";
        }
        public EventForm(EventController eventController, Event eventToEdit) : this()
        {
            _eventController = eventController;
            _eventToEdit = eventToEdit;
            lblTitle.Text = "Edit Event";
        }

        private void EventForm_Load(object sender, EventArgs e)
        {
            if (_eventToEdit != null)
            {
                txtEventName.Text = _eventToEdit.Name;
                dtpEventDate.Value = _eventToEdit.Date;
                txtLocation.Text = _eventToEdit.Location;
                txtDescription.Text = _eventToEdit.Description;
                txtTotalTickets.Text = _eventToEdit.TotalTickets.ToString();
                txtTotalTickets.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTotalTickets.Text, out int totalTickets))
            {
                MessageBox.Show("Invalid number for Total Tickets.", "Error");
                return;
            }

            if (_eventToEdit == null)
            {
                _eventController.CreateEvent(
                    txtEventName.Text, dtpEventDate.Value, txtLocation.Text,
                    txtDescription.Text, totalTickets);
                MessageBox.Show("Event Created!");
            }
            else 
            {
                _eventController.UpdateEvent(
                    _eventToEdit.EventId, txtEventName.Text, dtpEventDate.Value,
                    txtLocation.Text, txtDescription.Text, _eventToEdit.TotalTickets);
                MessageBox.Show("Event Updated!");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}