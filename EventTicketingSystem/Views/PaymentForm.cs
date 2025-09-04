using EventTicketingSystem.Controllers;
using EventTicketingSystem.Models;
using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class PaymentForm : Form
    {
        private readonly PaymentController _paymentController;
        private readonly AttendeeController _attendeeController;
        private readonly EventController _eventController;
        private readonly TicketController _ticketController;

        public PaymentForm()
        {
            InitializeComponent();
            _paymentController = new PaymentController();
            _attendeeController = new AttendeeController();
            _eventController = new EventController();
            _ticketController = new TicketController();
        }

        public PaymentForm(PaymentController paymentController, AttendeeController attendeeController, EventController eventController, TicketController ticketController) : this()
        {
            _paymentController = paymentController;
            _attendeeController = attendeeController;
            _eventController = eventController;
            _ticketController = ticketController;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            LoadAttendees();
            LoadEvents();
        }
        private void LoadAttendees()
        {
            cmbAttendee.DataSource = _attendeeController.GetAllAttendees();
            cmbAttendee.DisplayMember = "Name";
            cmbAttendee.ValueMember = "AttendeeId";
        }
        private void LoadEvents()
        {
            cmbEvent.DataSource = _eventController.GetAllEvents();
            cmbEvent.DisplayMember = "Name";
            cmbEvent.ValueMember = "EventId";
        }
        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedItem is Event selectedEvent)
            {
                cmbTicketType.DataSource = _ticketController.GetTicketsForEvent(selectedEvent.EventId);
                cmbTicketType.DisplayMember = "TicketType";
                cmbTicketType.ValueMember = "TicketId";
            }
        }

        private void cmbTicketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTicketType.SelectedItem is Ticket selectedTicket)
            {
                txtAmount.Text = selectedTicket.Price.ToString("C"); 
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (cmbAttendee.SelectedItem == null || cmbTicketType.SelectedItem == null)
            {
                MessageBox.Show("Please select an attendee and a ticket type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var selectedAttendee = (Attendee)cmbAttendee.SelectedItem;
            var selectedTicket = (Ticket)cmbTicketType.SelectedItem;
            _paymentController.RecordPayment(selectedAttendee.AttendeeId, selectedTicket.Price);
            MessageBox.Show($"Payment of {selectedTicket.Price:C} for {selectedAttendee.Name} processed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}