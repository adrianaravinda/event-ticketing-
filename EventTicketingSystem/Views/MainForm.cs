using EventTicketingSystem.Controllers;
using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class MainForm : Form
    {
        private readonly EventController _eventController;
        private readonly AttendeeController _attendeeController;
        private readonly TicketController _ticketController;
        private readonly PaymentController _paymentController;

        public MainForm()
        {
            InitializeComponent();
            _eventController = new EventController();
            _attendeeController = new AttendeeController();
            _ticketController = new TicketController();
            _paymentController = new PaymentController();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadDummyData();       
            RefreshEventsGrid();  
            UpdateStats();         
        }

        public void RefreshEventsGrid()
        {
            dataGridViewEvents.DataSource = null;
            if (_eventController.GetAllEvents().Count > 0)
            {
                dataGridViewEvents.DataSource = _eventController.GetAllEvents();
                dataGridViewEvents.Columns["EventId"].Visible = false;
                dataGridViewEvents.Columns["Description"].Visible = false;
                if (dataGridViewEvents.Columns["Edit"] == null)
                {
                    var editButton = new DataGridViewButtonColumn { Name = "Edit", Text = "Edit", UseColumnTextForButtonValue = true };
                    dataGridViewEvents.Columns.Add(editButton);
                }
                if (dataGridViewEvents.Columns["Delete"] == null)
                {
                    var deleteButton = new DataGridViewButtonColumn { Name = "Delete", Text = "Delete", UseColumnTextForButtonValue = true };
                    dataGridViewEvents.Columns.Add(deleteButton);
                }
            }
            dataGridViewEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void UpdateStats()
        {
            lblStatValue1.Text = _eventController.GetAllEvents().Count.ToString();
            lblStatValue2.Text = _ticketController.GetTotalTicketsSold().ToString();
            lblStatValue3.Text = _paymentController.GetTotalRevenue().ToString("C"); 
            lblStatValue4.Text = _attendeeController.GetAllAttendees().Count.ToString();
        }
        private void btnAddNewEvent_Click(object sender, EventArgs e)
        {

            EventForm createEventForm = new EventForm(_eventController);
            if (createEventForm.ShowDialog() == DialogResult.OK)
            {
                RefreshEventsGrid();
                UpdateStats();
            }
        }

        private void dataGridViewEvents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int eventId = (int)dataGridViewEvents.Rows[e.RowIndex].Cells["EventId"].Value;
            if (dataGridViewEvents.Columns[e.ColumnIndex].Name == "Edit")
            {
                var eventToEdit = _eventController.GetEventById(eventId);
                if (eventToEdit != null)
                {
                    EventForm editForm = new EventForm(_eventController, eventToEdit);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        RefreshEventsGrid();
                    }
                }
            }
            else if (dataGridViewEvents.Columns[e.ColumnIndex].Name == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this event?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _eventController.DeleteEvent(eventId);
                    RefreshEventsGrid();
                    UpdateStats();
                }
            }
        }
        private void LoadDummyData()
        {
            if (_eventController.GetAllEvents().Count == 0)
            {
                var event1 = _eventController.CreateEvent("Tech Conference 2025", new DateTime(2025, 10, 15), "Colombo", "A conference about future technology.", 500);
                var event2 = _eventController.CreateEvent("Music Festival", new DateTime(2025, 11, 20), "Galle", "An outdoor music festival.", 2000);

                var attendee1 = _attendeeController.CreateAttendee("Nimal Perera", "nimal.p@email.com");
                var attendee2 = _attendeeController.CreateAttendee("Sunila Jayasinghe", "sunila.j@email.com");

                var ticket1 = _ticketController.CreateTicketType(event2.EventId, "VIP", 5000.00m);
                _paymentController.RecordPayment(attendee1.AttendeeId, ticket1.Price);

                var ticket2 = _ticketController.CreateTicketType(event2.EventId, "General", 1500.00m);
                _paymentController.RecordPayment(attendee2.AttendeeId, ticket2.Price);
            }
        }

        private void btnAttendees_Click(object sender, EventArgs e)
        {
            AttendeeForm attendeeForm = new AttendeeForm();
            attendeeForm.ShowDialog();
            UpdateStats();
        }
        private void btnTickets_Click(object sender, EventArgs e)
        {
            TicketForm ticketForm = new TicketForm();
            ticketForm.ShowDialog();
            UpdateStats(); 
        }
        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm();
            paymentForm.ShowDialog();
            UpdateStats(); 
        }
    }
}

